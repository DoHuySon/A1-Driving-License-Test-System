using System;
using System.Collections.Generic;

namespace ExamProject.Models;

public partial class Answer
{
    public int Id { get; set; }

    public int QuestionId { get; set; }

    public string Text { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
