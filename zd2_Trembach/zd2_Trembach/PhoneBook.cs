using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_Trembach
{
    // Класс для управления телефонной книгой
    public class PhoneBook
    {
        private List<Contact> _contacts;

        public PhoneBook()
        {
            _contacts = new List<Contact>();
        }

        public static bool IsValidPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            string cleaned = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            if (cleaned.StartsWith("+7") && cleaned.Length == 12)
            {
                string digits = cleaned.Substring(2);
                return digits.All(char.IsDigit);
            }

            if (cleaned.StartsWith("8") && cleaned.Length == 11)
            {
                return cleaned.All(char.IsDigit);
            }

            if (cleaned.StartsWith("7") && cleaned.Length == 11)
            {
                return cleaned.All(char.IsDigit);
            }

            return false;
        }

        public static string NormalizePhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return phone;

            string cleaned = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            if (cleaned.StartsWith("8") && cleaned.Length == 11)
            {
                return "+7" + cleaned.Substring(1);
            }

            if (cleaned.StartsWith("7") && cleaned.Length == 11)
            {
                return "+7" + cleaned.Substring(1);
            }

            if (cleaned.StartsWith("+7") && cleaned.Length == 12)
            {
                return cleaned;
            }

            return phone;
        }

        public List<Contact> GetAllContacts()
        {
            return _contacts.ToList();
        }

        public List<Contact> GetContactsList()
        {
            return _contacts;
        }

        public List<Contact> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Contact>();

            return _contacts
                .Where(c => c.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        public Contact SearchByExactName(string exactName)
        {
            return _contacts
                .FirstOrDefault(c => c.Name.Equals(exactName, StringComparison.OrdinalIgnoreCase));
        }

        // ПЕРЕГРУЗКА 1
        public bool AddContact(Contact contact)
        {
            if (contact == null)
                throw new ArgumentNullException(nameof(contact));

            if (_contacts.Any(c => c.Name.Equals(contact.Name, StringComparison.OrdinalIgnoreCase)))
                return false;

            if (_contacts.Any(c => c.Phone.Equals(contact.Phone, StringComparison.OrdinalIgnoreCase)))
                return false;

            _contacts.Add(contact);
            return true;
        }

        // ПЕРЕГРУЗКА 2
        public bool AddContact(string name, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым");

            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Телефон не может быть пустым");

            if (!IsValidPhoneNumber(phone))
                throw new ArgumentException("Неверный формат номера");

            string normalizedPhone = NormalizePhoneNumber(phone);
            return AddContact(new Contact(name.Trim(), normalizedPhone));
        }

        // ПЕРЕГРУЗКА 1
        public bool RemoveContact(Contact contact)
        {
            if (contact == null)
                return false;

            return _contacts.Remove(contact);
        }

        // ПЕРЕГРУЗКА 2
        public bool RemoveContact(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var contact = SearchByExactName(name);
            if (contact != null)
                return _contacts.Remove(contact);

            return false;
        }


        public bool UpdateContact(string oldName, Contact newContact)
        {
            if (string.IsNullOrWhiteSpace(oldName))
                return false;

            if (newContact == null)
                return false;

            var existingContact = SearchByExactName(oldName);
            if (existingContact == null)
                return false;

            existingContact.Name = newContact.Name;
            existingContact.Phone = newContact.Phone;
            return true;
        }

        public int Count => _contacts.Count;

        public void Clear()
        {
            _contacts.Clear();
        }

    }
}
