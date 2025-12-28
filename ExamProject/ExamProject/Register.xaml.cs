using ExamProject.Models;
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
using System.Windows.Shapes;

namespace ExamProject
{
    /// <summary>
    /// Interaction logic for Register.xaml
    /// </summary>
    public partial class Register : Window
    {
        public Register()
        {
            InitializeComponent();
        }
        private void GoToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow Login = new MainWindow();
            Login.Show();
            this.Close(); // Đóng màn hình đăng nhập nếu muốn
        }
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string user = txtuser.Text;
            string password = txtpass.Text;
            string phone = txtphone.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin", "Thông báo", MessageBoxButton.OK);
                return;
            }

            try
            {
                using (var context = new ExamA1dbContext())
                {
                    Account newAccount = new Account()
                    {
                        Username = user,
                        Password = password,
                        Phone = phone,
                        CreateAt = DateOnly.FromDateTime(DateTime.Now)
                    };

                    context.Accounts.Add(newAccount);
                    context.SaveChanges();

                    MainWindow form2 = new MainWindow();
                    form2.Show();
                    this.Hide();

                    MessageBox.Show("Đăng ký thành công", "Thông báo", MessageBoxButton.OK);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Thông báo", MessageBoxButton.OK);
            }
        }
    }
}
