using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Models;

namespace Syllabus.Api
{
    public class SyllabusDbContext : DbContext
    {
        public SyllabusDbContext(DbContextOptions<SyllabusDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().Property(u => u.Role).IsConcurrencyToken();
            modelBuilder.Entity<User>().ToTable(table =>
                table.HasCheckConstraint("CK_Users_Role", "[Role] IN (0, 1, 2)"));

            modelBuilder.Entity<Models.Syllabus>(entity =>
            {
                entity.Property(s => s.Status).IsConcurrencyToken();
                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Syllabuses_DegreeLevel", "[DegreeLevel] IN (0, 1, 2)");
                    table.HasCheckConstraint("CK_Syllabuses_StudyProfile", "[StudyProfile] IN (0, 1)");
                    table.HasCheckConstraint("CK_Syllabuses_Semester", "[Semester] > 0");
                    table.HasCheckConstraint("CK_Syllabuses_EctsCredits", "[EctsCredits] >= 0");
                    table.HasCheckConstraint("CK_Syllabuses_Status", "[Status] IN (0, 1, 2)");
                });

                entity.HasOne(x => x.Subject)
                    .WithMany(x => x.Syllabuses)
                    .HasForeignKey(x => x.SubjectId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.FieldOfStudy)
                    .WithMany(x => x.Syllabuses)
                    .HasForeignKey(x => x.FieldOfStudyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.CreatedByUser)
                    .WithMany(x => x.CreatedSyllabuses)
                    .HasForeignKey(x => x.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.UpdatedByUser)
                    .WithMany(x => x.UpdatedSyllabuses)
                    .HasForeignKey(x => x.UpdatedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<LearningOutcome>().ToTable(table =>
                table.HasCheckConstraint("CK_LearningOutcomes_Category", "[Category] IN (0, 1, 2)"));

            modelBuilder.Entity<SyllabusClass>().ToTable(table =>
            {
                table.HasCheckConstraint("CK_SyllabusClasses_ClassType", "[ClassType] IN (0, 1, 2, 3, 4, 5, 6)");
                table.HasCheckConstraint("CK_SyllabusClasses_StudyMode", "[StudyMode] IN (0, 1)");
                table.HasCheckConstraint("CK_SyllabusClasses_Hours", "[Hours] > 0");
            });

            modelBuilder.Entity<SyllabusWorkload>().ToTable(table =>
            {
                table.HasCheckConstraint("CK_SyllabusWorkloads_StudyMode", "[StudyMode] IN (0, 1)");
                table.HasCheckConstraint("CK_SyllabusWorkloads_Hours", "[Hours] > 0");
            });
        }

        /// <summary>Konta użytkowników systemu.</summary>
        public DbSet<User> Users => Set<User>();

        /// <summary>Kierunki studiów.</summary>
        public DbSet<FieldOfStudy> FieldsOfStudy => Set<FieldOfStudy>();

        /// <summary>Przedmioty akademickie.</summary>
        public DbSet<Subject> Subjects => Set<Subject>();

        /// <summary>Sylabusy przedmiotów.</summary>
        public DbSet<Models.Syllabus> Syllabuses => Set<Models.Syllabus>();

        /// <summary>Efekty uczenia się.</summary>
        public DbSet<LearningOutcome> LearningOutcomes => Set<LearningOutcome>();

        /// <summary>Rodzaje i liczby godzin zajęć.</summary>
        public DbSet<SyllabusClass> SyllabusClasses => Set<SyllabusClass>();

        /// <summary>Pozycje bilansu pracy studenta.</summary>
        public DbSet<SyllabusWorkload> SyllabusWorkloads => Set<SyllabusWorkload>();
    }
}
