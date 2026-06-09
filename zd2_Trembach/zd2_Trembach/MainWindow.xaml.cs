using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using Microsoft.Win32;
using Microsoft.VisualBasic;
using System.Windows.Controls;

namespace zd2_Trembach
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PhoneBook _phoneBook;
        private Contact _selectedContact;

        public MainWindow()
        {
            InitializeComponent();
            _phoneBook = new PhoneBook();
            ContactsListBox.SelectionChanged += ContactsListBox_SelectionChanged;
            TryAutoLoadContactsFile();

            UpdateContactList();

        }
        private void ContactsListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ContactsListBox.SelectedItem != null)
            {
                string selectedStr = ContactsListBox.SelectedItem.ToString();

                System.Diagnostics.Debug.WriteLine($"Выбрано: '{selectedStr}'");

                int separatorIndex = selectedStr.IndexOf(" - ");
                if (separatorIndex > 0)
                {
                    string name = selectedStr.Substring(0, separatorIndex).Trim();

                    System.Diagnostics.Debug.WriteLine($"Имя для поиска: '{name}'");

                    _selectedContact = _phoneBook.SearchByExactName(name);

                    if (_selectedContact != null)
                        System.Diagnostics.Debug.WriteLine($"Контакт найден: {_selectedContact.Name}");
                    else
                        System.Diagnostics.Debug.WriteLine($"Контакт НЕ НАЙДЕН");
                }
                else
                {
                    _selectedContact = null;
                }
            }
            else
            {
                _selectedContact = null;
            }
        }

        // Автоматическая загрузка файла контактов из папки с проектом
        private void TryAutoLoadContactsFile()
        {
            try
            {
                string[] possiblePaths = new string[]
                {
                    System.IO.Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "contacts1.csv")
                };

                string loadedFilePath = null;

                foreach (string path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        loadedFilePath = path;
                        break;
                    }
                }

                if (loadedFilePath != null)
                {
                    PhoneBookLoader.Load(_phoneBook, loadedFilePath);
                }
                else
                {
                    StatusTextBlock.Text = "Файл contacts.csv не найден. Создайте новый или загрузите вручную.";
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Ошибка автозагрузки: {ex.Message}";
            }
        }

        // Обновление списка контактов
        private void UpdateContactList()
        {
            ContactsListBox.Items.Clear();
            foreach (var contact in _phoneBook.GetAllContacts())
            {
                ContactsListBox.Items.Add(contact.ToString());
            }
            CountTextBlock.Text = $"Контактов: {_phoneBook.Count}";
        }

        // Показать сообщение
        private void ShowMessage(string message, bool isError = false)
        {
            StatusTextBlock.Text = message;
            MessageBox.Show(message, isError ? "Ошибка" : "Информация",
                MessageBoxButton.OK, isError ? MessageBoxImage.Error : MessageBoxImage.Information);
        }

        // Загрузка из файла (меню)
        private void LoadFromFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Title = "Выберите CSV файл с контактами",
                    Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                    DefaultExt = ".csv"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    PhoneBookLoader.Load(_phoneBook, openFileDialog.FileName);
                    UpdateContactList();
                    ShowMessage($"Загружено {_phoneBook.Count} контактов из {System.IO.Path.GetFileName(openFileDialog.FileName)}");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка загрузки: {ex.Message}", true);
            }
        }

        // Сохранение в файл (меню)
        private void SaveToFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Title = "Сохранить телефонную книгу",
                    Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                    DefaultExt = ".csv",
                    FileName = "contacts.csv"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    PhoneBookLoader.Save(_phoneBook, saveFileDialog.FileName);
                    ShowMessage($"Сохранено {_phoneBook.Count} контактов в {System.IO.Path.GetFileName(saveFileDialog.FileName)}");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка сохранения: {ex.Message}", true);
            }
        }

        //ДОБАВЛЕНИЕ КОНТАКТА

        // Способ 1: Добавление контакта через объект Contact (перегрузка AddContact)
        private void AddContactUsingObject(string name, string phone)
        {
            Contact newContact = new Contact(name, phone);

            if (_phoneBook.AddContact(newContact))
            {
                UpdateContactList();
                ShowMessage($"Контакт '{name}' добавлен");
            }
            else
            {
                ShowMessage($"Контакт с именем '{name}' уже существует", true);
            }
        }

        // Способ 2: Добавление контакта через строковые параметры (перегрузка AddContact)
        private void AddContactUsingStrings(string name, string phone)
        {
            if (_phoneBook.AddContact(name, phone))
            {
                UpdateContactList();
                ShowMessage($"Контакт '{name}' добавлен");
            }
            else
            {
                ShowMessage($"Контакт с именем '{name}' уже существует", true);
            }
        }

        // Добавление контакта (использует перегрузку через строки)
        private void AddContact_Click(object sender, RoutedEventArgs e)
        {
            string name = NewNameTextBox.Text.Trim();
            string phone = NewPhoneTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Введите имя контакта", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                ShowMessage("Введите номер телефона", true);
                return;
            }

            if (!PhoneBook.IsValidPhoneNumber(phone))
            {
                ShowMessage("Неверный формат номера!\n\n" +
                    "Требования к номеру:\n" +
                    "11 цифр\n" +
                    "Начинается с +7\n" +
                    "Только цифры\n\n" +
                    "Примеры правильных номеров:\n" +
                    "+79123456789\n" +
                    "89123456789\n" +
                    "79123456789", true);
                return;
            }

            try
            {
                string normPhone = PhoneBook.NormalizePhoneNumber(phone);
                var existingPhone = _phoneBook.GetAllContacts().FirstOrDefault(c => c.Phone == normPhone);
                if (existingPhone != null)
                {
                    ShowMessage($"Контакт с номером '{phone}' уже существует", true);
                    return;
                }
                AddContactUsingStrings(name, phone);

                NewNameTextBox.Clear();
                NewPhoneTextBox.Clear();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, true);
            }
        }

        // Демонстрация добавления через объект Contact
        private void AddContactViaObject_Click(object sender, RoutedEventArgs e)
        {
            string name = NewNameTextBox.Text.Trim();
            string phone = NewPhoneTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Введите имя контакта", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                ShowMessage("Введите номер телефона", true);
                return;
            }

            if (!PhoneBook.IsValidPhoneNumber(phone))
            {
                ShowMessage("Неверный формат номера!\n\n" +
                    "Требования к номеру:\n" +
                    "11 цифр\n" +
                    "Начинается с +7\n" +
                    "Только цифры\n\n" +
                    "Примеры правильных номеров:\n" +
                    "+79123456789\n" +
                    "89123456789\n" +
                    "79123456789", true);
                return;
            }

            try
            {
                string normalizedPhone = PhoneBook.NormalizePhoneNumber(phone);
                AddContactUsingObject(name, normalizedPhone);

                NewNameTextBox.Clear();
                NewPhoneTextBox.Clear();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, true);
            }
        }

        //УДАЛЕНИЕ КОНТАКТА

        // Удаление выбранного контакта (использует перегрузку через имя)
        private void RemoveContact_Click(object sender, RoutedEventArgs e)
        {

            if (_selectedContact == null)
            {
                ShowMessage("Выберите контакт для удаления", true);
                return;
            }

            string name = _selectedContact.Name;

            var result = MessageBox.Show($"Удалить контакт '{name}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                
                if (_phoneBook.RemoveContact(name))
                {
                    UpdateContactList();
                    _selectedContact = null;
                    ShowMessage($"Контакт '{name}' удален");
                }
                else
                {
                    ShowMessage("Не удалось удалить контакт", true);
                }
            }
        }

        // Удаления через объект 
        private void RemoveContactViaObject_Click(object sender, RoutedEventArgs e)
        {
            if (ContactsListBox.SelectedItem == null)
            {
                ShowMessage("Выберите контакт для удаления", true);
                return;
            }

            string selectedStr = ContactsListBox.SelectedItem.ToString();
            string name = selectedStr.Split(new[] { " - " }, StringSplitOptions.None)[0];
            Contact contactToRemove = _phoneBook.SearchByExactName(name);

            if (contactToRemove == null)
            {
                ShowMessage($"Контакт '{name}' не найден", true);
                return;
            }

            var result = MessageBox.Show($"Удалить контакт '{name}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_phoneBook.RemoveContact(contactToRemove)) 
                {
                    UpdateContactList();
                    ShowMessage($"Контакт '{name}' удален");
                }
                else
                {
                    ShowMessage("Не удалось удалить контакт", true);
                }
            }
        }


        // Обновление выбранного контакта
        private void UpdateContact_Click(object sender, RoutedEventArgs e)
        {
            if (ContactsListBox.SelectedItem == null)
            {
                ShowMessage("Пожалуйста, выберите контакт для обновления", true);
                return;
            }

            var selectedContactStr = ContactsListBox.SelectedItem.ToString();
            var oldName = selectedContactStr.Split('-')[0].Trim();
            var oldPhone = selectedContactStr.Split('-')[1].Trim();

            string newName = NewNameTextBox.Text.Trim();
            string newPhone = NewPhoneTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
                newName = oldName;

            if (string.IsNullOrWhiteSpace(newPhone))
                newPhone = oldPhone;
            else
            {
                if (!PhoneBook.IsValidPhoneNumber(newPhone))
                {
                    ShowMessage("Неверный формат номера!\n\n" +
                        "Требования к номеру:\n" +
                        "11 цифр\n" +
                        "Начинается с +7\n" +
                        "Только цифры\n\n" +
                        "Примеры правильных номеров:\n" +
                        "+79123456789\n" +
                        "89123456789\n" +
                        "79123456789", true);
                    return;
                }
            }

            if (_phoneBook.UpdateContact(oldName, new Contact(newName, PhoneBook.NormalizePhoneNumber(newPhone))))
            {
                UpdateContactList();
                NewNameTextBox.Clear();
                NewPhoneTextBox.Clear();
                ShowMessage($"Контакт обновлен: {oldName} -> {newName}");
            }
            else
            {
                ShowMessage("Не удалось обновить контакт", true);
            }
        }

        // Поиск по имени
        private void SearchByName_Click(object sender, RoutedEventArgs e)
        {
            var searchText = SearchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                ShowAllContacts_Click(sender, e);
                return;
            }

            var results = _phoneBook.SearchByName(searchText);

            ContactsListBox.Items.Clear();
            foreach (var contact in results)
            {
                ContactsListBox.Items.Add(contact.ToString());
            }

            if (results.Any())
            {
                StatusTextBlock.Text = $"Найдено {results.Count} контактов по запросу '{searchText}'";
            }
            else
            {
                StatusTextBlock.Text = $"Контакты по запросу '{searchText}' не найдены";
                ShowMessage($"Контакты по запросу '{searchText}' не найдены");
            }
        }

        // Показать все контакты
        private void ShowAllContacts_Click(object sender, RoutedEventArgs e)
        {
            UpdateContactList();
            StatusTextBlock.Text = "Показаны все контакты";
            SearchTextBox.Clear();
        }

        
        // Выход из программы
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Сохранить изменения перед выходом?",
                "Выход",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                SaveToFile_Click(sender, e);
                Close();
            }
            else if (result == MessageBoxResult.No)
            {
                Close();
            }
        }

    }
}
