using System.Linq;
using System.Windows;

namespace Bombora.Views
{
    public partial class Login : Window
    {
        private string btnName;
        public static user25Entities db;

        public Login(string btnName)
        {
            InitializeComponent();
            this.btnName = btnName;
            db = new user25Entities();
        }

        private void Vhod(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbID.Text, out int id))
            {
                MessageBox.Show("Не введен логин!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (btnName == "Chit")
            {
                var chit = db.Читатель.FirstOrDefault(o => o.ID_Формуляра == id);
                if (chit == null)
                {
                    MessageBox.Show("Читатель не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                string password = tbPassword.Text;
                if (password == chit.Пароль_читателя)
                {
                    Chitatel v = new Chitatel(chit, db);
                    v.Show();
                    this.Close();
                }
                else
                    MessageBox.Show("Неправильно введен пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            if (btnName == "Bibl")
            {
                var bibl = db.Библиотекарь.FirstOrDefault(o => o.ID_Библиотекаря == id);
                if (bibl == null)
                {
                    MessageBox.Show("Библиотекарь не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                string password = tbPassword.Text;
                if (password == bibl.Пароль_библиотекаря)
                {
                    Bibliotekar v = new Bibliotekar(bibl, db);
                    v.Show();
                    this.Close();
                }
                else
                    MessageBox.Show("Неправильно введен пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Reset(object sender, RoutedEventArgs e)
        {
            tbID.Text = string.Empty;
            tbPassword.Text = string.Empty;
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            MainWindow v = new MainWindow();
            v.Show();
            this.Close();
        }
    }
}
