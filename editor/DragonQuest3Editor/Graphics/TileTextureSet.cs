using DragonQuest3Editor.GameDataFileOps;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor.Graphics
{
   public class TileTextureSet : ITileTextureProvider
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

      public GameDataTileTextureSet GetGameDataTileTextureSet()
      {
         if ( _tileBitmaps.Count == 0 )
         {
            throw new InvalidOperationException( "No tile bitmaps to convert." );
         }

         var tileSize = (uint)_tileBitmaps[0].PixelWidth;
         var textureCount = (uint)_tileBitmaps.Count;
         var pixelsPerTile = tileSize * tileSize;
         var totalPixels = textureCount * pixelsPerTile;
         var pixels = new uint[totalPixels];

         for ( uint i = 0; i < textureCount; i++ )
         {
            var bitmap = _tileBitmaps[(int)i];
            var pixelOffset = i * pixelsPerTile;
            bitmap.CopyPixels( new Int32Rect( 0, 0, (int)tileSize, (int)tileSize ), pixels, (int)( tileSize * 4 ), (int)pixelOffset );
         }

         return new GameDataTileTextureSet
         {
            Header = new GameDataTileTextureSetHeader
            {
               TextureCount = textureCount,
               TileSize = tileSize
            },
            Pixels = pixels
         };
      }

      // ITileTextureProvider
      public BitmapSource GetTileBitmapAtIndex( int index )
      {
         if ( index < 0 || index >= _tileBitmaps.Count )
         {
            throw new ArgumentOutOfRangeException( nameof( index ), "Tile index is out of range." );
         }

         return _tileBitmaps[index];
      }
   }
}
