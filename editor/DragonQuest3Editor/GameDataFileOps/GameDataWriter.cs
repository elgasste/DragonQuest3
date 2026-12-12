using DragonQuest3Editor.Enums;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;

namespace DragonQuest3Editor.GameDataFileOps
{
   public static class GameDataWriter
   {
      public static bool WriteToFile( ref GameData gameData, string filePath )
      {
         if ( gameData.TileMaps.Length == 0 )
         {
            MessageBox.Show( "You must have at least one tile map.", "No tile maps found", MessageBoxButton.OK, MessageBoxImage.Error );
            return false;
         }

         UpdateFileOffsets( ref gameData );

         using FileStream fs = new( filePath, FileMode.Create, FileAccess.Write );
         WriteHeader( fs, ref gameData.Header );
         WriteChunks( fs, ref gameData );

         return true;
      }

      private static void UpdateFileOffsets( ref GameData gameData )
      {
         // It's important that these are written in the correct order, and that they
         // match the order we write the chunks to the file in WriteChunks().
         gameData.Header.FileOffsets.TileTextureSet = Unsafe.SizeOf<GameDataHeader>();
         gameData.Header.FileOffsets.ActiveSpriteTextureSet = gameData.Header.FileOffsets.TileTextureSet +
                                                              Unsafe.SizeOf<GameDataTileTextureSetHeader>() +
                                                              gameData.TileTextureSet.Pixels.Length * 4;

         var activeSpriteTextureSize = Constants.ActiveSpriteNameLength +
                                       (int)( gameData.ActiveSpriteTextureSet.Header.FrameCount * (uint)Direction.Count *
                                              gameData.ActiveSpriteTextureSet.Header.FrameSize *
                                              gameData.ActiveSpriteTextureSet.Header.FrameSize ) * 4;
         gameData.Header.FileOffsets.StartupInfo = gameData.Header.FileOffsets.ActiveSpriteTextureSet +
                                                   Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>() +
                                                   (int)gameData.ActiveSpriteTextureSet.Header.TextureCount * activeSpriteTextureSize;

         gameData.Header.FileOffsets.TileMaps = gameData.Header.FileOffsets.StartupInfo +
                                                Unsafe.SizeOf<GameDataStartupInfo>();
      }

      private static void WriteHeader( FileStream fs, ref GameDataHeader header )
      {
         ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes( MemoryMarshal.CreateReadOnlySpan( ref header, 1 ) );
         fs.Write( bytes );
      }

      private static void WriteChunks( FileStream fs, ref GameData gameData )
      {
         // Make sure these coincide with the order we write the file offsets in UpdateFileOffsets().
         WriteTileTextureSet( fs, gameData.TileTextureSet );
         WriteActiveSpriteTextureSet( fs, ref gameData.ActiveSpriteTextureSet );
         WriteStartupInfo( fs, gameData.StartupInfo );
         WriteTileMaps( fs, ref gameData.TileMaps );
      }

      private static void WriteTileTextureSet( FileStream fs, GameDataTileTextureSet tileTextureSet )
      {
         ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes( MemoryMarshal.CreateReadOnlySpan( ref tileTextureSet.Header, 1 ) );
         fs.Write( bytes );
         bytes = MemoryMarshal.AsBytes( tileTextureSet.Pixels.AsSpan() );
         fs.Write( bytes );
      }

      private static void WriteActiveSpriteTextureSet( FileStream fs, ref GameDataActiveSpriteTextureSet activeSpriteTextureSet )
      {
         ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes( MemoryMarshal.CreateReadOnlySpan( ref activeSpriteTextureSet.Header, 1 ) );
         fs.Write( bytes );

         for ( int i = 0; i < activeSpriteTextureSet.Textures.Length; i++ )
         {
            var texture = activeSpriteTextureSet.Textures[i];

            byte[] nameBytes = new byte[Constants.ActiveSpriteNameLength];
            var nameSourceBytes = System.Text.Encoding.ASCII.GetBytes( texture.Name ?? string.Empty );
            Array.Copy( nameSourceBytes, nameBytes, Math.Min( nameSourceBytes.Length, Constants.ActiveSpriteNameLength ) );
            fs.Write( nameBytes );

            bytes = MemoryMarshal.AsBytes( texture.Pixels.AsSpan() );
            fs.Write( bytes );
         }
      }

      private static void WriteStartupInfo( FileStream fs, GameDataStartupInfo startupInfo )
      {
         ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes( MemoryMarshal.CreateReadOnlySpan( ref startupInfo, 1 ) );
         fs.Write( bytes );
      }

      private static void WriteTileMaps( FileStream fs, ref GameDataTileMap[] tileMaps )
      {
         // tile map count
         byte[] tileMapCountBytes = BitConverter.GetBytes( tileMaps.Length );
         fs.Write( tileMapCountBytes );

         ReadOnlySpan<byte> bytes;

         // tile map headers
         int nextOffset = 4 + ( Unsafe.SizeOf<GameDataTileMapHeader>() * tileMaps.Length );
         for ( int i = 0; i < tileMaps.Length; i++ )
         {
            tileMaps[i].Header.Id = tileMaps[i].Info.Id;
            tileMaps[i].Header.Offset = nextOffset;

            bytes = MemoryMarshal.AsBytes( MemoryMarshal.CreateReadOnlySpan( ref tileMaps[i].Header, 1 ) );
            fs.Write( bytes );

            nextOffset += Constants.GameDataTileMapInfoSize +
                          ( tileMaps[i].Tiles.Length * Unsafe.SizeOf<GameDataTile>() ) +
                          ( tileMaps[i].Portals.Length * Unsafe.SizeOf<GameDataPortalInfo>() ) +
                          ( tileMaps[i].Npcs.Length * Unsafe.SizeOf<GameDataNpcInfo>() );
         }

         // tile maps
         for ( int i = 0; i < tileMaps.Length; i++ )
         {
            WriteTileMapInfo( fs, ref tileMaps[i].Info );

            bytes = MemoryMarshal.AsBytes( tileMaps[i].Tiles.AsSpan() );
            fs.Write( bytes );
            bytes = MemoryMarshal.AsBytes( tileMaps[i].Portals.AsSpan() );
            fs.Write( bytes );
            bytes = MemoryMarshal.AsBytes( tileMaps[i].Npcs.AsSpan() );
            fs.Write( bytes );
         }
      }

      private static void WriteTileMapInfo( FileStream fs, ref GameDataTileMapInfo info )
      {
         fs.Write( BitConverter.GetBytes( info.Id ) );

         byte[] nameBytes = new byte[Constants.TileMapNameLength];
         var nameSourceBytes = System.Text.Encoding.ASCII.GetBytes( info.Name ?? string.Empty );
         Array.Copy( nameSourceBytes, nameBytes, Math.Min( nameSourceBytes.Length, Constants.TileMapNameLength ) );
         fs.Write( nameBytes );

         fs.Write( BitConverter.GetBytes( info.TilesX ) );
         fs.Write( BitConverter.GetBytes( info.TilesY ) );
         fs.Write( BitConverter.GetBytes( info.PortalCount ) );
         fs.Write( BitConverter.GetBytes( info.NpcCount ) );
         fs.Write( BitConverter.GetBytes( info.Flags ) );
      }
   }
}
