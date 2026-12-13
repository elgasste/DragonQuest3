using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DragonQuest3Editor.ViewModels
{
   public abstract class ViewModelBase : INotifyPropertyChanged
   {
      public static event EventHandler? AnyPropertyChanged;

      public event PropertyChangedEventHandler? PropertyChanged;

      protected void OnPropertyChanged( string? propertyName )
      {
         PropertyChangedEventHandler? eventHandler = PropertyChanged;

         if (eventHandler is not null)
         {
            var args = new PropertyChangedEventArgs(propertyName);
            eventHandler(this, args);
         }
      }

      protected bool SetProperty<T>( ref T property, T newValue, [CallerMemberName] string? propertyName = null )
      {
         return SetProperty( ref property, newValue, true, propertyName );
      }

      protected bool SetProperty<T>( ref T property, T newValue, bool affectsDirtyFlag, [CallerMemberName] string? propertyName = null )
      {
         if (Equals(property, newValue))
         {
            return false;
         }
         property = newValue;
         OnPropertyChanged(propertyName);

         if (affectsDirtyFlag)
         {
            AnyPropertyChanged?.Invoke(this, EventArgs.Empty);
         }
         return true;
      }
   }
}