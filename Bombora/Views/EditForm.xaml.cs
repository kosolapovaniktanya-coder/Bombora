using System;
using System.Linq;
using System.Windows;
using Bombora.Models;

namespace Bombora.Views
{
    public partial class EditForm : Window
    {
        private Формуляр selectedForm;   // существующая запись или null (новая)
        private int librarianId;         // ID библиотекаря, который выдаёт

        // Вспомогательные поля для привязки
        public string IdFormText { get; set; }
        public string ReaderFIO { get; set; }
        public string BookTitle { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        // Выбранные через поиск объекты
        private Читатель selectedReader;
        private Книга selectedBook;

        public EditForm(Формуляр form, int librarianId)
        {
            InitializeComponent();
            this.selectedForm = form;
            this.librarianId = librarianId;

            if (selectedForm != null)
            {
                // Редактирование существующей записи
                IdFormText = selectedForm.Формуляр1.ToString();
                DateFrom = selectedForm.Дата_приема;
                DateTo = selectedForm.Дата_сдачи;

                if (selectedForm.Читатель != null)
                {
                    selectedReader = selectedForm.Читатель;
                    ReaderFIO = selectedReader.ФИО_читателя;
                }
                if (selectedForm.Книга1 != null)
                {
                    selectedBook = selectedForm.Книга1;
                    BookTitle = selectedBook.Название_книги;
                }
            }
            else
            {
                // Новая запись
                IdFormText = "новый";
            }

            DataContext = this;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as System.Windows.Controls.Button;
            if (btn == null) return;

            // Передаём db явно!
            var searchWin = new Search(Bibliotekar.db);
            searchWin.SelectionTarget = btn.Tag.ToString();
            searchWin.Owner = this;

            if (searchWin.ShowDialog() == true)
            {
                if (btn.Tag.ToString() == "FindReader")
                {
                    selectedReader = searchWin.SelectedObject as Читатель;
                    if (selectedReader != null)
                    {
                        ReaderFIO = selectedReader.ФИО_читателя;
                    }
                }
                else if (btn.Tag.ToString() == "FindBook")
                {
                    var bookVm = searchWin.SelectedObject as КнигаM;
                    if (bookVm != null)
                    {
                        selectedBook = Bibliotekar.db.Книга
                            .FirstOrDefault(b => b.ISBN == bookVm.ISBN);
                        if (selectedBook != null)
                        {
                            BookTitle = selectedBook.Название_книги;
                        }
                    }
                }
                DataContext = null;
                DataContext = this;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (selectedReader == null)
            {
                MessageBox.Show("Выберите читателя!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!DateFrom.HasValue)
            {
                MessageBox.Show("Укажите дату приёма!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedForm == null)
            {
                // Создание новой записи
                selectedForm = new Формуляр();
                selectedForm.Формуляр1 = selectedReader.ID_Формуляра; // FK на читателя
                selectedForm.Книга = selectedBook.ISBN;               // FK на книгу
                selectedForm.Дата_приема = DateFrom.Value;
                selectedForm.Дата_сдачи = DateTo ?? DateFrom.Value;
                selectedForm.Библиотекарь = librarianId;              // ID текущего библиотекаря

                Bibliotekar.db.Формуляр.Add(selectedForm);
            }
            else
            {
                // Редактирование
                selectedForm.Формуляр1 = selectedReader.ID_Формуляра;
                selectedForm.Книга = selectedBook.ISBN;
                selectedForm.Дата_приема = DateFrom.Value;
                selectedForm.Дата_сдачи = DateTo ?? DateFrom.Value;
                // Библиотекаря обычно не меняем, но можно:
                // selectedForm.Библиотекарь = librarianId;
            }

            // Обновляем наличие книги — помечаем как выданную
            selectedBook.Наличие = false;

            Bibliotekar.db.SaveChanges();
            MessageBox.Show("Запись сохранена!", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            this.DialogResult = true;
            this.Close();
        }
    }
}