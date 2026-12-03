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
            // MUFFINS
            _gameData = gameDataReader.ReadFromFile( Constants.GameDataFilePath );
            //_gameData = gameDataReader.ReadFromFile( Constants.GameDataTestFilePath );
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

         // TODO: this is purely for testing purposes, it'll go somewhere else later
         var question = "Try writing the game data to a file?";
         var response = MessageBox.Show( question, "Write Game Data", MessageBoxButton.YesNo, MessageBoxImage.Question );

         if ( response == MessageBoxResult.Yes )
         {
            GameDataWriter.WriteToFile( ref _gameData, Constants.GameDataTestFilePath );
         }
      }
   }
}
