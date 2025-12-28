using System;
using System.Collections.Generic;

namespace ExamProject.Models;

public partial class Account
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public int? Role { get; set; }

    public DateOnly? CreateAt { get; set; }

    public virtual ICollection<Score> Scores { get; set; } = new List<Score>();
}
