using System.Windows;
using System.Windows.Controls;
using Bombora.Views;

namespace Bombora
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn.Name == "Gust")
            {
                user25Entities db = new user25Entities();
                Gust v = new Gust(db);
                v.Show();
            }
            else
            {
                Login v = new Login(btn.Name);
                v.Show();
            }
            Close();
        }
    }
}
