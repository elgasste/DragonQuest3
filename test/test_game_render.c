#include <string.h>

#include "display.h"
#include "game.h"
#include "game_data.h"
#include "mocks/mock_animation.h"
#include "mocks/mock_entity.h"
#include "mocks/mock_npc.h"
#include "mocks/mock_player.h"
#include "sprite.h"
#include "sprite_texture_set.h"
#include "tile_map.h"
#include "unity.h"

struct ActiveSprite_t
{
   ActiveSpriteTextureSet_t* textureSet;
   Direction_t dir;
   u32 frameIndex;
   u32 textureIndex;
};

typedef struct DisplayFillCall_t
{
   Display_t* display;
   u32 color;
   int callCount;
}
DisplayFillCall_t;

typedef struct DisplayDrawTileMapViewportCall_t
{
   Display_t* display;
   TileMap_t* tileMap;
   TileTextureSet_t* tileTextureSet;
   i32 displayX;
   i32 displayY;
   int callCount;
}
DisplayDrawTileMapViewportCall_t;

typedef struct DisplayDrawRectCall_t
{
   Display_t* display;
   i32 x;
   i32 y;
   i32 w;
   i32 h;
   u32 color;
   int callCount;
}
DisplayDrawRectCall_t;

typedef struct DisplayDrawBufferCall_t
{
   Display_t* display;
   u32* buffer;
   u32 bufferW;
   u32 bufferH;
   i32 displayX;
   i32 displayY;
   int callCount;
}
DisplayDrawBufferCall_t;

typedef struct PlatformRenderDisplayBufferCall_t
{
   Display_t* display;
   int callCount;
}
PlatformRenderDisplayBufferCall_t;

typedef struct DisplayApplyFadeCall_t
{
   Display_t* display;
   r32 alpha;
   int callCount;
}
DisplayApplyFadeCall_t;

static Display_t* g_display;
#if defined( _WIN32 )
WinDebugFlags_t g_winDebugFlags;
#endif
static TileMap_t* g_tileMap;
static TileTextureSet_t* g_tileTextureSet;
static ActiveSpriteTextureSet_t* g_activeSpriteTextureSet;
static Entity_t g_playerEntity;
static Player_t g_player;
static Player_t g_players[3];
static Entity_t g_additionalPlayerEntities[3];
static ActiveSprite_t g_playerSprite;
static Entity_t g_npcEntity;
static ActiveSprite_t g_npcSprite;
static Npc_t g_npc;
static AnimationChain_t g_animationChain;
static Animation_t g_animation;
static u32 g_playerTexture[1];
static u32 g_npcTexture[1];
static DisplayDrawBufferCall_t g_displayDrawBufferCalls[8];
static u32 g_playerCount;
static Vector4i32_t g_viewportInPixels;
static Vector4i32_t g_playerRect;
static DisplayFillCall_t g_displayFillCall;
static DisplayDrawTileMapViewportCall_t g_displayDrawTileMapViewportCall;
static DisplayDrawRectCall_t g_displayDrawRectCall;
static DisplayDrawBufferCall_t g_displayDrawBufferCall;
static PlatformRenderDisplayBufferCall_t g_platformRenderDisplayBufferCall;
static DisplayApplyFadeCall_t g_displayApplyFadeCall;
static u32 g_playerOrder[GAME_DATA_MAX_PLAYERS];

