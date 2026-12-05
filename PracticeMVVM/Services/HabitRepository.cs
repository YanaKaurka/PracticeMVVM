using PracticeMVVM.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PracticeMVVM.Services;

public class HabitRepository : IHabitRepository
{
    public ObservableCollection<Habit> Habits { get; } = new();

    public HabitRepository()
    {
        Habits.Add(new Habit { Name = "Зарядка", TargetDays = 30, CurrentStreak = 12, Category = "Спорт" });
        Habits.Add(new Habit { Name = "Чтение 20 страниц", TargetDays = 60, CurrentStreak = 60, Category = "Развитие" });
        Habits.Add(new Habit { Name = "Вода 2л", TargetDays = 21, CurrentStreak = 5, Category = "Здоровье" });
        Habits.Add(new Habit { Name = "Медитация", TargetDays = 14, CurrentStreak = 0, Category = "Ментальное", IsActive = false });
    }

    public void Add(Habit habit) => Habits.Add(habit);
    public void Remove(Habit habit) => Habits.Remove(habit);
}
