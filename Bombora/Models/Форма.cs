using System;

namespace Bombora.Models
{
    public class Форма
    {
        public int ID { get; set; }
        public string Кто { get; set; }
        public DateTime Приняли { get; set; }
        public DateTime Сдали { get; set; }
        public string Что { get; set; }
    }
}