void setUp( void )
{
#if defined( _WIN32 )
   g_winDebugFlags.showDiagnostics = False;
   g_winDebugFlags.showHitBoxes = False;
#endif
   g_display = (Display_t*)1;
   g_tileMap = (TileMap_t*)2;
   g_tileTextureSet = (TileTextureSet_t*)3;
   g_activeSpriteTextureSet = (ActiveSpriteTextureSet_t*)5;
   g_animationChain.isRunning = False;
   g_animationChain.curAnimation = 0;
   g_animation.type = AnimationType_Pause;
   g_animation.duration = 1.0f;
   g_animation.elapsed = 0.0f;
   g_playerSprite.textureSet = g_activeSpriteTextureSet;
   g_playerSprite.dir = Direction_Right;
   g_playerSprite.frameIndex = 1;
   g_playerSprite.textureIndex = 1;
   g_playerTexture[0] = 0x12345678;
   g_npcTexture[0] = 0x87654321;
   g_viewportInPixels.x = 10;
   g_viewportInPixels.y = 20;
   g_viewportInPixels.w = 320;
   g_viewportInPixels.h = 240;
   g_playerRect.x = 40 * WORLD_UNITS_PER_PIXEL;
   g_playerRect.y = 60 * WORLD_UNITS_PER_PIXEL;
   g_playerRect.w = 12 * WORLD_UNITS_PER_PIXEL;
   g_playerRect.h = 14 * WORLD_UNITS_PER_PIXEL;
   g_player.entity = &g_playerEntity;
   g_players[0] = g_player;
   g_players[1].entity = &g_additionalPlayerEntities[0];
   g_players[2].entity = &g_additionalPlayerEntities[1];
   g_playerEntity.rect = g_playerRect;
   g_playerEntity.sprite = &g_playerSprite;
   g_playerEntity.spriteOffset.x = -2;
   g_playerEntity.spriteOffset.y = 3;
   memset( g_additionalPlayerEntities, 0, sizeof( g_additionalPlayerEntities ) );
   g_playerCount = 1;
   g_playerOrder[0] = 0;
   g_playerOrder[1] = 1;
   g_playerOrder[2] = 2;
   g_playerOrder[3] = 3;
   g_npcEntity.rect.x = 80 * WORLD_UNITS_PER_PIXEL;
   g_npcEntity.rect.y = 100 * WORLD_UNITS_PER_PIXEL;
   g_npcEntity.rect.w = 16 * WORLD_UNITS_PER_PIXEL;
   g_npcEntity.rect.h = 16 * WORLD_UNITS_PER_PIXEL;
   g_npcEntity.sprite = &g_npcSprite;
   g_npcEntity.spriteOffset.x = 1;
   g_npcEntity.spriteOffset.y = -1;
   g_npcSprite.textureSet = g_activeSpriteTextureSet;
   g_npcSprite.dir = Direction_Down;
   g_npcSprite.frameIndex = 0;
   g_npcSprite.textureIndex = 0;
   g_npc.entity = &g_npcEntity;

   g_displayFillCall.display = 0;
   g_displayFillCall.color = 0;
   g_displayFillCall.callCount = 0;

   g_displayDrawTileMapViewportCall.display = 0;
   g_displayDrawTileMapViewportCall.tileMap = 0;
   g_displayDrawTileMapViewportCall.tileTextureSet = 0;
   g_displayDrawTileMapViewportCall.displayX = 0;
   g_displayDrawTileMapViewportCall.displayY = 0;
   g_displayDrawTileMapViewportCall.callCount = 0;

   g_displayDrawRectCall.display = 0;
   g_displayDrawRectCall.x = 0;
   g_displayDrawRectCall.y = 0;
   g_displayDrawRectCall.w = 0;
   g_displayDrawRectCall.h = 0;
   g_displayDrawRectCall.color = 0;
   g_displayDrawRectCall.callCount = 0;

   g_displayDrawBufferCall.display = 0;
   g_displayDrawBufferCall.buffer = 0;
   g_displayDrawBufferCall.bufferW = 0;
   g_displayDrawBufferCall.bufferH = 0;
   g_displayDrawBufferCall.displayX = 0;
   g_displayDrawBufferCall.displayY = 0;
   g_displayDrawBufferCall.callCount = 0;
   memset( g_displayDrawBufferCalls, 0, sizeof( g_displayDrawBufferCalls ) );

   g_platformRenderDisplayBufferCall.display = 0;
   g_platformRenderDisplayBufferCall.callCount = 0;

   g_displayApplyFadeCall.display = 0;
   g_displayApplyFadeCall.alpha = 0.0f;
   g_displayApplyFadeCall.callCount = 0;
}

void tearDown( void ) {}

Display_t* Display_Create( MemArena_t* memArena, u32 w, u32 h )
{
   UNUSED_PARAM( memArena );
   UNUSED_PARAM( w );
   UNUSED_PARAM( h );
   return (Display_t*)1;
}

void Platform_RenderDisplayBuffer( Display_t* display )
{
   g_platformRenderDisplayBufferCall.display = display;
   g_platformRenderDisplayBufferCall.callCount++;
}

Display_t* Game_GetDisplay( Game_t* game )
{
   UNUSED_PARAM( game );
   return g_display;
}

