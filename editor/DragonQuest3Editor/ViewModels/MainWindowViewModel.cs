using DragonQuest3Editor.GameData;
using System.Windows;

namespace DragonQuest3Editor.ViewModels
{
   public class MainWindowViewModel : ViewModelBase
   {
      private GameDataRoot _gameData;

      public MainWindowViewModel()
      {
         GameDataLoader loader = new();

         try
         {
            _gameData = loader.LoadFromFile( Constants.GameDataFilePath );
         }
         catch ( Exception e )
         {
            var msg = $"Error loading game data: {e.Message}\n\nWould you like to continue with an empty game data file?";
            var result = MessageBox.Show( msg, "Error", MessageBoxButton.YesNo, MessageBoxImage.Error );

            if( result == MessageBoxResult.No )
            {
               Application.Current.Shutdown();
            }
            else
            {
               _gameData = GameDataLoader.GetDefaultGameData();
            }
         }
      }
   }
}
