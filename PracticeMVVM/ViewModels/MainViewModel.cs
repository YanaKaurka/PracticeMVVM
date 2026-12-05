using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PracticeMVVM.Services;

namespace PracticeMVVM.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _nav;

    [ObservableProperty]
    private ObservableObject? _currentViewModel;

    public bool CanGoBack => _nav.CanGoBack;

    public MainViewModel(INavigationService nav)
    {
        _nav = nav;
        _nav.CurrentViewModelChanged += () =>
        {
            CurrentViewModel = _nav.CurrentViewModel;
            OnPropertyChanged(nameof(CanGoBack));
        };

        _nav.NavigateTo<HabitListViewModel>();
        CurrentViewModel = _nav.CurrentViewModel;
    }

    [RelayCommand]
    private void GoBack() => _nav.GoBack();
}
