namespace Bombora.Models
{
    public class КнигаM
    {
        public string ISBN { get; set; }
        public string Фото_обложки { get; set; }
        public string URL_фото
        {
            get
            {
                if (Фото_обложки == null || Фото_обложки == "")
                    return @"\Images\по умолчанию.jpg";
                else
                    return Фото_обложки;
            }
        }
        public string Название_книги { get; set; }
        public string Автор { get; set; }
        public string Жанр { get; set; }
        public bool Наличие { get; set; }
    }
}
