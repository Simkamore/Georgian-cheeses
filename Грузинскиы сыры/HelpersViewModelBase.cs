using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Грузинский_сыры.Helpers
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        // Добавлен ? после PropertyChangedEventHandler
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}