TileTextureSet_t* Game_GetTileTextureSet( Game_t* game )
{
   UNUSED_PARAM( game );
   return g_tileTextureSet;
}

ActiveSpriteTextureSet_t* Game_GetActiveSpriteTextureSet( Game_t* game )
{
   UNUSED_PARAM( game );
   return g_activeSpriteTextureSet;
}

TileMap_t* Game_GetTileMap( Game_t* game )
{
   UNUSED_PARAM( game );
   return g_tileMap;
}

AnimationChain_t* Game_GetAnimationChain( Game_t* game )
{
   UNUSED_PARAM( game );
   return &g_animationChain;
}

Animation_t* AnimationChain_GetCurAnimation( AnimationChain_t* chain )
{
   UNUSED_PARAM( chain );
   return &g_animation;
}

AnimationType_t AnimationChain_GetCurAnimationType( AnimationChain_t* chain )
{
   UNUSED_PARAM( chain );
   return g_animation.type;
}

r32 Animation_GetDuration( Animation_t* animation )
{
   return animation->duration;
}

r32 Animation_GetElapsed( Animation_t* animation )
{
   return animation->elapsed;
}

r32 AnimationChain_GetIsRunning( AnimationChain_t* chain )
{
   return chain->isRunning;
}

Vector4i32_t TileMap_GetViewportInPixels( TileMap_t* tileMap )
{
   UNUSED_PARAM( tileMap );
   return g_viewportInPixels;
}

u32 Game_GetPlayerCount( Game_t* game )
{
   UNUSED_PARAM( game );
   return g_playerCount;
}

u32* Game_GetPlayerOrder( Game_t* game )
{
   UNUSED_PARAM( game );
   return g_playerOrder;
}

Player_t* Game_GetPlayer( Game_t* game, u32 playerIndex )
{
   UNUSED_PARAM( game );
   return &g_players[playerIndex];
}

Entity_t* Game_GetPlayerEntity( Game_t* game, u32 playerIndex )
{
   UNUSED_PARAM( game );
   return playerIndex == 0 ? &g_playerEntity : &g_additionalPlayerEntities[playerIndex - 1];
}

Entity_t* Player_GetEntity( const Player_t* player )
{
   return player->entity;
}

Vector4i32_t Entity_GetRect( Entity_t* entity )
{
   return entity->rect;
}

u32 TileMap_GetNpcCount( TileMap_t* tileMap )
{
   UNUSED_PARAM( tileMap );
   return 1;
}

Npc_t* TileMap_GetNpc( TileMap_t* tileMap, u32 npcIndex )
{
   UNUSED_PARAM( tileMap );
   UNUSED_PARAM( npcIndex );
   return &g_npc;
}

Entity_t* Npc_GetEntity( Npc_t* npc )
{
   return npc->entity;
}

ActiveSprite_t* Entity_GetSprite( Entity_t* entity )
{
   return entity->sprite;
}

Vector2i32_t Entity_GetSpriteOffset( Entity_t* entity )
{
   return entity->spriteOffset;
}

Direction_t ActiveSprite_GetDirection( ActiveSprite_t* activeSprite )
{
   return activeSprite->dir;
}

u32 ActiveSprite_GetFrameIndex( ActiveSprite_t* activeSprite )
{
   return activeSprite->frameIndex;
}

u32 ActiveSprite_GetTextureIndex( ActiveSprite_t* activeSprite )
{
   return activeSprite->textureIndex;
}

u32 ActiveSpriteTextureSet_GetFrameCount( ActiveSpriteTextureSet_t* textureSet )
{
   UNUSED_PARAM( textureSet );
   return 3;
}

u32 ActiveSpriteTextureSet_GetFrameSize( ActiveSpriteTextureSet_t* textureSet )
{
   UNUSED_PARAM( textureSet );
   return 16;
}

u32* ActiveSpriteTextureSet_GetTexture( ActiveSpriteTextureSet_t* textureSet, u32 index )
{
   UNUSED_PARAM( textureSet );
   return ( index == 9 ) ? g_npcTexture : g_playerTexture;
}

void Display_Fill( Display_t* display, u32 color )
{
   g_displayFillCall.display = display;
   g_displayFillCall.color = color;
   g_displayFillCall.callCount++;
}

