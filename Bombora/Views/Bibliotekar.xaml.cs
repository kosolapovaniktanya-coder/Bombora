using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Reflection;
using Bombora.Models;

namespace Bombora.Views
{
    public partial class Bibliotekar : Window
    {
        public static Библиотекарь авторизированный_библиотекарь;
        public static user25Entities db;
        private List<КнигаM> книги;
        private List<Читатель> читатели;
        private List<Форма> формы;

        public Bibliotekar(Библиотекарь библиотекарь, user25Entities b)
        {
            InitializeComponent();
            db = b;

            книги = new List<КнигаM>();
            dgBook.ItemsSource = книги;
            FilterB();

            читатели = new List<Читатель>();
            dgChit.ItemsSource = читатели;
            FilterC();

            формы = new List<Форма>();
            lvForm.ItemsSource = формы;

            авторизированный_библиотекарь = библиотекарь;
            DataContext = авторизированный_библиотекарь;

            dgPist.ItemsSource = db.Книга.ToList();
            cbPist.ItemsSource = db.Писатель.ToList();

            FilterF();
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            MainWindow v = new MainWindow();
            v.Show();
            this.Close();
        }

        private void FilterB()
        {
            книги.Clear();
            var query = db.Книга.AsQueryable();
            string n = string.Empty;
            if (tbНазвание != null && tbНазвание.Text != null)
                n = tbНазвание.Text.Trim();
            if (n.Length > 0)
                query = query.Where(o => o.Название_книги != null && o.Название_книги.Contains(n));
            string a = string.Empty;
            if (tbАвтор != null && tbАвтор.Text != null)
                a = tbАвтор.Text.Trim();
            if (a.Length > 0)
                query = query.Where(o => o.Писатель != null && o.Писатель.Автор_книги.Contains(a));
            string g = string.Empty;
            if (tbЖанр != null && tbЖанр.Text != null)
                g = tbЖанр.Text.Trim();
            if (g.Length > 0)
                query = query.Where(o => o.Рубрикатор != null && o.Рубрикатор.Название_жанра.Contains(g));
            var vseB = query.ToList();
            foreach (var o in vseB)
            {
                var vm = new КнигаM
                {
                    ISBN = o.ISBN,
                    Фото_обложки = o.Фото_обложки,
                    Название_книги = o.Название_книги,
                    Автор = o.Писатель.Автор_книги,
                    Жанр = o.Рубрикатор.Название_жанра,
                    Наличие = o.Наличие
                };
                книги.Add(vm);
            }
            dgBook.ItemsSource = null;
            dgBook.ItemsSource = книги;
        }

        private void FilterC()
        {
            читатели.Clear();
            var query = db.Читатель.AsQueryable();
            string n = string.Empty;
            if (tbФИО != null && tbФИО.Text != null)
                n = tbФИО.Text.Trim();
            if (n.Length > 0)
                query = query.Where(o => o.ФИО_читателя != null && o.ФИО_читателя.Contains(n));
            string adr = string.Empty;
            if (tbАдрес != null && tbАдрес.Text != null)
                adr = tbАдрес.Text.Trim();
            if (adr.Length > 0)
                query = query.Where(o => o.Адрес_читателя != null && o.Адрес_читателя.Contains(adr));
            var vseC = query.ToList();
            foreach (var o in vseC)
                читатели.Add(o);
            dgChit.ItemsSource = null;
            dgChit.ItemsSource = читатели;
        }

