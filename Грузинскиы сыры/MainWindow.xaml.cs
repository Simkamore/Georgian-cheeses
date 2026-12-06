using System.Windows;
using Грузинский_сыры.Services;
using Грузинский_сыры.ViewModels;

namespace Грузинский_сыры
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            // Создаем сервис и ViewModel
            IDataService dataService = new JsonDataService();
            _viewModel = new MainViewModel(dataService);

            // Привязываем данные к окну
            DataContext = _viewModel;
        }

        // ИМЕННО ЭТОГО МЕТОДА НЕ ХВАТАЛО!
        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddTaskWindow();

            // Подписываемся на событие из окна добавления
            addWindow.TaskCreated += (newTask) =>
            {
                _viewModel.AllTasks.Add(newTask);
            };

            // Открываем окно
            addWindow.ShowDialog();
        }

        // Сохраняем данные при закрытии программы
        protected override void OnClosed(System.EventArgs e)
        {
            base.OnClosed(e);
            _viewModel.SaveData();
        }
    }
}