void Display_DrawBuffer( Display_t* display, u32* buffer, u32 bufferW, u32 bufferH, i32 displayX, i32 displayY )
{
   g_displayDrawBufferCall.display = display;
   g_displayDrawBufferCall.buffer = buffer;
   g_displayDrawBufferCall.bufferW = bufferW;
   g_displayDrawBufferCall.bufferH = bufferH;
   g_displayDrawBufferCall.displayX = displayX;
   g_displayDrawBufferCall.displayY = displayY;
   g_displayDrawBufferCall.callCount++;
   if ( g_displayDrawBufferCall.callCount <= 8 )
   {
      g_displayDrawBufferCalls[g_displayDrawBufferCall.callCount - 1] = g_displayDrawBufferCall;
   }
}

void Display_DrawTileMapViewport( Display_t* display, TileMap_t* tileMap, TileTextureSet_t* tileTextureSet, i32 displayX, i32 displayY )
{
   g_displayDrawTileMapViewportCall.display = display;
   g_displayDrawTileMapViewportCall.tileMap = tileMap;
   g_displayDrawTileMapViewportCall.tileTextureSet = tileTextureSet;
   g_displayDrawTileMapViewportCall.displayX = displayX;
   g_displayDrawTileMapViewportCall.displayY = displayY;
   g_displayDrawTileMapViewportCall.callCount++;
}

void Display_DrawRect( Display_t* display, i32 x, i32 y, i32 w, i32 h, u32 color )
{
   g_displayDrawRectCall.display = display;
   g_displayDrawRectCall.x = x;
   g_displayDrawRectCall.y = y;
   g_displayDrawRectCall.w = w;
   g_displayDrawRectCall.h = h;
   g_displayDrawRectCall.color = color;
   g_displayDrawRectCall.callCount++;
}

void Display_ApplyFade( Display_t* display, r32 alpha )
{
   g_displayApplyFadeCall.display = display;
   g_displayApplyFadeCall.alpha = alpha;
   g_displayApplyFadeCall.callCount++;
}

void Display_DrawVector4i( Display_t* display, Vector4i32_t rect, u32 color )
{
   UNUSED_PARAM( display );
   UNUSED_PARAM( rect );
   UNUSED_PARAM( color );
}

void test_Game_Render_FillsDisplayWithBlack( void )
{
   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_PTR( g_display, g_displayFillCall.display );
   TEST_ASSERT_EQUAL_HEX32( 0x00000000, g_displayFillCall.color );
   TEST_ASSERT_EQUAL_INT( 1, g_displayFillCall.callCount );
}

void test_Game_Render_RendersTileMapViewport( void )
{
   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_PTR( g_display, g_displayDrawTileMapViewportCall.display );
   TEST_ASSERT_EQUAL_PTR( g_tileMap, g_displayDrawTileMapViewportCall.tileMap );
   TEST_ASSERT_EQUAL_PTR( g_tileTextureSet, g_displayDrawTileMapViewportCall.tileTextureSet );
   TEST_ASSERT_EQUAL_INT( 0, g_displayDrawTileMapViewportCall.displayX );
   TEST_ASSERT_EQUAL_INT( 0, g_displayDrawTileMapViewportCall.displayY );
   TEST_ASSERT_EQUAL_INT( 1, g_displayDrawTileMapViewportCall.callCount );
}

void test_Game_Render_DrawsPlayerRelativeToViewport( void )
{
   g_npcEntity.rect.x = 400 * WORLD_UNITS_PER_PIXEL;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_PTR( g_display, g_displayDrawBufferCall.display );
   TEST_ASSERT_EQUAL_PTR( g_playerTexture, g_displayDrawBufferCall.buffer );
   TEST_ASSERT_EQUAL_UINT( 16, g_displayDrawBufferCall.bufferW );
   TEST_ASSERT_EQUAL_UINT( 16, g_displayDrawBufferCall.bufferH );
   TEST_ASSERT_EQUAL_INT( 28, g_displayDrawBufferCall.displayX );
   TEST_ASSERT_EQUAL_INT( 43, g_displayDrawBufferCall.displayY );
   TEST_ASSERT_EQUAL_INT( 1, g_displayDrawBufferCall.callCount );
}

