#if !defined( MOCK_TILE_MAP_H )
#define MOCK_TILE_MAP_H

#include "../../include/game_data.h"
#include "../../include/tile_map.h"

typedef struct Tile_t
{
   u32 textureIndex;
   b32 isPassable;
   TileSpeed_t speed;
}
Tile_t;

typedef struct TileMapPortal_t
{
   u32 sourceTileIndex;
   u32 destinationTileMapId;
   u32 destinationTileIndex;
   Direction_t destinationDir;
}
TileMapPortal_t;

typedef struct MockTileMapInfo_t
{
   u32 id;
   u32 tilesX;
   u32 tilesY;
   u32 portalCount;
   u32 npcCount;
   u32 flags;
}
MockTileMapInfo_t;

typedef struct TileMap_t
{
   MockTileMapInfo_t info;
   Tile_t* tiles;
}
TileMap_t;

#endif // MOCK_TILE_MAP_H
