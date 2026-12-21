using System.Windows.Media.Imaging;

namespace DragonQuest3Editor.Graphics
{
   public interface ITileTextureProvider
   {
      public BitmapSource GetTileBitmapAtIndex( int index );
   }
}
