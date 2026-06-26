using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
//using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using MovieApp.Data;
using MovieApp.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MovieApp.Views
{
    public partial class MovieWindow : Window
    {
        private crudDB db = new crudDB();
        private Movie _movie;
        private bool editMode;
        private MainWindow _mainWindow;
        public MovieWindow(MainWindow mainWindow) : this(mainWindow, new Movie()) { }
        public MovieWindow(MainWindow mainWindow, Movie movie) // конструктор для ред/доб фильма
        {
            InitializeComponent();
            _movie = movie;
            _mainWindow = mainWindow;
            if (editMode = movie.Id > 0)
            {
                TitleBox.Text = movie.Title;
                YearBox.Value = movie.Year;
                DirectorBox.Text = movie.Director;
                GenreBox.Text = movie.Genre;
                DurationBox.Value = movie.Duration;
                RatingSlider.ValueChanged += RatingSlider_ValueChanged; //+подписка на событие(изменение текста оценки)
                if (movie.Rating.HasValue)
                {
                    RatingSlider.Value = movie.Rating.Value;
                    RatingValueText.Text = $"★{movie.Rating.Value}";
                }
                if (movie.Status == "В планах") StatusPlanned.IsChecked = true;
                else if (movie.Status == "Смотрю") StatusWatching.IsChecked = true;
                else if (movie.Status == "Посмотрел") StatusWatched.IsChecked = true;
                ReviewBox.Text = movie.Review;
                if (!string.IsNullOrEmpty(movie.PosterPath))
                {
                    PosterPathBox.Text = movie.PosterPath;
                    LoadPoster(movie.PosterPath);
                }
            }
        }
        private async void BrowsePosterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Выберите постер", AllowMultiple = false, FileTypeFilter = new[]
                    {
                        new FilePickerFileType("Изображения")
                        {
                            Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.bmp", "*.gif" }
                        }
                    }
                });

                if (files != null && files.Count > 0)
                {
                    var file = files[0];
                    string sourcePath = file.Path.LocalPath;
                    string fileName = Path.GetFileName(sourcePath);

                    string assetsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
                    Directory.CreateDirectory(assetsFolder);

                    string destPath = Path.Combine(assetsFolder, fileName);
                    File.Copy(sourcePath, destPath, true);

                    PosterPathBox.Text = fileName;
                    LoadPoster(fileName);
                }
            }
            catch (Exception ex)
            {
                await MessageBox.Show(this, $"Ошибка при загрузке изображения: {ex.Message}", "Ошибка");
            }
        }
        private void PosterPathBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadPoster(PosterPathBox.Text);
        }
        private void LoadPoster(string fileName)
        {
            try
            {
                if (!string.IsNullOrEmpty(fileName))
                {
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", fileName);

                    if (File.Exists(fullPath))
                    {
                        PosterPreview.Source = new Bitmap(fullPath);
                    }
                    else
                    {
                        PosterPreview.Source = null;
                    }
                }
                else
                {
                    PosterPreview.Source = null;
                }
            }
            catch
            {
                PosterPreview.Source = null;
            }
        }
        private void RatingSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e) //слайдер
        {
            int rating = (int)RatingSlider.Value;
            RatingValueText.Text = $"★{rating}";
        }
        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                await MessageBox.Show(this, "Введите название фильма", "Ошибка");
                TitleBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(PosterPathBox.Text?.Trim()) || !File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", PosterPathBox.Text.Trim())))
            {
                await MessageBox.Show(this, "Выберите постер фильма. Обратите внимание на формат.", "Ошибка");
                PosterPathBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(YearBox.Text) || YearBox.Value > 2100 || YearBox.Value < 1900)
            {
                await MessageBox.Show(this, "Введите корректный год фильма (1900-2100 гг)", "Ошибка");
                YearBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(DirectorBox.Text))
            {
                await MessageBox.Show(this, "Введите режиссера(ов) фильма", "Ошибка");
                DirectorBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(GenreBox.Text))
            {
                await MessageBox.Show(this, "Введите жанр(ы) фильма", "Ошибка");
                GenreBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(DurationBox.Text) || DurationBox.Value < 1)
            {
                await MessageBox.Show(this, "Введите длительность фильма (мин)", "Ошибка");
                DurationBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(ReviewBox.Text))
            {
                await MessageBox.Show(this, "Напишите отзыв к фильму. Если он 'В планах'/'Смотрю', напишите заметку или ваши ожидания от фильма", "Ошибка");
                GenreBox.Focus();
                return;
            }

            _movie.Title = TitleBox.Text;
            _movie.Year = (int?)YearBox.Value;
            _movie.Director = DirectorBox.Text ?? "";
            _movie.Genre = GenreBox.Text ?? "";
            _movie.Duration = (int?)DurationBox.Value;
            _movie.Rating = (int)RatingSlider.Value;
            _movie.Review = ReviewBox.Text ?? "";
            if (StatusPlanned.IsChecked == true) _movie.Status = "В планах";
            else if (StatusWatching.IsChecked == true) _movie.Status = "Смотрю";
            else if (StatusWatched.IsChecked == true) _movie.Status = "Посмотрел";
            _movie.PosterPath = PosterPathBox.Text ?? "";
            if (editMode) db.UpdateMovie(_movie);
            else db.AddMovie(_movie);
            _mainWindow.ReloadMovies();
            Close(true);
        }
        public void Close(bool result)
        {
            base.Close(result);
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close(); 
        }
    }
}