        private void FilterF()
        {
            формы.Clear();
            var ego = db.Формуляр
                .Where(o => o.Библиотекарь == авторизированный_библиотекарь.ID_Библиотекаря);

            string f = string.Empty;
            if (tbFIO != null && tbFIO.Text != null)
                f = tbFIO.Text.Trim();
            if (f.Length > 0)
                ego = ego.Where(o => o.Читатель != null && o.Читатель.ФИО_читателя.Contains(f));

            string n = string.Empty;
            if (tbName != null && tbName.Text != null)
                n = tbName.Text.Trim();
            if (n.Length > 0)
                ego = ego.Where(o => o.Книга1 != null && o.Книга1.Название_книги.Contains(n));

            if (dpDate != null && dpDate.SelectedDate.HasValue)
            {
                DateTime exact = dpDate.SelectedDate.Value.Date;
                ego = ego.Where(o => o.Дата_приема == exact || o.Дата_сдачи == exact);
            }
            if (dpFrom != null && dpFrom.SelectedDate.HasValue)
            {
                DateTime from = dpFrom.SelectedDate.Value.Date;
                ego = ego.Where(o => o.Дата_приема >= from);
            }
            if (dpTo != null && dpTo.SelectedDate.HasValue)
            {
                DateTime to = dpTo.SelectedDate.Value.Date;
                ego = ego.Where(o => o.Дата_приема <= to);
            }

            bool sortAsc = (rbAsc != null && rbAsc.IsChecked == true);
            bool sortDesc = (rbDesc != null && rbDesc.IsChecked == true);
            if (sortAsc)
                ego = ego.OrderBy(o => o.Дата_приема);
            else if (sortDesc)
                ego = ego.OrderByDescending(o => o.Дата_приема);
            else
                ego = ego.OrderByDescending(o => o.Дата_приема); // по умолчанию свежие сверху

            var vse = ego.ToList();
            foreach (var o in vse)
            {
                var vm = new Форма
                {
                    ID = o.Читатель.ID_Формуляра,
                    Кто = o.Читатель != null ? o.Читатель.ФИО_читателя : "—",
                    Приняли = o.Дата_приема,
                    Сдали = o.Дата_сдачи,
                    Что = o.Книга1 != null ? o.Книга1.Название_книги : "—"
                };
                формы.Add(vm);
            }
            lvForm.ItemsSource = null;
            lvForm.ItemsSource = формы;
        }

        private void Find(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button.Name == "FindB")
                FilterB();
            if (button.Name == "FindC")
                FilterC();
        }

