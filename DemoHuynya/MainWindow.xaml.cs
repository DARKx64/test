using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using DemoHuynya.EF.Database;

namespace DemoHuynya
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, RoutedEventArgs e)
        {
            var login = tb_login.Text;
            var password = tb_pasword.Password;

            if (String.IsNullOrWhiteSpace(login) || String.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля!","Сообщение",MessageBoxButton.OK,MessageBoxImage.Warning);
            }

            var db = de2026_11Entities.GetContext();

            var user = db.User.Where(u => u.Login == login && u.Password == password);

            if (user is null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            
            if (user != null)
            {
                var wnd56 = new Window67();
                wnd56.Show();
                this.Close();
            }
        }
    }
}
