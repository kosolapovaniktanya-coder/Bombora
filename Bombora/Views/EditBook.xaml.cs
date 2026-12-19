using System;
using System.Linq;
using System.Windows;

namespace Bombora.Views
{
    public partial class EditBook : Window
    {
        private Книга выбранная_книга;

        public EditBook(Книга выбор)
        {
            InitializeComponent();
            выбранная_книга = выбор;
            DataContext = выбранная_книга;
            cbАвтор.ItemsSource = Bibliotekar.db.Писатель.ToList();
            cbИздание.ItemsSource = Bibliotekar.db.Издательство.ToList();
            cbЖанр.ItemsSource = Bibliotekar.db.Рубрикатор.ToList();
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            if (выбранная_книга == null)
            {
                выбранная_книга = new Книга();
                выбранная_книга.ISBN = tbISBN.Text;
                выбранная_книга.Название_книги = tbНазвание.Text;
                выбранная_книга.Автор = (int)cbАвтор.SelectedValue;
                выбранная_книга.Издательство = (int)cbИздание.SelectedValue;
                выбранная_книга.Год_выпуска = Convert.ToInt32(tbВыпуск.Text);
                выбранная_книга.Жанр = (int)cbЖанр.SelectedValue;
                выбранная_книга.Количество_страниц = Convert.ToInt32(tbКоличество.Text);
                выбранная_книга.Примечание = tbПримечание.Text;
                выбранная_книга.Наличие = cНаличие.IsChecked.Value;
                выбранная_книга.Фото_обложки = tbФото.Text;
                Bibliotekar.db.Книга.Add(выбранная_книга);
            }
            Bibliotekar.db.SaveChanges();
            MessageBox.Show("Изменение в базе данных сохранены", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
    }
}
