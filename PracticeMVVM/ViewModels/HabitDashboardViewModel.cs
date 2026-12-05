using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PracticeMVVM.Models;
using PracticeMVVM.Services;

namespace PracticeMVVM.ViewModels;

public partial class HabitDashboardViewModel : ObservableObject
{
    private readonly IHabitRepository _repo;
    private readonly INavigationService _nav;

    public ObservableCollection<Habit> Habits => _repo.Habits;

    public int ActiveHabitsCount => Habits.Count(h => h.IsActive);
    public int TotalHabitsCount => Habits.Count;
    public double AverageProgress => Habits.Count == 0 ? 0 : Habits.Average(h => h.ProgressPercent);

    [ObservableProperty] private Habit? _selectedHabit;

    public double SelectedHabitProgress => SelectedHabit?.ProgressPercent ?? 0;

    public HabitDashboardViewModel(IHabitRepository repo, INavigationService nav)
    {
        _repo = repo;
        _nav = nav;
    }

    partial void OnSelectedHabitChanged(Habit? value) =>
        OnPropertyChanged(nameof(SelectedHabitProgress));

    [RelayCommand]
    private void Back() => _nav.GoBack();

    [RelayCommand]
    private void Refresh()
    {
        OnPropertyChanged(nameof(ActiveHabitsCount));
        OnPropertyChanged(nameof(TotalHabitsCount));
        OnPropertyChanged(nameof(AverageProgress));
        OnPropertyChanged(nameof(SelectedHabitProgress));
    }
}
