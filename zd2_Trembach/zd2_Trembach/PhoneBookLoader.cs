using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace zd2_Trembach
{
    // Статический класс для загрузки и сохранения телефонной книги в CSV файл
    public static class PhoneBookLoader
    {
        // Загрузка записей из CSV-файла в телефонную книгу
        public static void Load(PhoneBook phoneBook, string fileName)
        {
            if (phoneBook == null)
                throw new ArgumentNullException(nameof(phoneBook));

            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Имя файла не может быть пустым", nameof(fileName));

            if (!File.Exists(fileName))
                throw new FileNotFoundException($"Файл {fileName} не найден");

            phoneBook.Clear();

            var lines = File.ReadAllLines(fileName);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(',');
                if (parts.Length >= 2)
                {
                    var name = parts[0].Trim();
                    var phone = parts[1].Trim();

                    if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(phone))
                    {
                        phoneBook.AddContact(name, phone);
                    }
                }
            }
        }

        // Сохранение записей из телефонной книги в CSV-файл
        public static void Save(PhoneBook phoneBook, string fileName)
        {
            if (phoneBook == null)
                throw new ArgumentNullException(nameof(phoneBook));

            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Имя файла не может быть пустым", nameof(fileName));

            var contacts = phoneBook.GetAllContacts();
            var lines = contacts.Select(c => $"{c.Name},{c.Phone}").ToArray();

            File.WriteAllLines(fileName, lines);
        }
    }
}