void test_Game_Render_DrawsVisibleNpcRelativeToViewport( void )
{
   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 2, g_displayDrawBufferCall.callCount );
   TEST_ASSERT_EQUAL_INT( 71, g_displayDrawBufferCall.displayX );
   TEST_ASSERT_EQUAL_INT( 79, g_displayDrawBufferCall.displayY );
}

void test_Game_Render_DrawsEntitiesInVerticalOrder( void )
{
   g_npcEntity.rect.y = 40 * WORLD_UNITS_PER_PIXEL;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 2, g_displayDrawBufferCall.callCount );
   TEST_ASSERT_EQUAL_PTR( g_npcTexture, g_displayDrawBufferCalls[0].buffer );
   TEST_ASSERT_EQUAL_INT( 71, g_displayDrawBufferCalls[0].displayX );
   TEST_ASSERT_EQUAL_INT( 19, g_displayDrawBufferCalls[0].displayY );
   TEST_ASSERT_EQUAL_PTR( g_playerTexture, g_displayDrawBufferCalls[1].buffer );
   TEST_ASSERT_EQUAL_INT( 28, g_displayDrawBufferCalls[1].displayX );
   TEST_ASSERT_EQUAL_INT( 43, g_displayDrawBufferCalls[1].displayY );
}

void test_Game_Render_DrawsNpcWhenSameYAsFrontPlayer( void )
{
   g_npcEntity.rect.y = g_playerEntity.rect.y;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 2, g_displayDrawBufferCall.callCount );
}

void test_Game_Render_DrawsAllPlayersInVerticalOrder( void )
{
   g_playerCount = 3;
   g_additionalPlayerEntities[0] = g_playerEntity;
   g_additionalPlayerEntities[1] = g_playerEntity;
   g_additionalPlayerEntities[0].rect.y = 40 * WORLD_UNITS_PER_PIXEL;
   g_additionalPlayerEntities[1].rect.y = 80 * WORLD_UNITS_PER_PIXEL;
   g_npcEntity.rect.y = 120 * WORLD_UNITS_PER_PIXEL;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 4, g_displayDrawBufferCall.callCount );
   TEST_ASSERT_EQUAL_INT( 23, g_displayDrawBufferCalls[0].displayY );
   TEST_ASSERT_EQUAL_INT( 43, g_displayDrawBufferCalls[1].displayY );
   TEST_ASSERT_EQUAL_INT( 63, g_displayDrawBufferCalls[2].displayY );
   TEST_ASSERT_EQUAL_INT( 99, g_displayDrawBufferCalls[3].displayY );
}

void test_Game_Render_DrawsOverlappingPlayersFromBackToFront( void )
{
   g_playerCount = 3;
   g_playerOrder[0] = 2;
   g_playerOrder[1] = 0;
   g_playerOrder[2] = 1;
   g_additionalPlayerEntities[0] = g_playerEntity;
   g_additionalPlayerEntities[1] = g_playerEntity;
   g_playerEntity.rect.x = 10 * WORLD_UNITS_PER_PIXEL;
   g_additionalPlayerEntities[0].rect.x = 20 * WORLD_UNITS_PER_PIXEL;
   g_additionalPlayerEntities[1].rect.x = 30 * WORLD_UNITS_PER_PIXEL;
   g_playerEntity.rect.y = 60 * WORLD_UNITS_PER_PIXEL;
   g_additionalPlayerEntities[0].rect.y = 60 * WORLD_UNITS_PER_PIXEL;
   g_additionalPlayerEntities[1].rect.y = 60 * WORLD_UNITS_PER_PIXEL;
   g_npcEntity.rect.x = 400 * WORLD_UNITS_PER_PIXEL;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 3, g_displayDrawBufferCall.callCount );
   TEST_ASSERT_EQUAL_INT( 8, g_displayDrawBufferCalls[0].displayX );
   TEST_ASSERT_EQUAL_INT( -2, g_displayDrawBufferCalls[1].displayX );
   TEST_ASSERT_EQUAL_INT( 18, g_displayDrawBufferCalls[2].displayX );
}

void test_Game_Render_DoesNotDrawNpcOutsideViewport( void )
{
   g_npcEntity.rect.x = 400 * WORLD_UNITS_PER_PIXEL;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 1, g_displayDrawBufferCall.callCount );
}

