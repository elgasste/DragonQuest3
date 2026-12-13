#include <stdlib.h>
#include <string.h>

#include "file.h"
#include "game_data.h"
#include "platform.h"
#include "sprite_texture_set.h"
#include "unity.h"
#include "version.h"

global u8 g_fileData[256];
global File_t g_file;
global size_t g_filePosition;
global u32 g_openCount;
global u32 g_closeCount;
global u32 g_fatalErrorCount;
global u32 g_allocCount;
global u32 g_freeCount;

void* MemArena_AllocMem( MemArena_t* arena, size_t size )
{
   UNUSED_PARAM( arena );
   g_allocCount++;
   return malloc( size );
}

void MemArena_FreeMem( MemArena_t* arena, void* mem )
{
   UNUSED_PARAM( arena );
   g_freeCount++;
   free( mem );
}

void Platform_OpenFile( File_t* file, const char* filePath )
{
   UNUSED_PARAM( filePath );
   file->stream = g_fileData;
   file->size = g_file.size;
   g_openCount++;
}

void Platform_CloseFile( File_t* file )
{
   UNUSED_PARAM( file );
   g_closeCount++;
}

void Platform_FileSeek( File_t* file, i32 offset, i32 origin )
{
   UNUSED_PARAM( file );
   UNUSED_PARAM( origin );
   g_filePosition = (size_t)offset;
}

void Platform_ReadFileBytes( File_t* file, u8* buffer, size_t size )
{
   UNUSED_PARAM( file );
   memcpy( buffer, g_fileData + g_filePosition, size );
   g_filePosition += size;
}

void Platform_FatalError( const char* msg )
{
   UNUSED_PARAM( msg );
   g_fatalErrorCount++;
}

internal void WriteValidGameData( void )
{
   GameDataVersion_t version = { GAME_VERSION_MAJOR, GAME_VERSION_MINOR, GAME_VERSION_MAINT };
   GameDataFileOffsets_t offsets = { 32, 64, 96, 144 };
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 7, 40, Direction_Down, False, 1.0f };
   GameDataTileMapHeader_t mapOffsets[2] = { { 7, 24 }, { 9, 64 } };
   GameDataTileMapInfo_t mapInfo1;
   GameDataTileMapInfo_t mapInfo2;
   u32 tileMapCount = 2;

   memset( &mapInfo1, 0, sizeof( mapInfo1 ) );
   memset( &mapInfo2, 0, sizeof( mapInfo2 ) );
   mapInfo1.id = 7;
   mapInfo2.id = 9;

   memset( g_fileData, 0, sizeof( g_fileData ) );
   memcpy( g_fileData, GAME_DATA_MAGIC, 4 );
   memcpy( g_fileData + 4, &version, sizeof( version ) );
   memcpy( g_fileData + 7, &offsets, sizeof( offsets ) );
   GameDataTileTextureSetHeader_t tileTextureSetHeader = { 0, 0 };
   GameDataActiveSpriteTextureSetHeader_t activeSpriteTextureSetHeader = { 0, 0, 0 };
   memcpy( g_fileData + offsets.tileTextureSet, &tileTextureSetHeader, sizeof( tileTextureSetHeader ) );
   memcpy( g_fileData + offsets.activeSpriteTextureSet, &activeSpriteTextureSetHeader, sizeof( activeSpriteTextureSetHeader ) );
   memcpy( g_fileData + offsets.startupInfo, &startupInfo, sizeof( startupInfo ) );
   memcpy( g_fileData + offsets.tileMaps, &tileMapCount, sizeof( tileMapCount ) );
   memcpy( g_fileData + offsets.tileMaps + sizeof( tileMapCount ), mapOffsets, sizeof( mapOffsets ) );
   memcpy( g_fileData + offsets.tileMaps + mapOffsets[0].offset, &mapInfo1, sizeof( mapInfo1 ) );
   memcpy( g_fileData + offsets.tileMaps + mapOffsets[1].offset, &mapInfo2, sizeof( mapInfo2 ) );
   g_file.size = sizeof( g_fileData );
}

internal GameData_t* CreateGameData( void )
{
   return GameData_Create( (MemArena_t*)1, "test.dw3d" );
}

void setUp( void )
{
   memset( g_fileData, 0, sizeof( g_fileData ) );
   g_file.stream = 0;
   g_file.size = 0;
   g_filePosition = 0;
   g_openCount = 0;
   g_closeCount = 0;
   g_fatalErrorCount = 0;
   g_allocCount = 0;
   g_freeCount = 0;
}

void tearDown( void ) {}

void test_GameData_GetStructSize_ReturnsNonZeroSize( void )
{
   TEST_ASSERT_GREATER_THAN_size_t( 0, GameData_GetStructSize() );
}

