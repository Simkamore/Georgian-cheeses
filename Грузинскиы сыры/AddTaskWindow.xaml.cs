using System;
using System.Windows;
using Грузинский_сыры.Models;

namespace Грузинский_сыры
{
    public partial class AddTaskWindow : Window
    {
        public event Action<TaskItem>? TaskCreated;

        public AddTaskWindow()
        {
            InitializeComponent();
            PriorityComboBox.ItemsSource = Enum.GetValues(typeof(TaskPriority));
            PriorityComboBox.SelectedIndex = 1;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название блюда/задачи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newTask = new TaskItem
            {
                Title = TitleTextBox.Text,
                DueDate = DueDatePicker.SelectedDate ?? DateTime.Now,
                Priority = (TaskPriority)PriorityComboBox.SelectedItem,
                Status = TaskState.Запланировано
            };

            TaskCreated?.Invoke(newTask);
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}