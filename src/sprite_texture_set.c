#include "direction.h"
#include "file.h"
#include "game_data.h"
#include "mem_arena.h"
#include "sprite_texture_set.h"

struct ActiveSpriteTextureSet_t
{
   u32 textureCount;
   u32 frameSize;
   u32 frameCount;
   u32* textures;
};

size_t ActiveSpriteTextureSet_GetStructSize( void )
{
   return sizeof( ActiveSpriteTextureSet_t );
}

ActiveSpriteTextureSet_t* ActiveSpriteTextureSet_CreateFromGameData( MemArena_t* memArena, GameData_t* gameData )
{
   i32 fileOffset, textureDataOffset, textureDataSize;
   GameDataFileOffsets_t fileOffsets;
   ActiveSpriteTextureSet_t* textureSet;
   File_t* file;

   file = GameData_GetFile( gameData );
   fileOffsets = GameData_GetFileOffsets( gameData );
   fileOffset = fileOffsets.activeSpriteTextureSet;
   if ( (i32)( fileOffset + sizeof( GameDataActiveSpriteTextureSetHeader_t ) ) > file->size )
   {
      Platform_FatalError( "game data file is too small to contain sprite texture set info." );
      return 0;
   }

   textureSet = (ActiveSpriteTextureSet_t*)MemArena_AllocMem( memArena, sizeof( ActiveSpriteTextureSet_t ) );
   Platform_FileSeek( file, fileOffset, 0 );
   GameDataActiveSpriteTextureSetHeader_t info;
   Platform_ReadFileBytes( file, (u8*)&info, sizeof( GameDataActiveSpriteTextureSetHeader_t ) );
   textureSet->textureCount = info.textureCount;
   textureSet->frameSize = info.frameSize;
   textureSet->frameCount = info.frameCount;
   textureSet->textures = 0;
   textureDataOffset = fileOffset + sizeof( GameDataActiveSpriteTextureSetHeader_t );

   if ( textureSet->textureCount > 0 )
   {
      textureDataSize = textureSet->textureCount * textureSet->frameSize * textureSet->frameSize * textureSet->frameCount * Direction_Count * sizeof( u32 );
      if ( ( textureDataOffset + textureDataSize ) > file->size )
      {
         Platform_FatalError( "game data file is too small to contain all active sprite textures." );
         MemArena_FreeMem( memArena, textureSet );
         return 0;
      }

      textureSet->textures = (u32*)MemArena_AllocMem( memArena, textureDataSize );
      Platform_FileSeek( file, textureDataOffset, 0 );
      Platform_ReadFileBytes( file, (u8*)( textureSet->textures ), textureDataSize );
   }

   return textureSet;
}

void ActiveSpriteTextureSet_Free( ActiveSpriteTextureSet_t* textureSet, MemArena_t* memArena )
{
   MemArena_FreeMem( memArena, textureSet->textures );
   MemArena_FreeMem( memArena, textureSet );
}

u32 ActiveSpriteTextureSet_GetCount( ActiveSpriteTextureSet_t* textureSet )
{
   return textureSet->textureCount;
}

u32 ActiveSpriteTextureSet_GetFrameSize( ActiveSpriteTextureSet_t* textureSet )
{
   return textureSet->frameSize;
}

u32 ActiveSpriteTextureSet_GetFrameCount( ActiveSpriteTextureSet_t* textureSet )
{
   return textureSet->frameCount;
}

u32* ActiveSpriteTextureSet_GetTexture( ActiveSpriteTextureSet_t* textureSet, u32 index )
{
   return textureSet->textures + ( index * textureSet->frameSize * textureSet->frameSize );
}
