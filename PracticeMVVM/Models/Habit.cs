using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeMVVM.Models;

public partial class Habit : ObservableObject
{
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private int _targetDays = 1;
    [ObservableProperty] private int _currentStreak = 0;
    [ObservableProperty] private string _category = "";
    [ObservableProperty] private bool _isActive = true;

    public double ProgressPercent =>
        TargetDays <= 0 ? 0 : Math.Min(100.0, CurrentStreak * 100.0 / TargetDays);

    public bool IsGoalReached => CurrentStreak >= TargetDays;
}
