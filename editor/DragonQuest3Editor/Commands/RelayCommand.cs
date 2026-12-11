using System.Windows.Input;

namespace DragonQuest3Editor.Commands
{
   public class RelayCommand( Action execute, Func<bool> canExecute ) : ICommand
   {
      readonly Action _execute = execute ?? throw new ArgumentNullException( nameof( execute ) );
      readonly Func<bool> _canExecute = canExecute;

      public RelayCommand( Action execute )
         : this( execute, null! )
      {
      }

      public bool CanExecute( object? parameter ) => _canExecute is null || _canExecute();

      public event EventHandler? CanExecuteChanged
      {
         add
         {
            if ( _canExecute is not null )
            {
               CommandManager.RequerySuggested += value;
            }
         }
         remove
         {
            if ( _canExecute is not null )
            {
               CommandManager.RequerySuggested -= value;
            }
         }
      }

      public void Execute( object? parameter ) => _execute();
   }
}
