using DragonQuest3Editor.Enums;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   public class GameDataReader
   {
      private static byte[]? _fileBytes;

      public GameDataReader()
      {
      }

      public static GameDataRoot GetDefaultGameData()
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

      public static GameDataRoot LoadFromFile( string filePath )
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

         GameDataRoot data = new() { Header = ReadFileHeader() };
         ReadTileTextureSet( ref data );
         ReadActiveSpriteTextureSet( ref data );
         ReadTileMaps( ref data );

         return data;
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

      private static void ReadTileTextureSet( ref GameDataRoot root )
      {
         var offset = root.Header.FileOffsets.TileTextureSet;
         if ( offset + Unsafe.SizeOf<GameDataTileTextureSetHeader>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid tile texture set header" );
         }

         root.TileTextureSet.Header = MemoryMarshal.Read<GameDataTileTextureSetHeader>( _fileBytes.AsSpan( offset ) );
         if ( root.TileTextureSet.Header.TileSize != Constants.TileSize )
         {
            throw new InvalidDataException( $"Game data file contains a tile texture set with an invalid tile size, expected {Constants.TileSize}, but found {root.TileTextureSet.Header.TileSize}" );
         }
         if ( root.TileTextureSet.Header.TextureCount < 0 )
         {
            throw new InvalidDataException( "Game data file contains a tile texture set with an invalid texture count" );
         }

         var pixelCount = root.TileTextureSet.Header.TextureCount * root.TileTextureSet.Header.TileSize * root.TileTextureSet.Header.TileSize;
         if ( pixelCount * 4 > _fileBytes.Length - ( offset + Unsafe.SizeOf<GameDataTileTextureSetHeader>() ) )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of tile textures" );
         }

         root.TileTextureSet.Pixels = new uint[pixelCount];
         _fileBytes.AsSpan( offset + Unsafe.SizeOf<GameDataTileTextureSetHeader>(), (int)( pixelCount * 4 ) ).CopyTo( MemoryMarshal.AsBytes( root.TileTextureSet.Pixels.AsSpan() ) );
      }

      private static void ReadActiveSpriteTextureSet( ref GameDataRoot root )
      {
         var offset = root.Header.FileOffsets.ActiveSpriteTextureSet;
         if ( offset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid active sprite texture set header" );
         }

         root.ActiveSpriteTextureSet.Header = MemoryMarshal.Read<GameDataActiveSpriteTextureSetHeader>( _fileBytes.AsSpan( offset ) );
         if ( root.ActiveSpriteTextureSet.Header.FrameSize != Constants.SpriteFrameSize )
         {
            throw new InvalidDataException( "Game data file contains an active sprite texture set with invalid frame size" );
         }
         if ( root.ActiveSpriteTextureSet.Header.TextureCount < 0 )
         {
            throw new InvalidDataException( "Game data file contains an active sprite texture set with an invalid texture count" );
         }
         if ( root.ActiveSpriteTextureSet.Header.FrameCount < 1 )
         {
            throw new InvalidDataException( "Game data file contains an active sprite texture set with an invalid frame count" );
         }
         if ( root.ActiveSpriteTextureSet.Header.TextureCount % ( root.ActiveSpriteTextureSet.Header.FrameCount * 4 ) != 0 )
         {
            throw new InvalidDataException( "Game data file contains an active sprite texture set with a texture count that does not match the frame count" );
         }

         var pixelCount = root.ActiveSpriteTextureSet.Header.TextureCount *
                          root.ActiveSpriteTextureSet.Header.FrameCount * 4 *
                          root.ActiveSpriteTextureSet.Header.FrameSize * root.ActiveSpriteTextureSet.Header.FrameSize;
         if ( pixelCount * 4 > _fileBytes.Length - ( offset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>() ) )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of tile textures" );
         }

         root.ActiveSpriteTextureSet.Pixels = new uint[pixelCount];
         _fileBytes.AsSpan( offset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>(), (int)( pixelCount * 4 ) ).CopyTo( MemoryMarshal.AsBytes( root.ActiveSpriteTextureSet.Pixels.AsSpan() ) );
      }

      private static void ReadTileMaps( ref GameDataRoot root )
      {
         var offset = root.Header.FileOffsets.TileMaps;
         if ( offset + 4 > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid tile map header set" );
         }

         var tileMapCount = MemoryMarshal.Read<uint>( _fileBytes.AsSpan( offset ) );
         if ( offset + 4 + tileMapCount * Unsafe.SizeOf<GameDataTileMapHeader>() > _fileBytes.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of tile map headers" );
         }

         root.TileMaps = new GameDataTileMap[tileMapCount];
         var endOfHeaders = offset + 4 + tileMapCount * Unsafe.SizeOf<GameDataTileMapHeader>();
         var tileMapIds = new HashSet<uint>();

         for ( int i = 0; i < tileMapCount; i++ )
         {
            root.TileMaps[i].Header = MemoryMarshal.Read<GameDataTileMapHeader>( _fileBytes.AsSpan( offset + 4 + i * Unsafe.SizeOf<GameDataTileMapHeader>() ) );
            if ( endOfHeaders + root.TileMaps[i].Header.Offset > _fileBytes.Length )
            {
               throw new InvalidDataException( $"Game data file is too short to contain the expected tile map info for tile map {root.TileMaps[i].Header.Id}" );
            }

            root.TileMaps[i].Info = MemoryMarshal.Read<GameDataTileMapInfo>( _fileBytes.AsSpan( offset + root.TileMaps[i].Header.Offset ) );
            if ( offset + root.TileMaps[i].Header.Offset + Unsafe.SizeOf<GameDataTileMapInfo>() + ( root.TileMaps[i].Info.TilesX * root.TileMaps[i].Info.TilesY * Unsafe.SizeOf<GameDataTile>() ) > _fileBytes.Length )
            {
               throw new InvalidDataException( $"Game data file is too short to contain the expected tile data for tile map {root.TileMaps[i].Header.Id}" );
            }
            if ( !tileMapIds.Add( root.TileMaps[i].Info.Id ) )
            {
               throw new InvalidDataException( $"Game data file contains duplicate tile map id {root.TileMaps[i].Info.Id}" );
            }

            root.TileMaps[i].Tiles = new GameDataTile[root.TileMaps[i].Info.TilesX * root.TileMaps[i].Info.TilesY];
            _fileBytes.AsSpan( offset + root.TileMaps[i].Header.Offset + Unsafe.SizeOf<GameDataTileMapInfo>(), (int)( root.TileMaps[i].Info.TilesX * root.TileMaps[i].Info.TilesY * Unsafe.SizeOf<GameDataTile>() ) ).CopyTo( MemoryMarshal.AsBytes( root.TileMaps[i].Tiles.AsSpan() ) );

            foreach ( var tile in root.TileMaps[i].Tiles )
            {
               if ( tile.IsPassable != 0 && tile.IsPassable != 1 )
               {
                  throw new InvalidDataException( $"Game data file contains a tile with an invalid passability value {tile.IsPassable} in tile map {root.TileMaps[i].Header.Id}" );
               }
               if ( tile.Speed >= (uint)TileSpeed.Count )
               {
                  throw new InvalidDataException( $"Game data file contains a tile with an invalid speed {tile.Speed} in tile map {root.TileMaps[i].Header.Id}" );
               }
               if ( tile.TextureIndex >= root.TileTextureSet.Header.TextureCount )
               {
                  throw new InvalidDataException( $"Game data file contains a tile with an invalid texture index {tile.TextureIndex} in tile map {root.TileMaps[i].Header.Id}" );
               }
            }
         }
      }
   }
}