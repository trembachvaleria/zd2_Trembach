using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_Trembach
{
    public class Contact
    {
        // Имя контакта
        public string Name { get; set; }

        // Номер телефона контакта
        public string Phone { get; set; }

        // Конструктор по умолчанию
        public Contact()
        {
            Name = string.Empty;
            Phone = string.Empty;
        }

        // Конструктор с параметрами
        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        // Переопределение метода ToString для отображения контакта
        public override string ToString()
        {
            return $"{Name} - {Phone}";
        }
    }
}
