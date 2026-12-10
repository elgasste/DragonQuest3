using DragonQuest3Editor.GameDataFileOps;
using DragonQuest3Editor.Graphics;
using System.Windows;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor.ViewModels
{
   public class MainWindowViewModel : ViewModelBase
   {
      private GameData _gameData;

      private readonly TileTextureSet _tileTextureSet;
      private readonly ActiveSpriteTextureSet _activeSpriteTextureSet;

      public IReadOnlyList<ActiveSpriteTexture> ActiveSpriteTextures => _activeSpriteTextureSet.SpriteTextures;

      public MainWindowViewModel()
      {
         try
         {
            GameDataReader gameDataReader = new();
            _gameData = gameDataReader.ReadFromFile( Constants.GameDataFilePath );
         }
         catch ( Exception e )
         {
            var msg = $"Error loading game data: {e.Message}\n\nWould you like to continue with an empty game data file?";
            var result = MessageBox.Show( msg, "Error", MessageBoxButton.YesNo, MessageBoxImage.Error );

            if ( result == MessageBoxResult.No )
            {
               Application.Current.Shutdown();
            }
            else
            {
               _gameData = GameDataReader.GetDefaultGameData();
            }
         }

         _tileTextureSet = new TileTextureSet( _gameData.TileTextureSet );
         _activeSpriteTextureSet = new ActiveSpriteTextureSet( _gameData.ActiveSpriteTextureSet );

         _gameData.TileTextureSet = _tileTextureSet.GetGameDataTileTextureSet();
         _gameData.ActiveSpriteTextureSet = _activeSpriteTextureSet.GetGameDataActiveSpriteTextureSet();

         GameDataWriter.WriteToFile( ref _gameData, Constants.GameDataFilePath );
      }
   }
}
