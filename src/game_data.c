#include <string.h>

#include "file.h"
#include "game_data.h"
#include "mem_arena.h"
#include "platform.h"
#include "version.h"

struct GameData_t
{
   File_t* file;
   GameDataHeader_t header;

   GameDataTileMapHeaderSet_t tileMapHeaders;
};

internal b32 GameData_LoadMetaData( GameData_t* gameData );
internal b32 GameData_LoadTileMapOffsets( GameData_t* gameData, MemArena_t* memArena );
internal b32 GameData_IsValid( GameData_t* gameData, MemArena_t* memArena );
internal b32 GameData_CheckValidFileOffsets( GameData_t* gameData, MemArena_t* memArena );

size_t GameData_GetStructSize( void )
{
   return sizeof( GameData_t );
}

GameData_t* GameData_Create( MemArena_t* memArena, const char* filePath )
{
   GameData_t* gameData = (GameData_t*)MemArena_AllocMem( memArena, sizeof( GameData_t ) );

   gameData->file = (File_t*)MemArena_AllocMem( memArena, sizeof( File_t ) );
   Platform_OpenFile(gameData->file, filePath );

   if ( !GameData_LoadMetaData( gameData ) ||
        !GameData_LoadTileMapOffsets( gameData, memArena ) ||
        !GameData_IsValid( gameData, memArena ) )
   {
      Platform_FatalError( "failed to load game data." );
      Platform_CloseFile( gameData->file );
      MemArena_FreeMem( memArena, gameData->file );
      MemArena_FreeMem( memArena, gameData );
      return 0;
   }

   return gameData;
}

void GameData_Free( GameData_t* gameData, MemArena_t* memArena )
{
   Platform_CloseFile( gameData->file );

   MemArena_FreeMem( memArena, gameData->tileMapHeaders.tileMapHeaders );
   MemArena_FreeMem( memArena, gameData->file );
   MemArena_FreeMem( memArena, gameData );
}

File_t* GameData_GetFile( GameData_t* gameData )
{
   return gameData->file;
}

GameDataVersion_t GameData_GetVersion( GameData_t* gameData )
{
   return gameData->header.version;
}

GameDataFileOffsets_t GameData_GetFileOffsets( GameData_t* gameData )
{
   return gameData->header.fileOffsets;
}

GameDataTileMapHeader_t GameData_GetTileMapOffset( GameData_t* gameData, u32 tileMapId )
{
   u32 i;
   GameDataTileMapHeader_t notFoundHeader;

   for ( i = 0; i < gameData->tileMapHeaders.tileMapCount; i++ )
   {
      if ( gameData->tileMapHeaders.tileMapHeaders[i].id == tileMapId )
      {
         return gameData->tileMapHeaders.tileMapHeaders[i];
      }
   }

   notFoundHeader.id = 0;
   notFoundHeader.offset = -1;
   return notFoundHeader;
}

u32 GameData_GetTileMapCount( GameData_t* gameData )
{
   return gameData->tileMapHeaders.tileMapCount;
}

void GameData_SetTileMapOffsets( GameData_t* gameData, GameDataTileMapHeader_t* headers, u32 count )
{
   gameData->tileMapHeaders.tileMapHeaders = headers;
   gameData->tileMapHeaders.tileMapCount = count;
}

internal b32 GameData_LoadMetaData( GameData_t* gameData )
{
   File_t* file;

   file = GameData_GetFile( gameData );
   if ( file->size < (i32)sizeof( GameDataHeader_t ) )
   {
      Platform_FatalError( "game data file is too small to contain meta data." );
      return False;
   }

   Platform_FileSeek( file, 0, 0 );
   Platform_ReadFileBytes( file, (u8*)&gameData->header, sizeof( GameDataHeader_t ) );

   if ( strncmp( gameData->header.magic, GAME_DATA_MAGIC, 4 ) != 0 )
   {
      Platform_FatalError( "game data file has an invalid magic number." );
      return False;
   }

   if ( gameData->header.version.major != GAME_VERSION_MAJOR ||
        gameData->header.version.minor != GAME_VERSION_MINOR ||
        gameData->header.version.maint != GAME_VERSION_MAINT )
   {
      Platform_FatalError( "game data file has an incompatible version." );
      return False;
   }
   else if ( gameData->header.fileOffsets.activeSpriteTextureSet >= file->size )
   {
      Platform_FatalError( "game data file has an invalid active sprite texture set offset." );
      return False;
   }
   else if ( gameData->header.fileOffsets.tileTextureSet >= file->size )
   {
      Platform_FatalError( "game data file has an invalid tile texture set offset." );
      return False;
   }
   else if ( gameData->header.fileOffsets.tileMaps >= file->size )
   {
      Platform_FatalError( "game data file has an invalid tile maps offset." );
      return False;
   }

   return True;
}

