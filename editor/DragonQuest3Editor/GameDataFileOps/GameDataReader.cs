using DragonQuest3Editor.Enums;
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   public class GameDataReader
   {
      private static byte[]? _fileBytes;

      public GameDataReader()
      {
      }

      public static GameData GetDefaultGameData()
      {
         return new()
         {
            Header = new GameDataHeader
            {
               MagicNumber0 = (byte)Constants.GameDataMagicNumber[0],
               MagicNumber1 = (byte)Constants.GameDataMagicNumber[1],
               MagicNumber2 = (byte)Constants.GameDataMagicNumber[2],
               MagicNumber3 = (byte)Constants.GameDataMagicNumber[3],

               Version = new GameDataVersion
               {
                  Major = Constants.GameDataLatestVersionMajor,
                  Minor = Constants.GameDataLatestVersionMinor,
                  Maint = Constants.GameDataLatestVersionMaint
               },

               FileOffsets = new GameDataFileOffsets
               {
                  TileTextureSet = 0,
                  ActiveSpriteTextureSet = 0,
                  TileMaps = 0
               }
            }
         };
      }

      public static GameData ReadFromFile( string filePath )
      {
         if ( !File.Exists( filePath ) )
         {
            throw new FileNotFoundException( $"Game data file not found: {filePath}" );
         }

         try
         {
            _fileBytes = File.ReadAllBytes( filePath );
         }
         catch ( Exception ex )
         {
            throw new IOException( $"Error reading game data file: {ex.Message}", ex );
         }

         if ( _fileBytes?.Length == 0 )
         {
            throw new InvalidDataException( $"Game data file is empty: {filePath}" );
         }

         GameData gameData = new() { Header = ReadFileHeader() };
         ReadTileTextureSet( ref gameData );
         ReadActiveSpriteTextureSet( ref gameData );
         ReadTileMaps( ref gameData );

         return gameData;
      }

      private static GameDataHeader ReadFileHeader()
      {
         if ( _fileBytes!.Length < Unsafe.SizeOf<GameDataHeader>() )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid header" );
         }

         GameDataHeader header = MemoryMarshal.Read<GameDataHeader>( _fileBytes );

         if ( header.MagicNumber0 != Constants.GameDataMagicNumber[0] ||
              header.MagicNumber1 != Constants.GameDataMagicNumber[1] ||
              header.MagicNumber2 != Constants.GameDataMagicNumber[2] ||
              header.MagicNumber3 != Constants.GameDataMagicNumber[3] )
         {
            throw new InvalidDataException( "Game data file header contains invalid magic number" );
         }

         // TODO: later on we might want to implement version migration, but for now we'll just look for an exact match
         if ( header.Version.Major != Constants.GameDataLatestVersionMajor ||
              header.Version.Minor != Constants.GameDataLatestVersionMinor ||
              header.Version.Maint != Constants.GameDataLatestVersionMaint )
         {
            throw new InvalidDataException( $"Game data file version {header.Version.Major}.{header.Version.Minor}.{header.Version.Maint} is not supported. Expected version {Constants.GameDataLatestVersionMajor}.{Constants.GameDataLatestVersionMinor}.{Constants.GameDataLatestVersionMaint}." );
         }

         if ( header.FileOffsets.TileTextureSet < 0 || header.FileOffsets.TileTextureSet >= _fileBytes!.Length ||
              header.FileOffsets.ActiveSpriteTextureSet < 0 || header.FileOffsets.ActiveSpriteTextureSet >= _fileBytes!.Length ||
              header.FileOffsets.TileMaps < 0 || header.FileOffsets.TileMaps >= _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file header contains chunk offsets that are out of bounds" );
         }

         return header;
      }

      private static void ReadTileTextureSet( ref GameData gameData )
      {
         var offset = gameData.Header.FileOffsets.TileTextureSet;
         if ( offset + Unsafe.SizeOf<GameDataTileTextureSetHeader>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid tile texture set header" );
         }

         gameData.TileTextureSet.Header = MemoryMarshal.Read<GameDataTileTextureSetHeader>( _fileBytes.AsSpan( offset ) );
         if ( gameData.TileTextureSet.Header.TileSize != Constants.TileSize )
         {
            throw new InvalidDataException( $"Game data file contains a tile texture set with an invalid tile size, expected {Constants.TileSize}, but found {gameData.TileTextureSet.Header.TileSize}" );
         }
         if ( gameData.TileTextureSet.Header.TextureCount < 0 )
         {
            throw new InvalidDataException( "Game data file contains a tile texture set with an invalid texture count" );
         }

         var pixelCount = gameData.TileTextureSet.Header.TextureCount * gameData.TileTextureSet.Header.TileSize * gameData.TileTextureSet.Header.TileSize;
         if ( pixelCount * 4 > _fileBytes.Length - ( offset + Unsafe.SizeOf<GameDataTileTextureSetHeader>() ) )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of tile textures" );
         }

         gameData.TileTextureSet.Pixels = new uint[pixelCount];
         _fileBytes.AsSpan( offset + Unsafe.SizeOf<GameDataTileTextureSetHeader>(), (int)( pixelCount * 4 ) ).CopyTo( MemoryMarshal.AsBytes( gameData.TileTextureSet.Pixels.AsSpan() ) );
      }

      private static void ReadActiveSpriteTextureSet( ref GameData gameData )
      {
         var offset = gameData.Header.FileOffsets.ActiveSpriteTextureSet;
         if ( offset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid active sprite texture set header" );
         }

         gameData.ActiveSpriteTextureSet.Header = MemoryMarshal.Read<GameDataActiveSpriteTextureSetHeader>( _fileBytes.AsSpan( offset ) );
         if ( gameData.ActiveSpriteTextureSet.Header.FrameSize != Constants.SpriteFrameSize )
         {
            throw new InvalidDataException( "Game data file contains an active sprite texture set with invalid frame size" );
         }
         if ( gameData.ActiveSpriteTextureSet.Header.TextureCount < 0 )
         {
            throw new InvalidDataException( "Game data file contains an active sprite texture set with an invalid texture count" );
         }
         if ( gameData.ActiveSpriteTextureSet.Header.FrameCount < 1 )
         {
            throw new InvalidDataException( "Game data file contains an active sprite texture set with an invalid frame count" );
         }
         if ( gameData.ActiveSpriteTextureSet.Header.TextureCount % ( gameData.ActiveSpriteTextureSet.Header.FrameCount * 4 ) != 0 )
         {
            throw new InvalidDataException( "Game data file contains an active sprite texture set with a texture count that does not match the frame count" );
         }

         var pixelCount = gameData.ActiveSpriteTextureSet.Header.TextureCount *
                          gameData.ActiveSpriteTextureSet.Header.FrameCount * 4 *
                          gameData.ActiveSpriteTextureSet.Header.FrameSize * gameData.ActiveSpriteTextureSet.Header.FrameSize;
         if ( pixelCount * 4 > _fileBytes.Length - ( offset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>() ) )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of tile textures" );
         }

         gameData.ActiveSpriteTextureSet.Pixels = new uint[pixelCount];
         _fileBytes.AsSpan( offset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>(), (int)( pixelCount * 4 ) ).CopyTo( MemoryMarshal.AsBytes( gameData.ActiveSpriteTextureSet.Pixels.AsSpan() ) );
      }

      private static void ReadTileMaps( ref GameData gameData )
      {
         var offset = gameData.Header.FileOffsets.TileMaps;
         if ( offset + 4 > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid tile map header set" );
         }

         var tileMapCount = MemoryMarshal.Read<uint>( _fileBytes.AsSpan( offset ) );
         if ( offset + 4 + tileMapCount * Unsafe.SizeOf<GameDataTileMapHeader>() > _fileBytes.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of tile map headers" );
         }

         gameData.TileMaps = new GameDataTileMap[tileMapCount];
         var endOfHeaders = offset + 4 + tileMapCount * Unsafe.SizeOf<GameDataTileMapHeader>();
         var tileMapIds = new HashSet<uint>();

         for ( int i = 0; i < tileMapCount; i++ )
         {
            ReadTileMap( ref gameData, i, endOfHeaders, ref tileMapIds );
         }
      }

      private static void ReadTileMap( ref GameData gameData, int index, long endOfHeaders, ref HashSet<uint> tileMapIds )
      {
         var offset = gameData.Header.FileOffsets.TileMaps;

         gameData.TileMaps[index].Header = MemoryMarshal.Read<GameDataTileMapHeader>( _fileBytes.AsSpan( offset + 4 + index * Unsafe.SizeOf<GameDataTileMapHeader>() ) );
         if ( endOfHeaders + gameData.TileMaps[index].Header.Offset > _fileBytes!.Length )
         {
            throw new InvalidDataException( $"Game data file is too short to contain the expected tile map info for tile map {gameData.TileMaps[index].Header.Id}" );
         }

         gameData.TileMaps[index].Info = MemoryMarshal.Read<GameDataTileMapInfo>( _fileBytes.AsSpan( offset + gameData.TileMaps[index].Header.Offset ) );
         if ( offset + gameData.TileMaps[index].Header.Offset + Unsafe.SizeOf<GameDataTileMapInfo>() + ( gameData.TileMaps[index].Info.TilesX * gameData.TileMaps[index].Info.TilesY * Unsafe.SizeOf<GameDataTile>() ) > _fileBytes.Length )
         {
            throw new InvalidDataException( $"Game data file is too short to contain the expected tile data for tile map {gameData.TileMaps[index].Header.Id}" );
         }
         if ( !tileMapIds.Add( gameData.TileMaps[index].Info.Id ) )
         {
            throw new InvalidDataException( $"Game data file contains duplicate tile map id {gameData.TileMaps[index].Info.Id}" );
         }

         ReadTiles( ref gameData, index );
      }

      private static void ReadTiles( ref GameData gameData, int tileMapIndex )
      {
         var offset = gameData.Header.FileOffsets.TileMaps;

         gameData.TileMaps[tileMapIndex].Tiles = new GameDataTile[gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY];
         _fileBytes.AsSpan( offset + gameData.TileMaps[tileMapIndex].Header.Offset + Unsafe.SizeOf<GameDataTileMapInfo>(), (int)( gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY * Unsafe.SizeOf<GameDataTile>() ) ).CopyTo( MemoryMarshal.AsBytes( gameData.TileMaps[tileMapIndex].Tiles.AsSpan() ) );
         foreach ( var tile in gameData.TileMaps[tileMapIndex].Tiles )
         {
            if ( tile.IsPassable != 0 && tile.IsPassable != 1 )
            {
               throw new InvalidDataException( $"Game data file contains a tile with an invalid passability value {tile.IsPassable} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
            if ( tile.Speed >= (uint)TileSpeed.Count )
            {
               throw new InvalidDataException( $"Game data file contains a tile with an invalid speed {tile.Speed} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
            if ( tile.TextureIndex >= gameData.TileTextureSet.Header.TextureCount )
            {
               throw new InvalidDataException( $"Game data file contains a tile with an invalid texture index {tile.TextureIndex} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
         }
      }
   }
}