void test_GameData_Create_LoadsMetadataAndTileMapOffsets( void )
{
   GameDataFileOffsets_t expectedFileOffsets = { 32, 64, 96, 144 };
   GameData_t* gameData;
   GameDataTileMapHeader_t offset;

   WriteValidGameData();
   gameData = CreateGameData();

   TEST_ASSERT_NOT_NULL( gameData );
   TEST_ASSERT_EQUAL_UINT( 1, g_openCount );
   TEST_ASSERT_EQUAL_UINT( 0, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 2, GameData_GetTileMapCount( gameData ) );
   TEST_ASSERT_EQUAL_UINT8( GAME_VERSION_MAJOR, GameData_GetVersion( gameData ).major );
   TEST_ASSERT_EQUAL_UINT8( GAME_VERSION_MINOR, GameData_GetVersion( gameData ).minor );
   TEST_ASSERT_EQUAL_UINT8( GAME_VERSION_MAINT, GameData_GetVersion( gameData ).maint );
   TEST_ASSERT_EQUAL_INT( expectedFileOffsets.tileTextureSet, GameData_GetFileOffsets( gameData ).tileTextureSet );
   TEST_ASSERT_EQUAL_INT( expectedFileOffsets.activeSpriteTextureSet, GameData_GetFileOffsets( gameData ).activeSpriteTextureSet );
   TEST_ASSERT_EQUAL_INT( expectedFileOffsets.startupInfo, GameData_GetFileOffsets( gameData ).startupInfo );
   TEST_ASSERT_EQUAL_INT( expectedFileOffsets.tileMaps, GameData_GetFileOffsets( gameData ).tileMaps );

   offset = GameData_GetTileMapOffset( gameData, 9 );
   TEST_ASSERT_EQUAL_UINT( 9, offset.id );
   TEST_ASSERT_EQUAL_INT( 64, offset.offset );
   offset = GameData_GetTileMapOffset( gameData, 99 );
   TEST_ASSERT_EQUAL_UINT( 0, offset.id );
   TEST_ASSERT_EQUAL_INT( -1, offset.offset );
   TEST_ASSERT_TRUE( GameData_HasTileMap( gameData, 7 ) );
   TEST_ASSERT_TRUE( GameData_HasTileMap( gameData, 9 ) );
   TEST_ASSERT_FALSE( GameData_HasTileMap( gameData, 99 ) );
   TEST_ASSERT_EQUAL_UINT( 4, GameData_GetStartupInfo( gameData ).playerCount );
   TEST_ASSERT_EQUAL_INT( 12, GameData_GetStartupInfo( gameData ).playerSpriteSizeX );
   TEST_ASSERT_EQUAL_INT( 12, GameData_GetStartupInfo( gameData ).playerSpriteSizeY );
   TEST_ASSERT_EQUAL_INT( -2, GameData_GetStartupInfo( gameData ).playerSpriteOffsetX );
   TEST_ASSERT_EQUAL_INT( -4, GameData_GetStartupInfo( gameData ).playerSpriteOffsetY );
   TEST_ASSERT_EQUAL_UINT( 7, GameData_GetStartupInfo( gameData ).startTileMapId );
   TEST_ASSERT_EQUAL_UINT( 40, GameData_GetStartupInfo( gameData ).startTileMapTileIndex );
   TEST_ASSERT_EQUAL_INT( Direction_Down, GameData_GetStartupInfo( gameData ).startPlayerDirection );
   TEST_ASSERT_FALSE( GameData_GetStartupInfo( gameData ).isAM );
   TEST_ASSERT_EQUAL_FLOAT( 1.0f, GameData_GetStartupInfo( gameData ).daylightFactor );

   GameData_Free( gameData, (MemArena_t*)1 );
   TEST_ASSERT_EQUAL_UINT( 1, g_closeCount );
}

void test_GameData_Create_LoadsNonDefaultStartupDaylight( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 7, 40, Direction_Down, True, 0.25f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NOT_NULL( gameData );
   TEST_ASSERT_TRUE( GameData_GetStartupInfo( gameData ).isAM );
   TEST_ASSERT_EQUAL_FLOAT( 0.25f, GameData_GetStartupInfo( gameData ).daylightFactor );
   GameData_Free( gameData, (MemArena_t*)1 );
}

void test_GameData_SetTileMapOffsets_ReplacesOffsetsAndCount( void )
{
   GameDataTileMapHeader_t* offsets;
   GameData_t* gameData;

   WriteValidGameData();
   gameData = CreateGameData();
   offsets = (GameDataTileMapHeader_t*)malloc( sizeof( GameDataTileMapHeader_t ) );
   offsets[0].id = 42;
   offsets[0].offset = 84;
   GameData_SetTileMapOffsets( gameData, offsets, 1 );

   TEST_ASSERT_EQUAL_UINT( 1, GameData_GetTileMapCount( gameData ) );
   TEST_ASSERT_EQUAL_UINT( 42, GameData_GetTileMapOffset( gameData, 42 ).id );
   TEST_ASSERT_EQUAL_INT( 84, GameData_GetTileMapOffset( gameData, 42 ).offset );

   GameData_Free( gameData, (MemArena_t*)1 );
}

