using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Bombora.Models;

namespace Bombora.Views
{
    public partial class Chitatel : Window
    {
        private Читатель авторизированный_читатель;
        private user25Entities db;
        private List<КнигаM> книги;

        public Chitatel(Читатель читатель, user25Entities b)
        {
            InitializeComponent();
            db = b;
            книги = new List<КнигаM>();
            dgKatl.ItemsSource = книги;
            Filter();
            авторизированный_читатель = читатель;
            DataContext = авторизированный_читатель;
            dgChit.ItemsSource = db.Формуляр.Where(o => o.Формуляр1 == авторизированный_читатель.ID_Формуляра).ToList();
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            MainWindow v = new MainWindow();
            v.Show();
            this.Close();
        }

        private void Filter()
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
            var vse = query.ToList();
            foreach (var o in vse)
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
            Update();
        }

        private void Find(object sender, RoutedEventArgs e)
        {
            Filter();
        }

        private void Reset(object sender, RoutedEventArgs e)
        {
            tbНазвание.Text = string.Empty;
            tbАвтор.Text = string.Empty;
            tbЖанр.Text = string.Empty;
            Filter();
        }

        private void Update()
        {
            dgKatl.ItemsSource = null;
            dgKatl.ItemsSource = книги;
        }
    }
}
