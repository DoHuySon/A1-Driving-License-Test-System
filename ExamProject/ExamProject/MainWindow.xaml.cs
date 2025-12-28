using ExamProject.Models;
using Microsoft.Win32;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ExamProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void GoToRegisterButton_Click(object sender, RoutedEventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Close();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string user = txtuser.Text;
            string password = txtpass.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin", "Thông báo", MessageBoxButton.OK);
                return; // Thêm return để dừng hàm nếu thông tin không đầy đủ
            }

            try
            {
                using (var context = new ExamA1dbContext()) // Đảm bảo context được khởi tạo đúng cách
                {
                    var Account = context.Accounts
                          .Where(u => u.Username == txtuser.Text && u.Password == txtpass.Text)
                          .FirstOrDefault();
                    var listquiz = context.QuizSets.ToList();

                    if (Account != null)
                    {
                        if (Account.Role == 1)
                        {
                            Application.Current.Properties["LoggedInUser"] = Account;
                            MenuAdmin form1 = new MenuAdmin();
                            form1.Show();
                            this.Hide();
                        }
                        else
                        {
                            Application.Current.Properties["LoggedInUser"] = Account;
                            // Đăng nhập thành công
                            // Chuyển sang form tiếp theo (menu form)
                            Menu form2 = new Menu();
                            form2.Show();
                            this.Hide();
                        }
                    }
                    else
                    {
                        // Thông tin đăng nhập không đúng
                        MessageBox.Show("Sai thông tin", "Thông báo", MessageBoxButton.OK);
                    }
                }
            }
            catch (Exception ex) // Bắt exception và in ra để kiểm tra lỗi
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Thông báo", MessageBoxButton.OK);
            }
        }
    }
}