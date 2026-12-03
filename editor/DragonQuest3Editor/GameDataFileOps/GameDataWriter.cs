using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   public static class GameDataWriter
   {
      public static void WriteToFile( ref GameData gameData, string filePath )
      {
         UpdateFileOffsets( ref gameData );

         using FileStream fs = new( filePath, FileMode.Create, FileAccess.Write );
         WriteHeader( fs, ref gameData.Header );
         WriteChunks( fs, ref gameData );
      }

      private static void UpdateFileOffsets( ref GameData gameData )
      {
         // It's important that these are written in the correct order, and that they
         // match the order we write the chunks to the file in WriteChunks().
         gameData.Header.FileOffsets.TileTextureSet = Unsafe.SizeOf<GameDataHeader>();
         gameData.Header.FileOffsets.ActiveSpriteTextureSet = gameData.Header.FileOffsets.TileTextureSet +
                                                              Unsafe.SizeOf<GameDataTileTextureSetHeader>() +
                                                              gameData.TileTextureSet.Pixels.Length * 4;
         gameData.Header.FileOffsets.TileMaps = gameData.Header.FileOffsets.ActiveSpriteTextureSet +
                                                Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>() +
                                                gameData.ActiveSpriteTextureSet.Pixels.Length * 4;
      }

      private static void WriteHeader( FileStream fs, ref GameDataHeader header )
      {
         ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes( MemoryMarshal.CreateReadOnlySpan( ref header, 1 ) );
         fs.Write( bytes );
      }

      private static void WriteChunks( FileStream fs, ref GameData gameData )
      {
         // Make sure these coincide with the order we write the file offsets in UpdateFileOffsets().
         WriteTileTextureSet( fs, ref gameData.TileTextureSet );
         WriteActiveSpriteTextureSet( fs, ref gameData.ActiveSpriteTextureSet );

         // TODO: tile maps
      }

      private static void WriteTileTextureSet( FileStream fs, ref GameDataTileTextureSet tileTextureSet )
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
         bytes = MemoryMarshal.AsBytes( activeSpriteTextureSet.Pixels.AsSpan() );
         fs.Write( bytes );
      }
   }
}