internal b32 GameData_LoadTileMapOffsets( GameData_t* gameData, MemArena_t* memArena )
{
   u32 tileMapOffsetsOffset, i;
   GameDataTileMapHeaderSet_t tileMapHeaderSet;

   if ( gameData->header.fileOffsets.tileMaps + (i32)sizeof( GameDataTileMapHeaderSet_t ) > gameData->file->size )
   {
      Platform_FatalError( "game data file is too small to contain tile map metadata." );
      return False;
   }

   // first 4 bytes are the number of tile maps
   Platform_FileSeek( gameData->file, gameData->header.fileOffsets.tileMaps, 0 );
   Platform_ReadFileBytes( gameData->file, (u8*)&( tileMapHeaderSet.tileMapCount ), sizeof( u32 ) );

   // next series of bytes are a mapping of tile map IDs to chunk offsets
   tileMapOffsetsOffset = gameData->header.fileOffsets.tileMaps + sizeof( u32 );
   if ( (i32)( tileMapOffsetsOffset + ( tileMapHeaderSet.tileMapCount * sizeof( GameDataTileMapHeader_t ) ) ) > gameData->file->size )
   {
      Platform_FatalError( "game data file is too small to contain tile map chunk offsets." );
      return False;
   }

   tileMapHeaderSet.tileMapHeaders = (GameDataTileMapHeader_t*)MemArena_AllocMem( memArena, tileMapHeaderSet.tileMapCount * sizeof( GameDataTileMapHeader_t ) );

   for ( i = 0; i < tileMapHeaderSet.tileMapCount; i++ )
   {
      Platform_ReadFileBytes( gameData->file, (u8*)&( tileMapHeaderSet.tileMapHeaders[i] ), sizeof( GameDataTileMapHeader_t ) );
   }

   gameData->tileMapHeaders = tileMapHeaderSet;
   return True;
}

internal b32 GameData_IsValid( GameData_t* gameData, MemArena_t* memArena )
{
   // MUFFINS:
   //
   // 1 - make sure the file offsets are valid
   // 2 - tile texture set
   //      - TODO
   // 3 - active sprite texture set
   //      - TODO
   // 4 - tile maps
   //      - TODO

   if ( !GameData_CheckValidFileOffsets( gameData, memArena ) )
   {
      return False;
   }

   return True;
}

internal b32 GameData_CheckValidFileOffsets( GameData_t* gameData, MemArena_t* memArena )
{
   u32 i;

   // tile texture set
   if ( gameData->header.fileOffsets.tileTextureSet > gameData->file->size )
   {
      Platform_FatalError( "game data file has an invalid tile texture set offset." );
      return False;
   }

   // active sprite texture set
   if ( gameData->header.fileOffsets.activeSpriteTextureSet > gameData->file->size )
   {
      Platform_FatalError( "game data file has an invalid active sprite texture set offset." );
      return False;
   }

   // tile maps
   for ( i = 0; i < gameData->tileMapHeaders.tileMapCount; i++ )
   {
      if ( gameData->header.fileOffsets.tileMaps + gameData->tileMapHeaders.tileMapHeaders[i].offset >= gameData->file->size )
      {
         Platform_FatalError( "game data file has an invalid tile map offset." );
         MemArena_FreeMem( memArena, gameData->tileMapHeaders.tileMapHeaders );
         return False;
      }
   }

   return True;
}