void test_GameData_Free_ReleasesGameDataAndFileAllocations( void )
{
   GameData_t* gameData;

   WriteValidGameData();
   gameData = CreateGameData();
   GameData_Free( gameData, (MemArena_t*)1 );

   TEST_ASSERT_EQUAL_UINT( 3, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_freeCount );
   TEST_ASSERT_EQUAL_UINT( 1, g_closeCount );
}

void test_GameData_Create_InvalidMetadataCleansUpAllocatedObjects( void )
{
   GameData_t* gameData;

   WriteValidGameData();
   g_fileData[0] = 'X';
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_EQUAL_UINT( 2, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 1, g_openCount );
   TEST_ASSERT_EQUAL_UINT( 1, g_closeCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_freeCount );
}

void test_GameData_Create_InvalidFileOffsetCleansUpAllocatedObjects( void )
{
   GameDataFileOffsets_t offsets = { 256, 64, 96, 144 };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 7, &offsets, sizeof( offsets ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_EQUAL_UINT( 2, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_freeCount );
   TEST_ASSERT_EQUAL_UINT( 1, g_closeCount );
}

void test_GameData_Create_TruncatedTileTexturesIsRejected( void )
{
   GameDataFileOffsets_t offsets = { 32, 32, 32, 32 };
   GameDataTileTextureSetHeader_t tileTextureSetHeader = { 1, 1 };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 7, &offsets, sizeof( offsets ) );
   memcpy( g_fileData + 32, &tileTextureSetHeader, sizeof( tileTextureSetHeader ) );
   g_file.size = 43;
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_EQUAL_UINT( 2, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_freeCount );
}

void test_GameData_Create_TruncatedActiveSpriteTexturesIsRejected( void )
{
   GameDataFileOffsets_t offsets = { 32, 64, 64, 144 };
   GameDataActiveSpriteTextureSetHeader_t activeSpriteTextureSetHeader = { 1, 1, 1 };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 7, &offsets, sizeof( offsets ) );
   memcpy( g_fileData + offsets.activeSpriteTextureSet, &activeSpriteTextureSetHeader, sizeof( activeSpriteTextureSetHeader ) );
   g_file.size = 79;
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_EQUAL_UINT( 2, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_freeCount );
}

void test_GameData_Create_TruncatedNamedActiveSpriteTextureIsRejected( void )
{
   GameDataFileOffsets_t offsets = { 32, 64, 64, 144 };
   GameDataActiveSpriteTextureSetHeader_t activeSpriteTextureSetHeader = { 1, 1, 1 };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 7, &offsets, sizeof( offsets ) );
   memcpy( g_fileData + offsets.activeSpriteTextureSet, &activeSpriteTextureSetHeader, sizeof( activeSpriteTextureSetHeader ) );
   g_file.size = 64 + sizeof( activeSpriteTextureSetHeader ) + SPRITE_TEXTURE_NAME_SIZE + ( 15 * sizeof( u32 ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_EQUAL_UINT( 2, g_fatalErrorCount );
}

void test_GameData_Create_TruncatedTileMapInfoIsRejected( void )
{
   GameDataTileMapHeader_t tileMapHeader = { 7, 104 };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 148, &tileMapHeader, sizeof( tileMapHeader ) );
   g_file.size = 220;
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_freeCount );
}

void test_GameData_Create_TruncatedTileMapDataIsRejected( void )
{
   GameDataFileOffsets_t offsets = { 32, 64, 96, 144 };
   GameDataTileMapHeader_t tileMapHeader = { 7, 64 };
   GameDataTileMapInfo_t tileMapInfo;
   GameData_t* gameData;

   memset( &tileMapInfo, 0, sizeof( tileMapInfo ) );
   tileMapInfo.id = 7;
   tileMapInfo.tilesX = 1;
   tileMapInfo.tilesY = 1;
   tileMapInfo.portalCount = 1;
   tileMapInfo.npcCount = 1;

   WriteValidGameData();
   memcpy( g_fileData + 148, &tileMapHeader, sizeof( tileMapHeader ) );
   memcpy( g_fileData + offsets.tileMaps + tileMapHeader.offset, &tileMapInfo, sizeof( tileMapInfo ) );
   g_file.size = 232;
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_freeCount );
}

void test_GameData_Create_TruncatedStartupInfoIsRejectedAndFreed( void )
{
   GameDataFileOffsets_t offsets = { 32, 64, 256, 144 };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 7, &offsets, sizeof( offsets ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_freeCount );
   TEST_ASSERT_EQUAL_UINT( 1, g_closeCount );
}

