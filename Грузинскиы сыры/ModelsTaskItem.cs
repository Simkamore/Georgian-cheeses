using Грузинский_сыры.Helpers; // Заменили на правильное имя
using System;

namespace Грузинский_сыры.Models
{
    public enum TaskPriority { Низкий, Средний, Высокий }
    public enum TaskState { Запланировано, ВПроцессе, Выполнено }

    public class TaskItem : ViewModelBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        private DateTime _dueDate = DateTime.Now;
        public DateTime DueDate
        {
            get => _dueDate;
            set { _dueDate = value; OnPropertyChanged(); }
        }

        private TaskPriority _priority;
        public TaskPriority Priority
        {
            get => _priority;
            set { _priority = value; OnPropertyChanged(); }
        }

        private TaskState _status;
        public TaskState Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }
    }
}