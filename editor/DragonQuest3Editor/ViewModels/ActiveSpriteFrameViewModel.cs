using DragonQuest3Editor.Graphics;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor.ViewModels
{
   public class ActiveSpriteFrameViewModel : ViewModelBase
   {
      private readonly ActiveSpriteTexture _activeSpriteTexture;

      private int _index;
      public int Index
      {
         get => _index;
         private set => SetProperty( ref _index, value );
      }

      private BitmapSource? _image;
      public BitmapSource? Image
      {
         get => _image;
         private set => SetProperty( ref _image, value );
      }

      public ActiveSpriteFrameViewModel( ActiveSpriteTexture activeSpriteTexture, int index )
      {
         _activeSpriteTexture = activeSpriteTexture;
         SetIndex( index );
      }

      public void SetIndex( int index )
      {
         Index = index;
         Image = _activeSpriteTexture.FrameBitmaps[index];
      }
   }
}
