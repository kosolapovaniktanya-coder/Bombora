using System.Windows;

namespace Bombora.Views
{
    public partial class EditChit : Window
    {
        private Читатель читатель;

        public EditChit(Читатель читатель)
        {
            InitializeComponent();
            this.читатель = читатель;
            DataContext = читатель;
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            if (читатель == null)
            {
                читатель = new Читатель();
                читатель.ID_Формуляра = 0;
                читатель.ФИО_читателя = tbФИО.Text;
                читатель.Рождение_читателя = dДатаРождения.SelectedDate.Value.Date;
                читатель.Телефон_читателя = tbТелефон.Text;
                читатель.Адрес_читателя = tbАдрес.Text;
                читатель.Пароль_читателя = tbПароль.Text;
                Bibliotekar.db.Читатель.Add(читатель);
            }
            Bibliotekar.db.SaveChanges();
            MessageBox.Show("Изменение в базе данных сохранены", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
    }
}
