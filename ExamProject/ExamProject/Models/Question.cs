using System;
using System.Collections.Generic;

namespace ExamProject.Models;

public partial class Question
{
    public int Id { get; set; }

    public int QuizSetId { get; set; }

    public string Text { get; set; } = null!;

    public string AnswerCorrect { get; set; } = null!;

    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();

    public virtual QuizSet QuizSet { get; set; } = null!;
}
