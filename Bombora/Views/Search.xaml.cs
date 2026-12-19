using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Bombora.Models;

namespace Bombora.Views
{
    public partial class Search : Window
    {
        public string SelectionTarget { get; set; }
        private List<object> fullList = new List<object>();
        public object SelectedObject { get; set; }

        // Передаём контекст БД явно, чтобы не зависеть от Bibliotekar.db
        private user25Entities _db;

        public Search(user25Entities db)
        {
            InitializeComponent();
            _db = db;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (_db == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка");
                return;
            }

            try
            {
                if (SelectionTarget == "FindReader")
                {
                    // Загружаем читателей напрямую, без Cast<object>
                    var readers = _db.Читатель.ToList();
                    fullList = new List<object>(readers);
                    ResultLV.ItemTemplate = (DataTemplate)Resources["ReaderTemplate"];
                }
                else if (SelectionTarget == "FindBook")
                {
                    var books = _db.Книга.ToList()
                        .Select(b => new КнигаM
                        {
                            ISBN = b.ISBN,
                            Фото_обложки = b.Фото_обложки,
                            Название_книги = b.Название_книги,
                            Автор = b.Писатель != null ? b.Писатель.Автор_книги : "—",
                            Жанр = b.Рубрикатор != null ? b.Рубрикатор.Название_жанра : "—",
                            Наличие = b.Наличие
                        }).ToList();
                    fullList = new List<object>(books);
                    ResultLV.ItemTemplate = (DataTemplate)Resources["BookTemplate"];
                }

                // Проверяем, что данные загрузились
                if (fullList.Count == 0)
                {
                    MessageBox.Show($"Список {(SelectionTarget == "FindReader" ? "читателей" : "книг")} пуст в базе данных!", "Информация");
                }

                ResultLV.ItemsSource = fullList;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void tbSearch_TextChanged(object sender, RoutedEventArgs e)
        {
            var filter = (tbSearch.Text ?? string.Empty).Trim().ToLower();

            IEnumerable<object> filtered = fullList;

            if (SelectionTarget == "FindReader")
            {
                filtered = fullList
                    .OfType<Читатель>()  // OfType безопаснее чем Cast
                    .Where(s => (s.ФИО_читателя ?? string.Empty).ToLower().Contains(filter))
                    .Cast<object>();
            }
            else if (SelectionTarget == "FindBook")
            {
                filtered = fullList
                    .OfType<КнигаM>()
                    .Where(s => (s.Название_книги ?? string.Empty).ToLower().Contains(filter))
                    .Cast<object>();
            }

            ResultLV.ItemsSource = filtered.ToList();
        }

        private void ResultLV_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var item = ResultLV.SelectedItem;
            if (item == null) return;
            SelectedObject = item;
            this.DialogResult = true;
            this.Close();
        }
    }
}