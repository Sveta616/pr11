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

namespace Pract8.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public Doctor newDoc = new Doctor();
        public RegPage()
        {
            InitializeComponent();
            DataContext = newDoc;
        }

        private void RegisterBut_Click(object sender, RoutedEventArgs e)
        {

            if (PasswordTextBox.Password != ConfirmPasswordTextBox.Password)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            if (string.IsNullOrEmpty(newDoc.LastName) || string.IsNullOrEmpty(newDoc.Name) ||
                string.IsNullOrEmpty(newDoc.Specialisation) || string.IsNullOrEmpty(PasswordTextBox.Password))
            {
                MessageBox.Show("Заполните все обязательные поля");
                return;
            }

            newDoc.Password = PasswordTextBox.Password;
            newDoc.Id = newDoc.DoctorID();
            newDoc.SaveToFile();

            MessageBox.Show($"Врач зарегистрирован под ID: {newDoc.Id}");
        }

        private void BackBut_Click(object sender, RoutedEventArgs e)
        {

            NavigationService.GoBack();
        }
    }
}
