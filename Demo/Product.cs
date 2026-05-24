
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public class Product
    {
        // Свойства товара (характеристики)
        public int Id { get; set; }           // Номер товара
        public string Articule { get; set; }  // Артикул
        public string Name { get; set; }      // Название
        public string Unit { get; set; }      // Единица измерения (шт, кг, л)
        public string Price { get; set; }     // Цена
        public string Manufacturer { get; set; }  // Производитель
        public string Supplier { get; set; }      // Поставщик
        public string Category { get; set; }      // Категория
        public string DiscontPercent { get; set; } // Скидка (%)
        public int StockQty { get; set; }         // Количество на складе
        public string Description { get; set; }   // Описание
        public string ImagePath { get; set; }     // Путь к картинке
    }
}
