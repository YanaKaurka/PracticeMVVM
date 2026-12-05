using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PracticeMVVM.Models;
using PracticeMVVM.Services;

namespace PracticeMVVM.ViewModels;

public partial class HabitEditViewModel : ObservableObject
{
    private readonly IHabitRepository _repo;
    private readonly INavigationService _nav;
    private Habit? _editing;

    [ObservableProperty] private string _name = "";
    [ObservableProperty] private int _targetDays = 1;
    [ObservableProperty] private int _currentStreak = 0;
    [ObservableProperty] private string _category = "";
    [ObservableProperty] private bool _isActive = true;

    [ObservableProperty] private string _title = "Новая привычка";

    public HabitEditViewModel(IHabitRepository repo, INavigationService nav)
    {
        _repo = repo;
        _nav = nav;
    }

    public void Load(Habit? habit)
    {
        _editing = habit;
        if (habit is null)
        {
            Title = "Новая привычка";
            Name = ""; TargetDays = 1; CurrentStreak = 0; Category = ""; IsActive = true;
        }
        else
        {
            Title = "Редактирование привычки";
            Name = habit.Name;
            TargetDays = habit.TargetDays;
            CurrentStreak = habit.CurrentStreak;
            Category = habit.Category;
            IsActive = habit.IsActive;
        }
    }

    private bool CanSave() =>
        !string.IsNullOrWhiteSpace(Name) && TargetDays > 0 && CurrentStreak >= 0;

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (_editing is null)
        {
            _repo.Add(new Habit
            {
                Name = Name,
                TargetDays = TargetDays,
                CurrentStreak = CurrentStreak,
                Category = Category,
                IsActive = IsActive
            });
        }
        else
        {
            _editing.Name = Name;
            _editing.TargetDays = TargetDays;
            _editing.CurrentStreak = CurrentStreak;
            _editing.Category = Category;
            _editing.IsActive = IsActive;
        }
        _nav.GoBack();
    }

    [RelayCommand]
    private void Cancel() => _nav.GoBack();

    partial void OnNameChanged(string value) => SaveCommand.NotifyCanExecuteChanged();
    partial void OnTargetDaysChanged(int value) => SaveCommand.NotifyCanExecuteChanged();
    partial void OnCurrentStreakChanged(int value) => SaveCommand.NotifyCanExecuteChanged();
}
