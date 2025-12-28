using System;
using System.Collections.Generic;

namespace ExamProject.Models;

public partial class QuizSet
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<Score> Scores { get; set; } = new List<Score>();
}
