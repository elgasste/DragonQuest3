#if !defined( DQ_GAME_DATA_H )
#define DQ_GAME_DATA_H

#include "common.h"
#include "direction.h"
#include "platform.h"

#define GAME_DATA_MAGIC         "DW3D"
#define GAME_DATA_MAX_PLAYERS   4

typedef struct File_t File_t;
typedef struct MemArena_t MemArena_t;

PACKED_STRUCT
typedef struct GameDataVersion_t
{
   u8 major;
   u8 minor;
   u8 maint;
}
GameDataVersion_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataFileOffsets_t
{
   i32 tileTextureSet;
   i32 activeSpriteTextureSet;
   i32 startupInfo;
   i32 tileMaps;
}
GameDataFileOffsets_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataHeader_t
{
   char magic[4];
   GameDataVersion_t version;
   GameDataFileOffsets_t fileOffsets;
}
GameDataHeader_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataTileTextureSetHeader_t
{
   u32 textureCount;
   u32 tileSize;
}
GameDataTileTextureSetHeader_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataActiveSpriteTextureSetHeader_t
{
   u32 textureCount;
   u32 frameSize;
   u32 frameCount;
}
GameDataActiveSpriteTextureSetHeader_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataTile_t
{
   u32 textureIndex;
   b32 isPassable;
   u32 speed;
}
GameDataTile_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataTileMapHeader_t
{
   u32 id;
   i32 offset;
}
GameDataTileMapHeader_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataTileMapHeaderSet_t
{
   u32 tileMapCount;
   GameDataTileMapHeader_t* tileMapHeaders;
}
GameDataTileMapHeaderSet_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataStartupInfo_t
{
   u32 playerCount;
   i32 playerSpriteSizeX;
   i32 playerSpriteSizeY;
   i32 playerSpriteOffsetX;
   i32 playerSpriteOffsetY;

   u32 startTileMapId;
   u32 startTileMapTileIndex;
   Direction_t startPlayerDirection;
   b32 isAM;
   r32 daylightFactor;
}
GameDataStartupInfo_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataTileMapInfo_t
{
   u32 id;
   char name[16];
   u32 tilesX;
   u32 tilesY;
   u32 portalCount;
   u32 npcCount;
   u32 flags;
}
GameDataTileMapInfo_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataTileMapPortalInfo_t
{
   u32 sourceTileIndex;
   u32 destinationTileMapId;
   u32 destinationTileIndex;
   Direction_t destinationDir;
}
GameDataTileMapPortalInfo_t;
END_PACKED_STRUCT

PACKED_STRUCT
typedef struct GameDataNpcInfo_t
{
   u32 tileIndex;
   i32 w;
   i32 h;
   i32 spriteOffsetX;
   i32 spriteOffsetY;
   Direction_t direction;
   u32 spriteTextureIndex;
   b32 wanders;
}
GameDataNpcInfo_t;
END_PACKED_STRUCT

typedef struct GameData_t GameData_t;
size_t GameData_GetStructSize( void );
GameData_t* GameData_Create( MemArena_t* memArena, const char* filePath );
void GameData_Free( GameData_t* gameData, MemArena_t* memArena );

File_t* GameData_GetFile( GameData_t* gameData );
GameDataVersion_t GameData_GetVersion( GameData_t* gameData );
GameDataFileOffsets_t GameData_GetFileOffsets( GameData_t* gameData );
GameDataTileMapHeader_t GameData_GetTileMapOffset( GameData_t* gameData, u32 tileMapId );
GameDataStartupInfo_t GameData_GetStartupInfo( GameData_t* gameData );
u32 GameData_GetTileMapCount( GameData_t* gameData );
b32 GameData_HasTileMap( GameData_t* gameData, u32 tileMapId );

void GameData_SetTileMapOffsets( GameData_t* gameData, GameDataTileMapHeader_t* headers, u32 count );

#endif // DQ_GAME_DATA_H
