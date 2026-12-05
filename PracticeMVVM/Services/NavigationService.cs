using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace PracticeMVVM.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _sp;
    private readonly Stack<ObservableObject> _history = new();

    public NavigationService(IServiceProvider sp) => _sp = sp;

    public ObservableObject? CurrentViewModel { get; private set; }
    public bool CanGoBack => _history.Count > 0;

    public event Action? CurrentViewModelChanged;

    public void NavigateTo<TViewModel>() where TViewModel : ObservableObject
        => NavigateTo(_sp.GetRequiredService<TViewModel>());

    public void NavigateTo(ObservableObject viewModel)
    {
        if (CurrentViewModel is not null)
            _history.Push(CurrentViewModel);

        CurrentViewModel = viewModel;
        CurrentViewModelChanged?.Invoke();
    }

    public void GoBack()
    {
        if (_history.Count == 0) return;
        CurrentViewModel = _history.Pop();
        CurrentViewModelChanged?.Invoke();
    }
}
