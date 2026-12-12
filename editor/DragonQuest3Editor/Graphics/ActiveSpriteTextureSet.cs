using DragonQuest3Editor.Enums;
using DragonQuest3Editor.GameDataFileOps;
using System.Windows;

namespace DragonQuest3Editor.Graphics
{
   public class ActiveSpriteTextureSet
   {
      private readonly uint _frameCount;
      private readonly uint _frameSize;
      private readonly List<ActiveSpriteTexture> _spriteTextures;

      public IReadOnlyList<ActiveSpriteTexture> SpriteTextures => _spriteTextures;

      public ActiveSpriteTextureSet( GameDataActiveSpriteTextureSet gameDataActiveSpriteTextureSet )
      {
         _spriteTextures = new List<ActiveSpriteTexture>();
         _frameCount = gameDataActiveSpriteTextureSet.Header.FrameCount;
         _frameSize = gameDataActiveSpriteTextureSet.Header.FrameSize;
         var spriteCount = gameDataActiveSpriteTextureSet.Header.TextureCount;

         for ( uint i = 0; i < spriteCount; i++ )
         {
            _spriteTextures.Add( new ActiveSpriteTexture( gameDataActiveSpriteTextureSet.Textures[i].Name, _frameCount, _frameSize, gameDataActiveSpriteTextureSet.Textures[i].Pixels ) );
         }
      }

      public GameDataActiveSpriteTextureSet GetGameDataActiveSpriteTextureSet()
      {
         if ( _spriteTextures.Count == 0 )
         {
            throw new InvalidOperationException( "No active sprite textures to convert." );
         }

         var gameDataTextureSet = new GameDataActiveSpriteTextureSet
         {
            Header = new GameDataActiveSpriteTextureSetHeader
            {
               TextureCount = (uint)_spriteTextures.Count,
               FrameCount = _frameCount,
               FrameSize = _frameSize
            },
            Textures = new GameDataActiveSpriteTexture[_spriteTextures.Count]
         };

         for ( uint i = 0; i < _spriteTextures.Count; i++ )
         {
            var spriteTexture = _spriteTextures[(int)i];
            gameDataTextureSet.Textures[i].Name = spriteTexture.Name;
            gameDataTextureSet.Textures[i].Pixels = new uint[_frameCount * (uint)Direction.Count * _frameSize * _frameSize];

            for ( uint j = 0; j < _frameCount * (uint)Direction.Count; j++ )
            {
               var bitmap = spriteTexture.FrameBitmaps[(int)j];
               var pixelOffset = j * _frameSize * _frameSize;
               bitmap.CopyPixels( new Int32Rect( 0, 0, (int)_frameSize, (int)_frameSize ), gameDataTextureSet.Textures[i].Pixels, (int)( _frameSize * 4 ), (int)pixelOffset );
            }
         }

         return gameDataTextureSet;
      }
   }
}