void test_GameData_Create_StartupInfoOffsetBeyondFileIsRejected( void )
{
   GameDataFileOffsets_t offsets = { 32, 64, 257, 144 };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 7, &offsets, sizeof( offsets ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 2, g_freeCount );
}

void test_GameData_Create_InvalidStartupInfoIsRejectedAndFreed( void )
{
   GameDataStartupInfo_t startupInfo = { 0, 12, 12, -2, -4, 7, 40, Direction_Down, False, 1.0f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_allocCount );
   TEST_ASSERT_EQUAL_UINT( 3, g_freeCount );
   TEST_ASSERT_EQUAL_UINT( 1, g_closeCount );
}

void test_GameData_Create_ExcessivePlayerCountIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { GAME_DATA_MAX_PLAYERS + 1, 12, 12, -2, -4, 7, 40, Direction_Down, False, 1.0f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

void test_GameData_Create_InvalidPlayerSpriteSizeIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 0, 12, -2, -4, 7, 40, Direction_Down, False, 1.0f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

void test_GameData_Create_InvalidDirectionIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 7, 40, Direction_Count, False, 1.0f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

void test_GameData_Create_NegativeDirectionIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 7, 40, (Direction_t)-1, False, 1.0f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

void test_GameData_Create_InvalidIsAmValueIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 7, 40, Direction_Down, 2, 1.0f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

void test_GameData_Create_NegativeIsAmValueIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 7, 40, Direction_Down, -1, 1.0f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

void test_GameData_Create_InvalidDaylightFactorIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 7, 40, Direction_Down, False, 1.1f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

void test_GameData_Create_NegativeDaylightFactorIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 7, 40, Direction_Down, False, -0.1f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

void test_GameData_Create_UnknownStartupTileMapIsRejected( void )
{
   GameDataStartupInfo_t startupInfo = { 4, 12, 12, -2, -4, 99, 40, Direction_Down, False, 1.0f };
   GameData_t* gameData;

   WriteValidGameData();
   memcpy( g_fileData + 96, &startupInfo, sizeof( startupInfo ) );
   gameData = CreateGameData();

   TEST_ASSERT_NULL( gameData );
   TEST_ASSERT_NOT_EQUAL_UINT( 0, g_fatalErrorCount );
}

int main( void )
{
   UNITY_BEGIN();

   RUN_TEST( test_GameData_GetStructSize_ReturnsNonZeroSize );

   RUN_TEST( test_GameData_Create_LoadsMetadataAndTileMapOffsets );
   RUN_TEST( test_GameData_Create_LoadsNonDefaultStartupDaylight );

   RUN_TEST( test_GameData_SetTileMapOffsets_ReplacesOffsetsAndCount );

   RUN_TEST( test_GameData_Free_ReleasesGameDataAndFileAllocations );
   
   RUN_TEST( test_GameData_Create_InvalidMetadataCleansUpAllocatedObjects );
   RUN_TEST( test_GameData_Create_InvalidFileOffsetCleansUpAllocatedObjects );
   RUN_TEST( test_GameData_Create_TruncatedTileTexturesIsRejected );
   RUN_TEST( test_GameData_Create_TruncatedActiveSpriteTexturesIsRejected );
   RUN_TEST( test_GameData_Create_TruncatedNamedActiveSpriteTextureIsRejected );
   RUN_TEST( test_GameData_Create_TruncatedTileMapInfoIsRejected );
   RUN_TEST( test_GameData_Create_TruncatedTileMapDataIsRejected );
   RUN_TEST( test_GameData_Create_TruncatedStartupInfoIsRejectedAndFreed );
   RUN_TEST( test_GameData_Create_StartupInfoOffsetBeyondFileIsRejected );
   RUN_TEST( test_GameData_Create_InvalidStartupInfoIsRejectedAndFreed );
   RUN_TEST( test_GameData_Create_ExcessivePlayerCountIsRejected );
   RUN_TEST( test_GameData_Create_InvalidPlayerSpriteSizeIsRejected );
   RUN_TEST( test_GameData_Create_InvalidDirectionIsRejected );
   RUN_TEST( test_GameData_Create_NegativeDirectionIsRejected );
   RUN_TEST( test_GameData_Create_InvalidIsAmValueIsRejected );
   RUN_TEST( test_GameData_Create_NegativeIsAmValueIsRejected );
   RUN_TEST( test_GameData_Create_InvalidDaylightFactorIsRejected );
   RUN_TEST( test_GameData_Create_NegativeDaylightFactorIsRejected );
   RUN_TEST( test_GameData_Create_UnknownStartupTileMapIsRejected );

   return UNITY_END();
}
