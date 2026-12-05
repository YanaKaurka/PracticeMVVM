using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Threading.Tasks;

namespace PracticeMVVM.Services;

public interface INavigationService
{
    ObservableObject? CurrentViewModel { get; }
    bool CanGoBack { get; }
    void NavigateTo<TViewModel>() where TViewModel : ObservableObject;
    void NavigateTo(ObservableObject viewModel);
    void GoBack();
    event Action? CurrentViewModelChanged;
}
