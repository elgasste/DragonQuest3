#if !defined( DQ_GAME_H )
#define DQ_GAME_H

#include "common.h"
#include "vector.h"

// 4 MB
#define GAME_MEMORY_SIZE   ( 1024 * 1024 * 4 )

#define GAME_MAX_PLAYERS   4

#define DAY_FACTOR_TOTAL_SECONDS                29.00f
#define DAY_FACTOR_LOW_CUTOFF                   0.15f
#define DAY_FACTOR_HIGH_CUTOFF                  0.85f
#define DAY_FACTOR_UNDERGROUND_THRESHOLD        0.40f

typedef struct ActiveSpriteTextureSet_t ActiveSpriteTextureSet_t;
typedef struct AnimationChain_t AnimationChain_t;
typedef struct Clock_t Clock_t;
typedef struct Display_t Display_t;
typedef struct Entity_t Entity_t;
typedef struct GameData_t GameData_t;
typedef struct Input_t Input_t;
typedef struct MemArena_t MemArena_t;
typedef struct Player_t Player_t;
typedef struct TileMap_t TileMap_t;
typedef struct TileTextureSet_t TileTextureSet_t;

// game.c
typedef struct Game_t Game_t;
size_t Game_GetStructSize( void );
Game_t* Game_Create( MemArena_t* memArena, const char* gameDataFilePath );
void Game_Free( Game_t* game, MemArena_t* memArena );

Clock_t* Game_GetClock( Game_t* game );
Input_t* Game_GetInput( Game_t* game );
Display_t* Game_GetDisplay( Game_t* game );
GameData_t* Game_GetGameData( Game_t* game );
TileTextureSet_t* Game_GetTileTextureSet( Game_t* game );
ActiveSpriteTextureSet_t* Game_GetActiveSpriteTextureSet( Game_t* game );
TileMap_t* Game_GetTileMap( Game_t* game );
AnimationChain_t* Game_GetAnimationChain( Game_t* game );
r32 Game_GetDaylightFactor( Game_t* game );
b32 Game_GetIsAM( Game_t* game );
u32 Game_GetPlayerCount( Game_t* game );
Entity_t* Game_GetPlayerEntity( Game_t* game, u32 playerIndex );
Entity_t* Game_GetActivePlayerEntity( Game_t* game );
Player_t* Game_GetPlayer( Game_t* game, u32 playerIndex );
Player_t* Game_GetActivePlayer( Game_t* game );
u32* Game_GetPlayerOrder( Game_t* game );

void Game_Run( Game_t* game );
void Game_Stop( Game_t* game );
void Game_SetPlayerRect( Game_t* game, u32 playerIndex, Vector4i32_t playerRect );
void Game_OnPlayerTileIndexChanged( Game_t* game, u32 newTileIndex );
void Game_IncrementDaylightFactor( Game_t* game );

// game_input.c
void Game_HandleInput( Game_t* game );

// game_physics.c
void Game_TicPhysics( Game_t* game );

// game_render.c
void Game_Render( Game_t* game );

#endif // DQ_GAME_H
