using DragonQuest3Editor.Graphics;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor.ViewModels
{
   public class TileTextureViewModel : ViewModelBase
   {
      private readonly TileTextureSet _tileTextureSet;

      private int _index;
      public int Index
      {
         get => _index;
         private set => SetProperty( ref _index, value );
      }

      public uint UIndex => (uint)Index;

      private BitmapSource? _image;
      public BitmapSource? Image
      {
         get => _image;
         private set => SetProperty( ref _image, value );
      }

      public TileTextureViewModel( TileTextureSet tileTextureSet, int index )
      {
         _tileTextureSet = tileTextureSet;
         SetIndex( index );
      }

      public void SetIndex( int index )
      {
         Index = index;
         Image = _tileTextureSet.TileBitmaps[index];
      }
   }
}
