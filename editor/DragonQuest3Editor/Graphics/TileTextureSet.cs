using DragonQuest3Editor.GameDataFileOps;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor.Graphics
{
   public class TileTextureSet
   {
      private readonly List<WriteableBitmap> _tileBitmaps;

      public IReadOnlyList<WriteableBitmap> TileBitmaps => _tileBitmaps;

      public TileTextureSet( GameDataTileTextureSet gameDataTileTextureSet )
      {
         _tileBitmaps = [];

         var textureCount = gameDataTileTextureSet.Header.TextureCount;
         var tileSize = gameDataTileTextureSet.Header.TileSize;
         var pixelsPerTile = tileSize * tileSize;
         var stride = (int)( tileSize * 4 );

         for ( uint i = 0; i < textureCount; i++ )
         {
            var bitmap = new WriteableBitmap( (int)tileSize, (int)tileSize, 96, 96, PixelFormats.Bgra32, null );
            var pixelOffset = i * pixelsPerTile;
            var tilePixels = gameDataTileTextureSet.Pixels.AsSpan( (int)pixelOffset, (int)pixelsPerTile ).ToArray();
            bitmap.WritePixels( new Int32Rect( 0, 0, (int)tileSize, (int)tileSize ), tilePixels, stride, 0 );
            _tileBitmaps.Add( bitmap );
         }
      }
   }
}
