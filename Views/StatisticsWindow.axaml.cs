using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;

namespace MovieApp.Views
{
    public partial class StatisticsWindow : Window
    {
        public StatisticsWindow(int count, double avgRating, string favGenre, Dictionary<string, int>sttusStats)
        {
            InitializeComponent();

            CountText.Text = $"Всего фильмов: {count}" ?? "Нет данных";
            RatingText.Text = $"Средняя оценка: {Math.Round(avgRating, 1)}" ?? "Нет данных";
            GenreText.Text = $"Любимый жанр: {favGenre}" ?? "Нет данных";

            //получение кол. фильм с опр статусом
            sttusStats.TryGetValue("В планах", out int planning);
            sttusStats.TryGetValue("Смотрю", out int watching);
            sttusStats.TryGetValue("Посмотрел", out int watched);

            PlanningText.Text = $"В планах: {planning}";
            WatchingText.Text = $"Смотрю: {watching}";
            WatchedText.Text = $"Посмотрел: {watched}";


        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

