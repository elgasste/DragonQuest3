using DragonQuest3Editor.GameDataFileOps;
using DragonQuest3Editor.Graphics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor
{
   // This class is for running temporary tasks, like if you want to load in an image file to
   // replace all the existing textures in the game, or swap out sprites, stuff like that.
   public static class TempUtil
   {
      public static TileTextureSet ReplaceAllTileTexturesWithImage( string imagePath )
      {
         var bitmap = new BitmapImage( new Uri( imagePath ) );

         // Assuming the image is a grid of textures, we need to slice it into individual textures
         int textureWidth = (int)Constants.TileSize;
         int textureHeight = (int)Constants.TileSize;
         int columns = bitmap.PixelWidth / textureWidth;
         int rows = bitmap.PixelHeight / textureHeight;

         GameDataTileTextureSet gameDataTileTextureSet = new()
         {
            Header = new()
            {
               TextureCount = (uint)( columns * rows ),
               TileSize = Constants.TileSize
            },
            Pixels = new uint[columns * rows * textureWidth * textureHeight]
         };

         int pixelIndex = 0;

         for ( int y = 0; y < rows; y++ )
         {
            for ( int x = 0; x < columns; x++ )
            {
               // Create a cropped bitmap for each texture
               var rect = new Int32Rect( x * textureWidth, y * textureHeight, textureWidth, textureHeight );
               var croppedBitmap = new CroppedBitmap( bitmap, rect );

               // Convert the cropped bitmap to a byte array or whatever format your game uses
               byte[] textureData = ConvertBitmapToByteArray( croppedBitmap );
               for ( int i = 0; i < textureData.Length; i += 4 )
               {
                  uint pixel = (uint)(textureData[i + 3] << 24 | textureData[i + 2] << 16 | textureData[i + 1] << 8 | textureData[i]);
                  gameDataTileTextureSet.Pixels[pixelIndex++] = pixel;
               }
            }
         }

         return new TileTextureSet( gameDataTileTextureSet );
      }

      private static byte[] ConvertBitmapToByteArray( BitmapSource bitmap )
      {
         if ( bitmap.Format.BitsPerPixel != 8 )
         {
            throw new InvalidOperationException( $"Expected an 8-bits-per-pixel image, but got {bitmap.Format.BitsPerPixel} bits per pixel." );
         }

         var convertedBitmap = new FormatConvertedBitmap( bitmap, PixelFormats.Bgra32, null, 0 );

         int stride = convertedBitmap.PixelWidth * 4;
         byte[] pixelData = new byte[stride * convertedBitmap.PixelHeight];
         convertedBitmap.CopyPixels( pixelData, stride, 0 );

         return pixelData;
      }
   }
}
