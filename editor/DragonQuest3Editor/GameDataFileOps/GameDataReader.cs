using DragonQuest3Editor.Enums;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   public class GameDataReader
   {
      private byte[]? _fileBytes;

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
                  StartupInfo = 0,
                  TileMaps = 0
               }
            },

            StartupInfo = new GameDataStartupInfo
            {
               PlayerCount = 1,
               PlayerSpriteSizeX = Constants.SpriteHitBoxSize,
               PlayerSpriteSizeY = Constants.SpriteHitBoxSize,
               PlayerSpriteOffsetX = Constants.SpriteOffsetX,
               PlayerSpriteOffsetY = Constants.SpriteOffsetY,
               StartPlayerDirection = (int)Direction.Down,
               IsAM = 0,
               DaylightFactor = 1.0f, // noon
               StartTileMapId = 0,
               StartTileMapTileIndex = 0
            }
         };
      }

      public GameData ReadFromFile( string filePath )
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
         ReadStartupInfo( ref gameData );
         ReadTileMaps( ref gameData );
         ValidateStartupInfo( gameData );

         return gameData;
      }

      private GameDataHeader ReadFileHeader()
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

      private void ReadTileTextureSet( ref GameData gameData )
      {
         var chunkOffset = gameData.Header.FileOffsets.TileTextureSet;
         if ( chunkOffset + Unsafe.SizeOf<GameDataTileTextureSetHeader>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid tile texture set header" );
         }

         gameData.TileTextureSet.Header = MemoryMarshal.Read<GameDataTileTextureSetHeader>( _fileBytes.AsSpan( chunkOffset ) );
         if ( gameData.TileTextureSet.Header.TileSize != Constants.TileSize )
         {
            throw new InvalidDataException( $"Game data file contains a tile texture set with an invalid tile size, expected {Constants.TileSize}, but found {gameData.TileTextureSet.Header.TileSize}" );
         }
         if ( gameData.TileTextureSet.Header.TextureCount < 0 )
         {
            throw new InvalidDataException( "Game data file contains a tile texture set with an invalid texture count" );
         }

         var pixelCount = gameData.TileTextureSet.Header.TextureCount * gameData.TileTextureSet.Header.TileSize * gameData.TileTextureSet.Header.TileSize;
         if ( pixelCount * 4 > _fileBytes.Length - ( chunkOffset + Unsafe.SizeOf<GameDataTileTextureSetHeader>() ) )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of tile textures" );
         }

         gameData.TileTextureSet.Pixels = new uint[pixelCount];
         _fileBytes.AsSpan( chunkOffset + Unsafe.SizeOf<GameDataTileTextureSetHeader>(), (int)( pixelCount * 4 ) ).CopyTo( MemoryMarshal.AsBytes( gameData.TileTextureSet.Pixels.AsSpan() ) );
      }

      private void ReadActiveSpriteTextureSet( ref GameData gameData )
      {
         var chunkOffset = gameData.Header.FileOffsets.ActiveSpriteTextureSet;
         if ( chunkOffset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid active sprite texture set header" );
         }

         gameData.ActiveSpriteTextureSet.Header = MemoryMarshal.Read<GameDataActiveSpriteTextureSetHeader>( _fileBytes.AsSpan( chunkOffset ) );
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

         var pixelsPerTexture = gameData.ActiveSpriteTextureSet.Header.FrameCount * 4 *
                                gameData.ActiveSpriteTextureSet.Header.FrameSize * gameData.ActiveSpriteTextureSet.Header.FrameSize;
         var totalPixelCount = gameData.ActiveSpriteTextureSet.Header.TextureCount * pixelsPerTexture;
         var nameCount = gameData.ActiveSpriteTextureSet.Header.TextureCount * Constants.ActiveSpriteNameLength;
         if ( ( totalPixelCount * 4 ) + nameCount > _fileBytes.Length - ( chunkOffset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>() ) )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of active sprite textures" );
         }

         gameData.ActiveSpriteTextureSet.Textures = new GameDataActiveSpriteTexture[gameData.ActiveSpriteTextureSet.Header.TextureCount];

         var textureSize = Constants.ActiveSpriteNameLength + (int)( pixelsPerTexture * 4 );
         var texturesOffset = chunkOffset + Unsafe.SizeOf<GameDataActiveSpriteTextureSetHeader>();

         for ( int i = 0; i < gameData.ActiveSpriteTextureSet.Header.TextureCount; i++ )
         {
            var offset = texturesOffset + i * textureSize;

            var nameBytes = _fileBytes.AsSpan( offset, Constants.ActiveSpriteNameLength );
            var nameNullIndex = nameBytes.IndexOf( (byte)0 );
            var nameLength = nameNullIndex >= 0 ? nameNullIndex : nameBytes.Length;
            gameData.ActiveSpriteTextureSet.Textures[i].Name = System.Text.Encoding.ASCII.GetString( nameBytes[..nameLength] );

            gameData.ActiveSpriteTextureSet.Textures[i].Pixels = new uint[pixelsPerTexture];
            var pixelsOffset = offset + Constants.ActiveSpriteNameLength;
            _fileBytes.AsSpan( pixelsOffset, (int)( pixelsPerTexture * 4 ) ).CopyTo( MemoryMarshal.AsBytes( gameData.ActiveSpriteTextureSet.Textures[i].Pixels.AsSpan() ) );
         }
      }

      private void ReadStartupInfo( ref GameData gameData )
      {
         var chunkOffset = gameData.Header.FileOffsets.StartupInfo;
         if ( chunkOffset + Unsafe.SizeOf<GameDataStartupInfo>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain valid startup info" );
         }

         gameData.StartupInfo = MemoryMarshal.Read<GameDataStartupInfo>( _fileBytes.AsSpan( chunkOffset ) );
      }

      private void ReadTileMaps( ref GameData gameData )
      {
         var chunkOffset = gameData.Header.FileOffsets.TileMaps;
         if ( chunkOffset + 4 > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid tile map header set" );
         }

         var tileMapCount = MemoryMarshal.Read<uint>( _fileBytes.AsSpan( chunkOffset ) );
         if ( chunkOffset + 4 + tileMapCount * Unsafe.SizeOf<GameDataTileMapHeader>() > _fileBytes.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain the expected number of tile map headers" );
         }

         gameData.TileMaps = new GameDataTileMap[tileMapCount];
         var endOfHeaders = chunkOffset + 4 + tileMapCount * Unsafe.SizeOf<GameDataTileMapHeader>();
         var tileMapIds = new HashSet<uint>();

         for ( int i = 0; i < tileMapCount; i++ )
         {
            ReadTileMap( ref gameData, i, endOfHeaders, ref tileMapIds );
         }

         ValidatePortals( ref gameData );
      }

      private void ReadTileMap( ref GameData gameData, int index, long endOfHeaders, ref HashSet<uint> tileMapIds )
      {
         var chunkOffset = gameData.Header.FileOffsets.TileMaps;

         gameData.TileMaps[index].Header = MemoryMarshal.Read<GameDataTileMapHeader>( _fileBytes.AsSpan( chunkOffset + 4 + index * Unsafe.SizeOf<GameDataTileMapHeader>() ) );
         if ( endOfHeaders + gameData.TileMaps[index].Header.Offset > _fileBytes!.Length )
         {
            throw new InvalidDataException( $"Game data file is too short to contain the expected tile map info for tile map {gameData.TileMaps[index].Header.Id}" );
         }

         gameData.TileMaps[index].Info = ReadTileMapInfo( chunkOffset + gameData.TileMaps[index].Header.Offset );
         if ( !tileMapIds.Add( gameData.TileMaps[index].Info.Id ) )
         {
            throw new InvalidDataException( $"Game data file contains duplicate tile map id {gameData.TileMaps[index].Info.Id}" );
         }

         ReadTiles( ref gameData, index );
         ReadPortals( ref gameData, index );
         ReadNpcs( ref gameData, index );
      }

      private GameDataTileMapInfo ReadTileMapInfo( int offset )
      {
         if ( offset + Constants.GameDataTileMapInfoSize > _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid tile map info" );
         }

         var span = _fileBytes.AsSpan( offset );

         var id = MemoryMarshal.Read<uint>( span );

         var nameBytes = span.Slice( 4, Constants.TileMapNameLength );
         var nameNullIndex = nameBytes.IndexOf( (byte)0 );
         var nameLength = nameNullIndex >= 0 ? nameNullIndex : nameBytes.Length;
         var name = System.Text.Encoding.ASCII.GetString( nameBytes[..nameLength] );

         var fieldsOffset = 4 + Constants.TileMapNameLength;
         var tilesX = MemoryMarshal.Read<uint>( span[fieldsOffset..] );
         var tilesY = MemoryMarshal.Read<uint>( span[( fieldsOffset + 4 )..] );
         var portalCount = MemoryMarshal.Read<uint>( span[( fieldsOffset + 8 )..] );
         var npcCount = MemoryMarshal.Read<uint>( span[( fieldsOffset + 12 )..] );
         var flags = MemoryMarshal.Read<uint>( span[( fieldsOffset + 16 )..] );

         return new GameDataTileMapInfo
         {
            Id = id,
            Name = name,
            TilesX = tilesX,
            TilesY = tilesY,
            PortalCount = portalCount,
            NpcCount = npcCount,
            Flags = flags
         };
      }

      private void ReadTiles( ref GameData gameData, int tileMapIndex )
      {
         var chunkOffset = gameData.Header.FileOffsets.TileMaps;
         if ( chunkOffset + gameData.TileMaps[tileMapIndex].Header.Offset + Constants.GameDataTileMapInfoSize + ( gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY * Unsafe.SizeOf<GameDataTile>() ) > _fileBytes!.Length )
         {
            throw new InvalidDataException( $"Game data file is too short to contain the expected tile data for tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
         }

         gameData.TileMaps[tileMapIndex].Tiles = new GameDataTile[gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY];
         _fileBytes.AsSpan( chunkOffset + gameData.TileMaps[tileMapIndex].Header.Offset + Constants.GameDataTileMapInfoSize, (int)( gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY * Unsafe.SizeOf<GameDataTile>() ) ).CopyTo( MemoryMarshal.AsBytes( gameData.TileMaps[tileMapIndex].Tiles.AsSpan() ) );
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

      private void ReadPortals( ref GameData gameData, int tileMapIndex )
      {
         var chunkOffset = gameData.Header.FileOffsets.TileMaps;
         var portalsOffset = chunkOffset + gameData.TileMaps[tileMapIndex].Header.Offset + Constants.GameDataTileMapInfoSize + ( gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY * Unsafe.SizeOf<GameDataTile>() );
         if ( portalsOffset + gameData.TileMaps[tileMapIndex].Info.PortalCount * Unsafe.SizeOf<GameDataPortalInfo>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( $"Game data file is too short to contain the expected portal data for tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
         }

         gameData.TileMaps[tileMapIndex].Portals = new GameDataPortalInfo[gameData.TileMaps[tileMapIndex].Info.PortalCount];
         _fileBytes.AsSpan( (int)portalsOffset, (int)( gameData.TileMaps[tileMapIndex].Info.PortalCount * Unsafe.SizeOf<GameDataPortalInfo>() ) ).CopyTo( MemoryMarshal.AsBytes( gameData.TileMaps[tileMapIndex].Portals.AsSpan() ) );
         foreach ( var portal in gameData.TileMaps[tileMapIndex].Portals )
         {
            if ( portal.SourceTileIndex >= gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY )
            {
               throw new InvalidDataException( $"Game data file contains a portal with an invalid source tile index {portal.SourceTileIndex} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
            if ( portal.DestinationDir >= (uint)Direction.Count )
            {
               throw new InvalidDataException( $"Game data file contains a portal with an invalid destination direction {portal.DestinationDir} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
         }
      }

      private void ReadNpcs( ref GameData gameData, int tileMapIndex )
      {
         var chunkOffset = gameData.Header.FileOffsets.TileMaps;
         var npcsOffset = chunkOffset + gameData.TileMaps[tileMapIndex].Header.Offset + Constants.GameDataTileMapInfoSize + ( gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY * Unsafe.SizeOf<GameDataTile>() ) + ( gameData.TileMaps[tileMapIndex].Info.PortalCount * Unsafe.SizeOf<GameDataPortalInfo>() );
         if ( npcsOffset + gameData.TileMaps[tileMapIndex].Info.NpcCount * Unsafe.SizeOf<GameDataNpcInfo>() > _fileBytes!.Length )
         {
            throw new InvalidDataException( $"Game data file is too short to contain the expected NPC data for tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
         }

         gameData.TileMaps[tileMapIndex].Npcs = new GameDataNpcInfo[gameData.TileMaps[tileMapIndex].Info.NpcCount];
         _fileBytes.AsSpan( (int)npcsOffset, (int)( gameData.TileMaps[tileMapIndex].Info.NpcCount * Unsafe.SizeOf<GameDataNpcInfo>() ) ).CopyTo( MemoryMarshal.AsBytes( gameData.TileMaps[tileMapIndex].Npcs.AsSpan() ) );
         foreach ( var npc in gameData.TileMaps[tileMapIndex].Npcs )
         {
            if ( npc.TileIndex >= gameData.TileMaps[tileMapIndex].Info.TilesX * gameData.TileMaps[tileMapIndex].Info.TilesY )
            {
               throw new InvalidDataException( $"Game data file contains an NPC with an invalid tile index {npc.TileIndex} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
            if ( npc.Width <= 0 || npc.Height <= 0 )
            {
               throw new InvalidDataException( $"Game data file contains an NPC with an invalid width {npc.Width} or height {npc.Height} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
            if ( npc.Direction >= (uint)Direction.Count )
            {
               throw new InvalidDataException( $"Game data file contains an NPC with an invalid direction {npc.Direction} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
            if ( npc.SpriteTextureIndex >= gameData.ActiveSpriteTextureSet.Header.TextureCount )
            {
               throw new InvalidDataException( $"Game data file contains an NPC with an invalid sprite texture index {npc.SpriteTextureIndex} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
            if ( npc.Wanders != 0 && npc.Wanders != 1 )
            {
               throw new InvalidDataException( $"Game data file contains an NPC with an invalid wanders value {npc.Wanders} in tile map {gameData.TileMaps[tileMapIndex].Header.Id}" );
            }
         }
      }

      private static void ValidatePortals( ref GameData gameData )
      {
         foreach ( var tileMap in gameData.TileMaps )
         {
            foreach ( var portal in tileMap.Portals )
            {
               if ( !gameData.TileMaps.Any( tm => tm.Info.Id == portal.DestinationTileMapId ) )
               {
                  throw new InvalidDataException( $"Game data file contains a portal in tile map {tileMap.Header.Id} that points to a non-existent target tile map {portal.DestinationTileMapId}" );
               }
               if ( portal.SourceTileIndex >= tileMap.Info.TilesX * tileMap.Info.TilesY )
               {
                  throw new InvalidDataException( $"Game data file contains a portal in tile map {tileMap.Header.Id} that points to an invalid source tile index {portal.DestinationTileIndex} in tile map {portal.DestinationTileMapId}" );
               }
               if ( portal.DestinationTileIndex >= gameData.TileMaps.First( tm => tm.Info.Id == portal.DestinationTileMapId ).Info.TilesX * gameData.TileMaps.First( tm => tm.Info.Id == portal.DestinationTileMapId ).Info.TilesY )
               {
                  throw new InvalidDataException( $"Game data file contains a portal in tile map {tileMap.Header.Id} that points to an invalid target tile index {portal.DestinationTileIndex} in tile map {portal.DestinationTileMapId}" );
               }
            }
         }
      }

      private static void ValidateStartupInfo( GameData gameData )
      {
         if ( gameData.StartupInfo.PlayerCount == 0 || gameData.StartupInfo.PlayerCount > Constants.MaxPlayers )
         {
            throw new InvalidDataException( $"Game data file contains an invalid player count {gameData.StartupInfo.PlayerCount}, maximum allowed is {Constants.MaxPlayers}" );
         }
         if ( gameData.StartupInfo.PlayerSpriteSizeX != Constants.SpriteHitBoxSize || gameData.StartupInfo.PlayerSpriteSizeY != Constants.SpriteHitBoxSize )
         {
            throw new InvalidDataException( $"Game data file contains an invalid player sprite size {gameData.StartupInfo.PlayerSpriteSizeX}x{gameData.StartupInfo.PlayerSpriteSizeY}" );
         }
         if ( gameData.StartupInfo.PlayerSpriteOffsetX != Constants.SpriteOffsetX || gameData.StartupInfo.PlayerSpriteOffsetY != Constants.SpriteOffsetY )
         {
            throw new InvalidDataException( $"Game data file contains an invalid player sprite offset {gameData.StartupInfo.PlayerSpriteOffsetX},{gameData.StartupInfo.PlayerSpriteOffsetY}" );
         }
         if ( gameData.StartupInfo.StartPlayerDirection < 0 || gameData.StartupInfo.StartPlayerDirection >= (int)Direction.Count )
         {
            throw new InvalidDataException( $"Game data file contains an invalid start player direction {gameData.StartupInfo.StartPlayerDirection}" );
         }
         if ( gameData.StartupInfo.IsAM != 0 && gameData.StartupInfo.IsAM != 1 )
         {
            throw new InvalidDataException( $"Game data file contains an invalid IsAM value {gameData.StartupInfo.IsAM}" );
         }
         if ( gameData.StartupInfo.DaylightFactor < 0.0f || gameData.StartupInfo.DaylightFactor > 1.0f )
         {
            throw new InvalidDataException( $"Game data file contains an invalid daylight factor {gameData.StartupInfo.DaylightFactor}" );
         }

         if ( !gameData.TileMaps.Any( tm => tm.Info.Id == gameData.StartupInfo.StartTileMapId ) )
         {
            throw new InvalidDataException( $"Game data file contains a startup tile map id {gameData.StartupInfo.StartTileMapId} that does not exist in the tile maps" );
         }

         var startTileMap = gameData.TileMaps.First( tm => tm.Info.Id == gameData.StartupInfo.StartTileMapId );
         if ( gameData.StartupInfo.StartTileMapTileIndex >= startTileMap.Info.TilesX * startTileMap.Info.TilesY )
         {
            throw new InvalidDataException( $"Game data file contains a startup tile index {gameData.StartupInfo.StartTileMapTileIndex} that is out of bounds for the tile map {gameData.StartupInfo.StartTileMapId}" );
         }
      }
   }
}