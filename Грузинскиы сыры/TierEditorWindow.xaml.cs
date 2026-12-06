using System.Windows;
using Грузинский_сыры.ViewModels;

namespace Грузинский_сыры
{
    public partial class TierEditorWindow : Window
    {
        // Мы добавили параметр MainViewModel viewModel в конструктор
        public TierEditorWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel; // Передаем данные из главного окна
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}