        private void Reset(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button.Name == "ResetB")
            {
                tbНазвание.Text = string.Empty;
                tbАвтор.Text = string.Empty;
                tbЖанр.Text = string.Empty;
                FilterB();
            }
            if (button.Name == "ResetC")
            {
                tbФИО.Text = string.Empty;
                tbАдрес.Text = string.Empty;
                FilterC();
            }
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button.Name == "EditB")
            {
                var a = dgBook.SelectedItem as КнигаM;
                if (a != null)
                {
                    var b = db.Книга.FirstOrDefault(o => o.ISBN == a.ISBN);
                    EditBook w = new EditBook(b);
                    w.ShowDialog();
                    FilterB();
                }
            }
            if (button.Name == "EditC")
            {
                var a = dgChit.SelectedItem as Читатель;
                if (a != null)
                {
                    EditChit w = new EditChit(a);
                    w.ShowDialog();
                    FilterC();
                }
            }
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button.Name == "DeleteB")
            {
                var a = dgBook.SelectedItem as КнигаM;
                MessageBoxResult result = MessageBox.Show("Вы точно хотите удалить данную книгу?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    var b = db.Книга.FirstOrDefault(o => o.ISBN == a.ISBN);
                    if (b == null)
                    {
                        MessageBox.Show("Выберите книгу!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    db.Книга.Remove(b);
                    db.SaveChanges();
                    MessageBox.Show("Книга успешно удалена.");
                    FilterB();
                }
            }
            if (button.Name == "DeleteC")
            {
                var a = dgChit.SelectedItem as Читатель;
                if (a == null)
                {
                    MessageBox.Show("Выберите читателя!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                MessageBoxResult result = MessageBox.Show("Вы точно хотите удалить данного читателя?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    db.Читатель.Remove(a);
                    db.SaveChanges();
                    MessageBox.Show("Читатель успешно удален.");
                    FilterC();
                }
            }
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button.Name == "AddB")
            {
                Книга a = null;
                EditBook w = new EditBook(a);
                w.ShowDialog();
                FilterB();
            }
            if (button.Name == "AddC")
            {
                Читатель a = null;
                EditChit w = new EditChit(a);
                w.ShowDialog();
                FilterC();
            }
        }

        private void SelectP(object sender, SelectionChangedEventArgs e)
        {
            var name = cbPist.SelectedItem as Писатель;
            if (name == null) return;
            var id = name.ID_Автора;
            var bookHistory = db.Книга.Where(b => b.Автор == id).ToList();
            var bookHis = bookHistory.Select(b => b.ISBN).ToList();
            var history = db.Книга
                .Where(bs => bookHis.Contains(bs.ISBN))
                .ToList();
            dgPist.ItemsSource = history;
            tbCount.Text = $"Всего книг у автора: " + history.Count();
        }

        private void BtnFilter(object sender, RoutedEventArgs e)
        {
            FilterF();
        }

        private void BtnReset(Object sender, RoutedEventArgs e)
        {
            tbFIO.Text = string.Empty;
            tbName.Text = string.Empty;
            dpDate.SelectedDate = null;
            dpFrom.SelectedDate = null;
            dpTo.SelectedDate = null;
            rbAsc.IsChecked = false;
            rbDesc.IsChecked = false;
            FilterF();
        }

        private void AddLV(object sender, RoutedEventArgs e)
        {
            // Передаём null (новая запись) и ID текущего библиотекаря
            EditForm w = new EditForm(null, авторизированный_библиотекарь.ID_Библиотекаря);
            w.Owner = this;
            if (w.ShowDialog() == true)
            {
                FilterF(); // обновляем список
            }
        }

        private void EditLV(object sender, RoutedEventArgs e)
        {
            var sel = lvForm.SelectedItem as Форма;
            if (sel == null)
            {
                MessageBox.Show("Выберите запись!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Находим оригинальную запись в БД по ФИО читателя и названию книги + дате
            var formEntity = db.Формуляр.FirstOrDefault(o =>
                o.Читатель != null && o.Читатель.ФИО_читателя == sel.Кто &&
                o.Книга1 != null && o.Книга1.Название_книги == sel.Что &&
                o.Дата_приема == sel.Приняли);

            if (formEntity == null)
            {
                MessageBox.Show("Запись не найдена в базе!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            EditForm w = new EditForm(formEntity, авторизированный_библиотекарь.ID_Библиотекаря);
            w.Owner = this;
            if (w.ShowDialog() == true)
            {
                FilterF();
            }
        }

        private void DeleteLV(Object sender, RoutedEventArgs e)
        {
            var sel = lvForm.SelectedItem as Форма;
            if (sel == null)
            {
                MessageBox.Show("Выберите запись!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить запись о выдаче книги \"{sel.Что}\" читателю {sel.Кто}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning)
                != MessageBoxResult.Yes) return;

            var formEntity = db.Формуляр.FirstOrDefault(o =>
                o.Читатель != null && o.Читатель.ФИО_читателя == sel.Кто &&
                o.Книга1 != null && o.Книга1.Название_книги == sel.Что &&
                o.Дата_приема == sel.Приняли);

            if (formEntity != null)
            {
                // Возвращаем книге наличие
                var book = db.Книга.FirstOrDefault(b => b.ISBN == formEntity.Книга);
                if (book != null) book.Наличие = true;

                db.Формуляр.Remove(formEntity);
                db.SaveChanges();
                FilterF();
            }
        }

        void MouseRB(object sender, MouseEventArgs e)
        {
            if (sender is ListViewItem item)
            {
                item.IsSelected = true;
                e.Handled = true;
            }
        }
    }
}
