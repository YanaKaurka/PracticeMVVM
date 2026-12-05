using PracticeMVVM.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Text;
using System.Threading.Tasks;

namespace PracticeMVVM.Services;

public interface IHabitRepository
{
    ObservableCollection<Habit> Habits { get; }
    void Add(Habit habit);
    void Remove(Habit habit);
}
