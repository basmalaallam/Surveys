using Microsoft.EntityFrameworkCore;
using Surveys.Models;

namespace Surveys.Data
  
{
    public class SurveysDbContext : DbContext
    {
        public SurveysDbContext(DbContextOptions<SurveysDbContext> options) : base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Survey> Surveys { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<RatingScale> RatingScales { get; set; }
        public DbSet<RatingOption> RatingOptions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           
            modelBuilder.Entity<Employee>()
              .HasOne(e => e.Branch)
              .WithMany(b => b.Employees)
              .HasForeignKey(e => e.BranchId)
              .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
              .HasOne(e => e.Department)
              .WithMany(b => b.Employees)
              .HasForeignKey(e => e.DepartmentId)
              .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Survey>()
              .HasOne(e => e.Employee)
              .WithMany(b => b.Surveys)
              .HasForeignKey(e => e.CreatedBy)
              .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Survey>()
              .HasOne(e => e.Category)
              .WithMany(b => b.Surveys)
              .HasForeignKey(e => e.CategoryId)
              .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Question>()
              .HasOne(e => e.Survey)
              .WithMany(b => b.Questions)
              .HasForeignKey(e => e.SurveyId)
              .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Question>()
             .HasOne(e => e.RatingScale)
             .WithMany(b => b.Questions)
             .HasForeignKey(e => e.ScaleId)
             .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RatingOption>()
             .HasOne(e => e.RatingScale)
             .WithMany(b => b.RatingOptions)
             .HasForeignKey(e => e.ScaleId)
             .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SurveyResponse>()
             .HasOne(e => e.Employee)
             .WithMany(b => b.SurveyResponses)
             .HasForeignKey(e => e.EmployeeId)
             .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SurveyResponse>()
             .HasOne(e => e.Survey)
             .WithMany(b => b.SurveyResponses)
             .HasForeignKey(e => e.SurveyId)
             .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Answer>()
             .HasOne(e => e.SurveyResponse)
             .WithMany(b => b.Answers)
             .HasForeignKey(e => e.SurveyResponseId)
             .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Answer>()
             .HasOne(e => e.Question)
             .WithMany(b => b.Answers)
             .HasForeignKey(e => e.QuestionId)
             .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Answer>()
             .HasOne(e => e.RatingOption)
             .WithMany(b => b.Answers)
             .HasForeignKey(e => e.SelectedOptionId)
             .OnDelete(DeleteBehavior.Restrict);




        }
    }
}