using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PracticeMVVM.Models;
using PracticeMVVM.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;


namespace PracticeMVVM.ViewModels;

public partial class HabitListViewModel : ObservableObject
{
    private readonly IHabitRepository _repo;
    private readonly INavigationService _nav;
    private readonly IDialogService _dialog;
    private readonly IServiceProvider _sp;

    public ObservableCollection<Habit> Habits => _repo.Habits;

    public int ActiveHabitsCount => Habits.Count(h => h.IsActive);

    public HabitListViewModel(IHabitRepository repo, INavigationService nav,
                              IDialogService dialog, IServiceProvider sp)
    {
        _repo = repo;
        _nav = nav;
        _dialog = dialog;
        _sp = sp;
    }

    [RelayCommand]
    private void AddHabit()
    {
        var vm = _sp.GetRequiredService<HabitEditViewModel>();
        vm.Load(null);
        _nav.NavigateTo(vm);
    }

    [RelayCommand]
    private void EditHabit(Habit? habit)
    {
        if (habit is null) return;
        var vm = _sp.GetRequiredService<HabitEditViewModel>();
        vm.Load(habit);
        _nav.NavigateTo(vm);
    }

    [RelayCommand]
    private void DeleteHabit(Habit? habit)
    {
        if (habit is null) return;
        if (_dialog.Confirm($"Удалить привычку \"{habit.Name}\"?"))
            _repo.Remove(habit);
    }

    [RelayCommand]
    private void OpenDashboard() => _nav.NavigateTo<HabitDashboardViewModel>();

    [RelayCommand]
    private void RefreshCounters() => OnPropertyChanged(nameof(ActiveHabitsCount));
}
