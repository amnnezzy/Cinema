using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MovieApp.Data;
using MovieApp.Models;
using Avalonia.Media.Imaging;


namespace MovieApp.Views
{
    public partial class MainWindow : Window
    {
        private crudDB db = new crudDB();
        private List<Movie> allMovies = new List<Movie>();
        private string _searchText = "";
        private string _selectedStatus = "Все";
        public MainWindow()
        {
            InitializeComponent();
            StatusFilter.ItemsSource = new List<string>
            {
                "Все",
                "В планах",
                "Смотрю",
                "Посмотрел"
            };
            StatusFilter.SelectedItem = "Все";
            LoadMovies();
        }
        private void LoadMovies()
        {
            allMovies = db.GetAllMovies();  
            Filters();          
        }
        private void Filters()
        {
            var filtredMov = allMovies;
            if (_selectedStatus != "Все")
            {
                filtredMov = filtredMov.Where(m => m.Status == _selectedStatus).ToList();
            }
            if (!string.IsNullOrEmpty(_searchText))
            {
                filtredMov = filtredMov.Where(m => m.Title.ToLower().Contains(_searchText.ToLower()) || m.Director.ToLower().Contains(_searchText.ToLower())).ToList();
            }
            MoviesList.ItemsSource = filtredMov;
        }
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) //текст в поле поиска
        {
            _searchText = SearchBox.Text ?? "";
            Filters();
        }
        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedStatus = StatusFilter.SelectedItem?.ToString() ?? "Все";
            Filters();
        } //измение фильтра статус
        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new MovieWindow(this);
            bool? result = await window.ShowDialog<bool?>(this);
            if (result == true) {await MessageBox.Show(this, "Фильм успешно добавлен!", "SUCCESS!"); ReloadMovies(); }
        }
        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var buton = sender as Button;
            var editedMovie = buton?.CommandParameter as Movie;
            var window = new MovieWindow(this, editedMovie);
            bool? result = await window.ShowDialog<bool?>(this);
            if (result == true) { await MessageBox.Show(this, "Фильм успешно обновлен!", "SUCCESS!"); ReloadMovies(); }
        
        }
        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var deletedMovie = button?.CommandParameter as Movie;

            if (deletedMovie == null) return;

            var result = await MessageBox.Show(this, $"Удалить фильм: '{deletedMovie.Title}'?", "подтверждение", MessageBox.MessageBoxButtons.YesNo);
            if (result == MessageBox.MessageBoxResult.Yes)
            {
                db.DeleteMovie(deletedMovie.Id);
                await MessageBox.Show(this, "Фильм был успешно удален!", "SUCCESS!");
                ReloadMovies();
            }

        }

        private void StatsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int count = db.GetMoviesCount();
                double avgRating = db.GetAverageRating();
                string favGenre = db.GetFavoriteGenre();
                var sttusStats = db.GetStatusStats();

                var window = new StatisticsWindow(count, avgRating, favGenre, sttusStats);
                window.ShowDialog(this);
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка при открытии статистики: {ex.Message}"); }
            
        }
        public void ReloadMovies()
        {
            allMovies = db.GetAllMovies();
            Filters();
        }
    }
}

