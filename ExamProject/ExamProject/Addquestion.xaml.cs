using ExamProject.Models;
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
    /// Interaction logic for Addquestion.xaml
    /// </summary>
    public partial class Addquestion : Window
    {
        public Addquestion()
        {
            InitializeComponent();
            LoadData();
        }

        public Addquestion(QuizSet quiz)
        {
            InitializeComponent();
            LoadDataaddquizset(quiz);
        }

        private void LoadDataaddquizset(QuizSet quiz)
        {
            idquizset.Text = quiz.Id.ToString();
            chonde.Visibility = Visibility.Collapsed;
        }

        ExamA1dbContext context = new ExamA1dbContext();
        private void LoadData()
        {
            ButtonPanel.Children.Clear();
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
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            var quiz = clickedButton.Tag as QuizSet;
            if (quiz != null)
            {
                idquizset.Text = quiz.Id.ToString();

            }
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (idquizset.Text.IsNullOrEmpty())
                {
                    MessageBox.Show("Vui lòng chọn đề muốn thêm câu hỏi!", "Thông báo");
                    return;
                }
                if (txtquestion.Text.IsNullOrEmpty() ||
                    txtanswercorrect.Text.IsNullOrEmpty() ||
                    answerA.Text.IsNullOrEmpty() ||
                    answerB.Text.IsNullOrEmpty() ||
                    answerC.Text.IsNullOrEmpty() ||
                    answerD.Text.IsNullOrEmpty())
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                    return ;
                }
                Question p = new Question()
                {
                    QuizSetId = Int32.Parse(idquizset.Text) ,
                    Text = txtquestion.Text,
                    AnswerCorrect = txtanswercorrect.Text,
                };
                context.Questions.Add(p);
                context.SaveChanges();
                Answer a = new Answer()
                {
                    QuestionId = p.Id,
                    Text = answerA.Text,
                };
                context.Answers.Add(a);

                Answer b = new Answer()
                {
                    QuestionId = p.Id,
                    Text = answerB.Text,
                };
                context.Answers.Add(b);

                Answer c = new Answer()
                {
                    QuestionId = p.Id,
                    Text = answerC.Text,
                };
                context.Answers.Add(c);

                Answer d = new Answer()
                {
                    QuestionId = p.Id,
                    Text = answerD.Text,
                };
                context.Answers.Add(d);


                if (context.SaveChanges() > 0)
                {
                    MessageBox.Show("Thêm câu hỏi thành công!", "Thông báo");
                    LoadData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Thông báo", "Thêm câu hỏi thất bại!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Thêm câu hỏi thất bại: " + ex);
            }
        }

        private void ResetForm()
        {
            txtanswercorrect.Text = "";
            txtquestion.Text = "";
            idquizset.Text = "";
            answerA.Text = "";
            answerB.Text = "";
            answerC.Text = "";
            answerD.Text = "";
        }

        private void menu_Click(object sender, RoutedEventArgs e)
        {
            MenuAdmin form = new MenuAdmin();
            form.Show();
            this.Close();
        }
    }
}
