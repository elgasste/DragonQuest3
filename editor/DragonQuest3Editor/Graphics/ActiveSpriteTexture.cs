using DragonQuest3Editor.Enums;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor.Graphics
{
   public class ActiveSpriteTexture
   {
      private readonly List<WriteableBitmap> _frameBitmaps;

      public IReadOnlyList<WriteableBitmap> FrameBitmaps => _frameBitmaps;

      public ActiveSpriteTexture( uint frameCount, uint frameSize, uint[] pixels, uint spriteIndex )
      {
         _frameBitmaps = [];

         var textureCount = frameCount * (uint)Direction.Count;
         var pixelsPerFrame = frameSize * frameSize;
         var stride = (int)( frameSize * 4 );
         var spriteOffset = spriteIndex * textureCount * pixelsPerFrame;

         for ( uint i = 0; i < textureCount; i++ )
         {
            var bitmap = new WriteableBitmap( (int)frameSize, (int)frameSize, 96, 96, PixelFormats.Bgra32, null );
            var pixelOffset = spriteOffset + ( i * pixelsPerFrame );
            var framePixels = pixels.AsSpan( (int)pixelOffset, (int)pixelsPerFrame ).ToArray();
            bitmap.WritePixels( new Int32Rect( 0, 0, (int)frameSize, (int)frameSize ), framePixels, stride, 0 );
            _frameBitmaps.Add( bitmap );
         }
      }
   }
}
