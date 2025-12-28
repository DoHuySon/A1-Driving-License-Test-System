using System;
using System.Collections.Generic;

namespace ExamProject.Models;

public partial class Score
{
    public int Id { get; set; }

    public int QuizSetId { get; set; }

    public int UserId { get; set; }

    public int Score1 { get; set; }

    public DateTime DateCompleted { get; set; }

    public virtual QuizSet QuizSet { get; set; } = null!;

    public virtual Account User { get; set; } = null!;
}
