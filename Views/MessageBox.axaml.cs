using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using System;
using System.Threading.Tasks;

namespace MovieApp.Views
{
    public partial class MessageBox : Window
    {
        public enum MessageBoxResult { Ok, Yes, No, Cancel }
        public enum MessageBoxButtons { Ok, YesNo }

        private MessageBoxResult result = MessageBoxResult.Cancel;

        private MessageBox() => InitializeComponent();

        public static async Task<MessageBoxResult> Show(Window owner, string message, string title, MessageBoxButtons buttons) // соб. с да/нет 
        {
            var box = new MessageBox { Title = title };
            box.MessageText.Text = message;

            if (buttons == MessageBoxButtons.YesNo)
            {
                box.YesButton.IsVisible = true;
                box.NoButton.IsVisible = true;
                box.OkButton.IsVisible = false;
            }

            await box.ShowDialog(owner);
            return box.result;
        }
        public static async Task Show(Window owner, string message, string title = "Сообщение") // соб. 'ок'
        {
            var box = new MessageBox { Title = title };
            box.MessageText.Text = message;
            box.OkButton.IsVisible = true;
            box.YesButton.IsVisible = false;
            box.NoButton.IsVisible = false;
            await box.ShowDialog(owner);
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            result = MessageBoxResult.Yes;
            Close();
        }
        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            result = MessageBoxResult.No;
            Close();
        }
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            result = MessageBoxResult.Ok;
            Close();
        }
    }
}

