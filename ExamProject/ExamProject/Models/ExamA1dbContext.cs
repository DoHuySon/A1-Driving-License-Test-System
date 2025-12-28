using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ExamProject.Models;

public partial class ExamA1dbContext : DbContext
{
    public ExamA1dbContext()
    {
    }

    public ExamA1dbContext(DbContextOptions<ExamA1dbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Answer> Answers { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuizSet> QuizSets { get; set; }

    public virtual DbSet<Score> Scores { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server=LAPTOP-DR4TE82V\\SQLEXPRESS; database = ExamA1DB;uid=sa;pwd=123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Account__3214EC070CB51D36");

            entity.ToTable("Account");

            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(100);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Answer__3214EC07DEF930F5");

            entity.ToTable("Answer");

            entity.Property(e => e.Text).HasMaxLength(255);

            entity.HasOne(d => d.Question).WithMany(p => p.Answers)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Answer__Question__5FB337D6");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Question__3214EC0738BD69BB");

            entity.ToTable("Question");

            entity.Property(e => e.AnswerCorrect).HasMaxLength(255);
            entity.Property(e => e.Text).HasMaxLength(255);

            entity.HasOne(d => d.QuizSet).WithMany(p => p.Questions)
                .HasForeignKey(d => d.QuizSetId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Question__QuizSe__5CD6CB2B");
        });

        modelBuilder.Entity<QuizSet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QuizSet__3214EC07ABE32636");

            entity.ToTable("QuizSet");

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Score>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Score__3214EC07F7D7E587");

            entity.ToTable("Score");

            entity.Property(e => e.DateCompleted).HasColumnType("datetime");
            entity.Property(e => e.Score1).HasColumnName("Score");

            entity.HasOne(d => d.QuizSet).WithMany(p => p.Scores)
                .HasForeignKey(d => d.QuizSetId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Score__QuizSetId__628FA481");

            entity.HasOne(d => d.User).WithMany(p => p.Scores)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Score__UserId__6383C8BA");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
