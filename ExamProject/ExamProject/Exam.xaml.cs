using ExamProject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// Interaction logic for Exam.xaml
    /// </summary>
    public partial class Exam : Window
    {
        private Dictionary<int, string> answers = new Dictionary<int, string>();
        public Exam(QuizSet quiz)
        {
            InitializeComponent();
            txtquizset.Content = quiz.Id;
            txtnamequizset.Content = quiz.Name;
            LoadData(quiz);
        }

        ExamA1dbContext conn = new ExamA1dbContext();
        private void LoadData(QuizSet quiz)
        {
            var data = conn.Questions.Where(p => p.QuizSetId == quiz.Id).ToList();
            int i = 0;

            //foreach (var question in data)
            //{
            //    i++;
            //    TextBlock questionText = new TextBlock
            //    {
            //        Text = i +".  " + question.Text,
            //        Margin = new Thickness(15,10,10,10)
            //    };
            //    questionsp.Children.Add(questionText);
            //    var data2 = conn.Answers.Where(a => a.QuestionId == question.Id).ToList();
            //    foreach (var answer in data2)
            //    {
            //        RadioButton answerRadioButton = new RadioButton
            //        {
            //            Content = answer.Text,
            //            GroupName = $"Question{question.Id}",
            //            Margin = new Thickness(50,6,10,10)
            //        };
            //        answerRadioButton.Checked += (sender, e) => Answer_Checked(sender, e, question.Id);
            //        questionsp.Children.Add(answerRadioButton);
            //    }
            //}

            Random rnd = new Random();
            var shuffledQuestions = data.OrderBy(q => rnd.Next()).ToList();

            foreach (var question in shuffledQuestions)
            {
                i++;
                TextBlock questionText = new TextBlock
                {
                    Text = i + ".  " + question.Text,
                    Margin = new Thickness(15, 10, 10, 10)
                };
                questionsp.Children.Add(questionText);

                var data2 = conn.Answers.Where(a => a.QuestionId == question.Id).ToList();
                var shuffledAnswers = data2.OrderBy(a => rnd.Next()).ToList();

                foreach (var answer in shuffledAnswers)
                {
                    RadioButton answerRadioButton = new RadioButton
                    {
                        Content = answer.Text,
                        GroupName = $"Question{question.Id}",
                        Margin = new Thickness(50, 6, 10, 10)
                    };
                    answerRadioButton.Checked += (sender, e) => Answer_Checked(sender, e, question.Id);
                    questionsp.Children.Add(answerRadioButton);
                }
            }


            Button submitButton = new Button
            {
                Content = "Submit",
                Margin = new Thickness(10)
            };
            submitButton.Click += SubmitButton_Click;
            questionsp.Children.Add(submitButton);
        }
        private void Answer_Checked(object sender, RoutedEventArgs e, int questionId)
        {
            RadioButton selectedRadioButton = sender as RadioButton;
            if (selectedRadioButton != null)
            {
                answers[questionId] = selectedRadioButton.Content.ToString();
            }
        }
        private bool shouldShowWarning = true;
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            int count = 0;
            foreach (var answer in answers)
            {
                Question data = conn.Questions.FirstOrDefault(p => p.Id.Equals(answer.Key));
                //MessageBox.Show(data.Answers.ToString());
                if (data.AnswerCorrect.Equals(answer.Value))
                {
                    count++;
                }
            }
            var loggedInUser = Application.Current.Properties["LoggedInUser"] as Account;
            Score c = new Score()
            {
                QuizSetId = (int)txtquizset.Content,
                UserId = loggedInUser.Id,
                Score1 = count,
                DateCompleted = DateTime.Now,
            };
            conn.Scores.Add(c);
            if (conn.SaveChanges() > 0)
            {
                shouldShowWarning = false;
                string scorepoint = "Điểm của bạn là: " + count.ToString();
                MessageBox.Show(scorepoint, "Thông báo");
                Menu form = new Menu();
                form.Show();
                this.Close();
            }
            else
            {
                shouldShowWarning = false;
                MessageBox.Show("Quá trình làm bài xảy ra lỗi", "Thông báo");
                Menu form = new Menu();
                form.Show();
                this.Close();
            }        
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (shouldShowWarning)
            {
                MessageBoxResult result = MessageBox.Show("Bài làm chưa hoàn thành\n" +
                    "Thoát sẽ không tính điểm bài làm", "Xác nhận thoát", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true; // Hủy sự kiện đóng cửa sổ
                }
            }
        }

    }
}
