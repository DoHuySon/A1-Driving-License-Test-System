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

namespace ExamProject
{
    /// <summary>
    /// Interaction logic for AddQuizset.xaml
    /// </summary>
    public partial class AddQuizset : Window
    {
        public AddQuizset()
        {
            InitializeComponent();
        }

        

        ExamA1dbContext conn = new ExamA1dbContext();
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            if (!namequizset.Text.IsNullOrEmpty())
            {
                QuizSet q = new QuizSet()
                {
                    Name = namequizset.Text,
                };
                conn.QuizSets.Add(q);
                conn.SaveChanges();
                Addquestion form = new Addquestion(q);
                form.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Nhập đầy đủ thông tin","Thông báo");
            }
            
        }
    }
}
