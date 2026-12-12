using DragonQuest3Editor.Enums;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor.Graphics
{
   public class ActiveSpriteTexture
   {
      private readonly List<WriteableBitmap> _frameBitmaps;

      public string Name { get; set; } = string.Empty;

      public IReadOnlyList<WriteableBitmap> FrameBitmaps => _frameBitmaps;

      public ActiveSpriteTexture( string name, uint frameCount, uint frameSize, uint[] pixels )
      {
         Name = name;
         _frameBitmaps = [];

         var textureCount = frameCount * (uint)Direction.Count;
         var stride = (int)( frameSize * 4 );

         for ( uint i = 0; i < textureCount; i++ )
         {
            var bitmap = new WriteableBitmap( (int)frameSize, (int)frameSize, 96, 96, PixelFormats.Bgra32, null );
            var framePixels = pixels.AsSpan( (int)( i * frameSize * frameSize ), (int)( frameSize * frameSize ) ).ToArray();
            bitmap.WritePixels( new Int32Rect( 0, 0, (int)frameSize, (int)frameSize ), framePixels, stride, 0 );
            _frameBitmaps.Add( bitmap );
         }
      }
   }
}
