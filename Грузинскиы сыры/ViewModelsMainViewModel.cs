using Грузинский_сыры.Helpers;
using Грузинский_сыры.Models;
using Грузинский_сыры.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;

namespace Грузинский_сыры.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;

        public ObservableCollection<TaskItem> AllTasks { get; set; }
        public ICollectionView FilteredTasks { get; set; }

        private TaskState? _currentFilter;
        public TaskState? CurrentFilter
        {
            get => _currentFilter;
            set
            {
                _currentFilter = value;
                OnPropertyChanged();
                FilteredTasks.Refresh();
            }
        }

        public ICommand DeleteTaskCommand { get; }
        public ICommand ChangeStatusCommand { get; }

        public MainViewModel(IDataService dataService)
        {
            _dataService = dataService;
            AllTasks = new ObservableCollection<TaskItem>(_dataService.Load());

            FilteredTasks = CollectionViewSource.GetDefaultView(AllTasks);
            FilteredTasks.Filter = FilterTasks;

            DeleteTaskCommand = new RelayCommand(DeleteTask);
            ChangeStatusCommand = new RelayCommand(ChangeStatus);
        }

        private bool FilterTasks(object obj)
        {
            if (obj is TaskItem task)
            {
                if (CurrentFilter == null) return true;
                return task.Status == CurrentFilter;
            }
            return false;
        }

        // ИСПРАВЛЕНО: Добавлен ? после object
        private void DeleteTask(object? param)
        {
            if (param is TaskItem task) AllTasks.Remove(task);
        }

        // ИСПРАВЛЕНО: Добавлен ? после object
        private void ChangeStatus(object? param)
        {
            if (param is TaskItem task)
            {
                if (task.Status == TaskState.Запланировано) task.Status = TaskState.ВПроцессе;
                else if (task.Status == TaskState.ВПроцессе) task.Status = TaskState.Выполнено;
                else task.Status = TaskState.Запланировано;

                FilteredTasks.Refresh();
            }
        }

        public void SaveData() => _dataService.Save(AllTasks);
    }
}