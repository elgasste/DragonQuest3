using DragonQuest3Editor.ViewModels;
using System.ComponentModel;
using System.Windows;

namespace DragonQuest3Editor.Views
{
   public partial class MainWindow : Window
   {
      private readonly MainWindowViewModel _viewModel;

      public MainWindow()
      {
         InitializeComponent();
         _viewModel = new MainWindowViewModel();
         DataContext = _viewModel;
      }

      private void Window_Closing( object? sender, CancelEventArgs e )
      {
         if ( !_viewModel.IsDirty )
         {
            return;
         }

         var result = MessageBox.Show( "You have unsaved changes to the game data. Would you like to save before closing?", "Unsaved Changes", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning );

         switch ( result )
         {
            case MessageBoxResult.Yes:
               _viewModel.SaveGameData();
               _viewModel.SaveEditorData();
               break;
            case MessageBoxResult.Cancel:
               e.Cancel = true;
               break;
         }
      }
   }
}