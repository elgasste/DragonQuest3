using DragonQuest3Editor.GameDataFileOps;
using System.Windows;

namespace DragonQuest3Editor.ViewModels
{
   public class MainWindowViewModel : ViewModelBase
   {
      private GameData _gameData;

      public MainWindowViewModel()
      {
         try
         {
            GameDataReader gameDataReader = new();
            _gameData = gameDataReader.ReadFromFile( Constants.GameDataFilePath );

            // TODO: this is to make sure our read/write system works, get rid of it eventually
            GameDataWriter.WriteToFile( ref _gameData, Constants.GameDataFilePath );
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
      }
   }
}
