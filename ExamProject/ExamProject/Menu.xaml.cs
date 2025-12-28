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
    /// Interaction logic for Menu.xaml
    /// </summary>
    public partial class Menu : Window
    {
        public Menu()
        {
            InitializeComponent();
            LoadData();
        }

        ExamA1dbContext context = new ExamA1dbContext();

        private void LoadData()
        {
            var loggedInUser = Application.Current.Properties["LoggedInUser"] as Account;

            if (loggedInUser != null)
            {
                // Sử dụng thông tin người dùng đã đăng nhập
                string username = loggedInUser.Username;
                labeluser.Content = username;
                // Thực hiện các hành động khác với thông tin người dùng

            }
            try
            {
                // Lấy danh sách từ database
                var listquiz = context.QuizSets.ToList();
                //MessageBox.Show("Số lượng quiz lấy được: " + listquiz.Count);

                foreach (var quiz in listquiz)
                {
                    Button btn = new Button();
                    btn.Content = quiz.Name; // Hoặc thuộc tính khác của quiz
                    btn.Margin = new Thickness(10);
                    btn.Tag = quiz;
                    btn.FontSize = 20;
                    btn.Click += Button_Click;
                    ButtonPanel.Children.Add(btn);
                }

                //MessageBox.Show("Đã tạo xong các button.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi lấy dữ liệu: " + ex.Message);
            }

            var datascore = context.Scores
                .Select(p => new
                {
                    QuizSetId = p.QuizSetId,
                    QuizSetName = p.QuizSet.Name,
                    score = p.Score1,
                    date = p.DateCompleted,
                    userid = p.UserId
                })
                .Where(a => a.userid.Equals(loggedInUser.Id))
                .ToList();
            dgscore.ItemsSource = datascore;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            var quiz = clickedButton.Tag as QuizSet;
            if (quiz != null)
            {
                var loggedInUser = Application.Current.Properties["LoggedInUser"] as Account;
                string iduser = loggedInUser.Id.ToString();
                var data = context.Scores.Where(p => p.UserId == int.Parse(iduser) && p.QuizSetId == quiz.Id).ToList();
                if (data.Count>1)
                {
                    MessageBox.Show("Bạn chỉ làm được 2 lần");
                    return;
                }
                // Điều hướng sang NewPage và truyền dữ liệu
                //var exam = new Exam(quiz); // Hoặc truyền thuộc tính khác của quiz
                //MenuFrame.NavigationService.Navigate(exam);
                Exam form = new Exam(quiz);
                form.Show();
                this.Close();
            }
        }


        private void GoToLogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow Login = new MainWindow();
            Application.Current.Properties.Clear();
            Login.Show();
            this.Close();
        }
    }
}
