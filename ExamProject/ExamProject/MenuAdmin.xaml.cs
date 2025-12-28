using ExamProject.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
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
using System.Xml.Linq;

namespace ExamProject
{
    /// <summary>
    /// Interaction logic for MenuAdmin.xaml
    /// </summary>
    public partial class MenuAdmin : Window
    {
        public MenuAdmin()
        {
            InitializeComponent();
            LoadData();
            Loadquizset();
        }

        private void Loadquizset()
        {
            try
            {
                var listquiz = context.QuizSets.ToList();
                foreach (var quiz in listquiz)
                {
                    Button btn = new Button();
                    btn.Content = quiz.Name;
                    btn.Margin = new Thickness(10);
                    btn.Tag = quiz;
                    btn.FontSize = 20;
                    btn.Click += Button_Click;
                    ButtonPanel.Children.Add(btn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi lấy dữ liệu: " + ex.Message);
            }
        }

        ExamA1dbContext context = new ExamA1dbContext();
        List<string> registeredNames = new List<string>();

        private void LoadData()
        {
            var loggedInUser = Application.Current.Properties["LoggedInUser"] as Account;

            if (loggedInUser != null)
            {
                // Sử dụng thông tin người dùng đã đăng nhập
                string username = loggedInUser.Username;
                txtuser.Content = username;
                // Thực hiện các hành động khác với thông tin người dùng

            }
            var dataquizset = context.Questions
                                .Select(p => new
                                {
                                    IDquestion = p.Id,
                                    idquizset = p.QuizSetId,
                                    Namequizset = p.QuizSet.Name,
                                    question = p.Text,
                                    answercorrect = p.AnswerCorrect.ToString(),
                                })
                                .Where(w => w.idquizset == 1)
                                .ToList();
            dgquestion.ItemsSource = dataquizset;
            

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            var quiz = clickedButton.Tag as QuizSet;
            if (quiz != null)
            {
                var dataquizset = context.Questions
                                .Select(p => new
                                {
                                    IDquestion = p.Id,
                                    idquizset = p.QuizSetId,
                                    Namequizset = p.QuizSet.Name,
                                    question = p.Text,
                                    answercorrect = p.AnswerCorrect.ToString(),
                                })
                                .Where(w => w.idquizset == quiz.Id)
                                .ToList();
                dgquestion.ItemsSource = dataquizset;

            }
        }

        private void ResetForm()
        {
            
        }

        private void dgquestion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            foreach (var name in registeredNames)
            {
                try
                {
                    boxPanel.UnregisterName(name);

                    TextBox textBoxToRemove = boxPanel.FindName(name) as TextBox;
                    if (textBoxToRemove != null)
                    {
                        boxPanel.Children.Remove(textBoxToRemove);
                    }
                }
                catch (Exception ex)
                {
                }
            }

            // Xóa danh sách các tên đã đăng ký
            registeredNames.Clear();
            if (dgquestion.SelectedItem == null)
            {
                return;
            }

            boxPanel.Children.Clear();

            var selectditem = dgquestion.SelectedItem as dynamic;

            txtidquestion.Text = selectditem.IDquestion.ToString();
            txtquestion.Text = selectditem.question.ToString();
            txtcorrect.Text = selectditem.answercorrect.ToString();

            int id = int.Parse(txtidquestion.Text);
            var dataanswer = context.Answers.Where(a => a.QuestionId == id).ToList();
            int index = 1;
            foreach (var quiz in dataanswer)
            {
                TextBlock t = new TextBlock();
                t.Text =quiz.Id.ToString();
                t.Visibility = Visibility.Collapsed;
                boxPanel.Children.Add(t);
                TextBox textBox = new TextBox();
                textBox.Text = quiz.Text;
                //textBox.Width = 300;
                textBox.Margin = new Thickness(10);
                textBox.Tag = quiz;
                textBox.FontSize = 10;
                textBox.Name = "TextBox_" + index;
                boxPanel.Children.Add(textBox);
                boxPanel.RegisterName(textBox.Name, textBox);

                registeredNames.Add(textBox.Name);
                index++;
            }
            index = 1;

        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            Addquestion openform = new Addquestion();
            openform.Show();
            this.Close();
        }

        private void update_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Question p = context.Questions.SingleOrDefault(p => p.Id == Convert.ToInt32(txtidquestion.Text));
                if (p != null)
                {

                    p.Text = txtquestion.Text;
                    p.AnswerCorrect = txtcorrect.Text;
                    context.SaveChanges();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy câu hỏi!", "Thông báo");
                }
                int index = 1;
                var data = context.Answers.Where(p => p.QuestionId == Convert.ToInt32(txtidquestion.Text)).ToList();
                foreach (var answer in data)
                {
                    Answer a = context.Answers.SingleOrDefault(a => a.Id == answer.Id);
                    if (a != null)
                    {
                        String nametext = "TextBox_" + index;
                        TextBox myTextBox = boxPanel.FindName(nametext) as TextBox;
                        String text = myTextBox.Text;
                        a.Text = text;
                        context.SaveChanges();
                    }
                    index++;
                }
                if (context.SaveChanges() > 0)
                {
                    MessageBox.Show("Sửa câu hỏi thất bại", "Thông báo");
                    LoadData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Sửa câu hỏi thành công!", "Thông báo");
                    LoadData();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Sửa câu hỏi thất bại:  " + ex);

            }

        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {

            Question p = context.Questions.SingleOrDefault(p => p.Id == Convert.ToInt32(txtidquestion.Text));
            if (p != null)
            {
                var data = context.Answers.Where(p => p.QuestionId == Convert.ToInt32(txtidquestion.Text)).ToList();
                foreach(var answer in data)
                {
                    context.Answers.Remove(answer);
                    context.SaveChanges();
                }
                context.Questions.Remove(p);
                context.SaveChanges();
                LoadData();
            }
            else
            {
                MessageBox.Show("Không xóa được câu hỏi!", "Thông báo");
            }

        }

        private void logout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow form = new MainWindow();
            form.Show();
            this.Close();
        }

        private void addquiset_Click(object sender, RoutedEventArgs e)
        {
            AddQuizset form = new AddQuizset();
            form.Show();
            this.Close();
        }
    }
}