void test_Game_Render_AccountsForSpriteOffsetWhenDeterminingVisibility( void )
{
   // Viewport: x: 10, w: 320 -> viewport right is 330.
   // With spriteOffset.x = 0 and rect.x = 330:
   //   rect.x + rect.w = 346 > 330, but rect.x is not < 330 (330 < 330 is False).
   // With spriteOffset.x = -5, shifted visual rect.x is 325 < 330, so sprite is partly visible in viewport.
   g_npcEntity.rect.x = 330 * WORLD_UNITS_PER_PIXEL;
   g_npcEntity.spriteOffset.x = -5;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 2, g_displayDrawBufferCall.callCount );
}

void test_Game_Render_PresentsDisplayBuffer( void )
{
   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_PTR( g_display, g_platformRenderDisplayBufferCall.display );
   TEST_ASSERT_EQUAL_INT( 1, g_platformRenderDisplayBufferCall.callCount );
}

void test_Game_Render_AppliesFadeOut( void )
{
   g_animationChain.isRunning = True;
   g_animation.type = AnimationType_FadeOut;
   g_animation.duration = 2.0f;
   g_animation.elapsed = 0.5f;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_PTR( g_display, g_displayApplyFadeCall.display );
   TEST_ASSERT_EQUAL_FLOAT( 0.25f, g_displayApplyFadeCall.alpha );
   TEST_ASSERT_EQUAL_INT( 1, g_displayApplyFadeCall.callCount );
}

void test_Game_Render_AppliesFadeIn( void )
{
   g_animationChain.isRunning = True;
   g_animation.type = AnimationType_FadeIn;
   g_animation.duration = 2.0f;
   g_animation.elapsed = 0.5f;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_FLOAT( 0.75f, g_displayApplyFadeCall.alpha );
   TEST_ASSERT_EQUAL_INT( 1, g_displayApplyFadeCall.callCount );
}

void test_Game_Render_DrawsBlackout( void )
{
   g_animationChain.isRunning = True;
   g_animation.type = AnimationType_Blackout;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 0, g_displayDrawRectCall.x );
   TEST_ASSERT_EQUAL_INT( 0, g_displayDrawRectCall.y );
   TEST_ASSERT_EQUAL_INT( DISPLAY_WIDTH, g_displayDrawRectCall.w );
   TEST_ASSERT_EQUAL_INT( DISPLAY_HEIGHT, g_displayDrawRectCall.h );
   TEST_ASSERT_EQUAL_HEX32( 0xFF000000, g_displayDrawRectCall.color );
   TEST_ASSERT_EQUAL_INT( 1, g_displayDrawRectCall.callCount );
}

void test_Game_Render_DoesNotApplyOverlayWhenAnimationStopped( void )
{
   g_animationChain.isRunning = False;

   Game_Render( (Game_t*)4 );

   TEST_ASSERT_EQUAL_INT( 0, g_displayApplyFadeCall.callCount );
   TEST_ASSERT_EQUAL_INT( 0, g_displayDrawRectCall.callCount );
}

int main( void )
{
   UNITY_BEGIN();

   RUN_TEST( test_Game_Render_FillsDisplayWithBlack );
   RUN_TEST( test_Game_Render_RendersTileMapViewport );
   RUN_TEST( test_Game_Render_DrawsPlayerRelativeToViewport );
   RUN_TEST( test_Game_Render_DrawsVisibleNpcRelativeToViewport );
   RUN_TEST( test_Game_Render_DrawsEntitiesInVerticalOrder );
   RUN_TEST( test_Game_Render_DrawsNpcWhenSameYAsFrontPlayer );
   RUN_TEST( test_Game_Render_DrawsAllPlayersInVerticalOrder );
   RUN_TEST( test_Game_Render_DrawsOverlappingPlayersFromBackToFront );
   RUN_TEST( test_Game_Render_DoesNotDrawNpcOutsideViewport );
   RUN_TEST( test_Game_Render_AccountsForSpriteOffsetWhenDeterminingVisibility );
   RUN_TEST( test_Game_Render_PresentsDisplayBuffer );
   RUN_TEST( test_Game_Render_AppliesFadeOut );
   RUN_TEST( test_Game_Render_AppliesFadeIn );
   RUN_TEST( test_Game_Render_DrawsBlackout );
   RUN_TEST( test_Game_Render_DoesNotApplyOverlayWhenAnimationStopped );

   return UNITY_END();
}