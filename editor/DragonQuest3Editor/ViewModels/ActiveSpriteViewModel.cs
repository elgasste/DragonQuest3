using DragonQuest3Editor.Graphics;
using System.Collections.ObjectModel;

namespace DragonQuest3Editor.ViewModels
{
   public class ActiveSpriteViewModel : ViewModelBase
   {
      private readonly ActiveSpriteTextureSet _activeSpriteTextureSet;

      private int _index;
      public int Index
      {
         get => _index;
         private set => SetProperty( ref _index, value );
      }

      private string _name = string.Empty;
      public string Name
      {
         get => _name;
         private set => SetProperty( ref _name, value );
      }

      public ObservableCollection<ActiveSpriteFrameViewModel> ActiveSpriteFrameViewModels { get; } = [];

      public ActiveSpriteViewModel( ActiveSpriteTextureSet activeSpriteTextureSet, int index )
      {
         _activeSpriteTextureSet = activeSpriteTextureSet;
         SetIndex( index );
      }

      public void SetIndex( int index )
      {
         Index = index;
         ActiveSpriteFrameViewModels.Clear();

         var activeSpriteTexture = _activeSpriteTextureSet.SpriteTextures[index];
         Name = activeSpriteTexture.Name;

         for ( int i = 0; i < activeSpriteTexture.FrameBitmaps.Count; i++ )
         {
            ActiveSpriteFrameViewModels.Add( new ActiveSpriteFrameViewModel( activeSpriteTexture, i ) );
         }
      }
   }
}
