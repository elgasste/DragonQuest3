using DragonQuest3Editor.Enums;
using DragonQuest3Editor.GameDataFileOps;
using System.Windows;

namespace DragonQuest3Editor.Graphics
{
   public class ActiveSpriteTextureSet
   {
      private readonly List<ActiveSpriteTexture> _spriteTextures;

      public IReadOnlyList<ActiveSpriteTexture> SpriteTextures => _spriteTextures;

      public ActiveSpriteTextureSet( GameDataActiveSpriteTextureSet gameDataActiveSpriteTextureSet )
      {
         _spriteTextures = [];
         var frameCount = gameDataActiveSpriteTextureSet.Header.FrameCount;
         var frameSize = gameDataActiveSpriteTextureSet.Header.FrameSize;
         var spriteCount = gameDataActiveSpriteTextureSet.Header.TextureCount;

         for ( uint i = 0; i < spriteCount; i++ )
         {
            _spriteTextures.Add( new ActiveSpriteTexture( frameCount, frameSize, gameDataActiveSpriteTextureSet.Pixels, i ) );
         }
      }

      public GameDataActiveSpriteTextureSet GetGameDataActiveSpriteTextureSet()
      {
         if ( _spriteTextures.Count == 0 )
         {
            throw new InvalidOperationException( "No active sprite textures to convert." );
         }

         var frameCount = (uint)_spriteTextures[0].FrameBitmaps.Count / (uint)Direction.Count;
         var frameSize = (uint)_spriteTextures[0].FrameBitmaps[0].PixelWidth;
         var framesPerSprite = frameCount * (uint)Direction.Count;
         var spriteCount = (uint)_spriteTextures.Count;
         var totalPixels = spriteCount * framesPerSprite * frameSize * frameSize;
         var pixels = new uint[totalPixels];

         for ( uint i = 0; i < spriteCount; i++ )
         {
            var spriteTexture = _spriteTextures[(int)i];
            for ( uint j = 0; j < framesPerSprite; j++ )
            {
               var bitmap = spriteTexture.FrameBitmaps[(int)j];
               var pixelOffset = i * framesPerSprite * frameSize * frameSize + j * frameSize * frameSize;
               bitmap.CopyPixels( new Int32Rect( 0, 0, (int)frameSize, (int)frameSize ), pixels, (int)( frameSize * 4 ), (int)pixelOffset );
            }
         }

         return new GameDataActiveSpriteTextureSet
         {
            Header = new GameDataActiveSpriteTextureSetHeader
            {
               TextureCount = spriteCount,
               FrameCount = frameCount,
               FrameSize = frameSize
            },
            Pixels = pixels
         };
      }
   }
}
