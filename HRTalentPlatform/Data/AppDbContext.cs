using HRTalentPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace HRTalentPlatform.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<CandidateSkill> CandidateSkills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CandidateSkill>()
                .HasKey(cs =>new {cs.CandidateId,cs.SkillId});

            //kandidat - vise skilova
            modelBuilder.Entity<CandidateSkill>()
                .HasOne(cs => cs.Candidate)
                .WithMany(c => c.CandidateSkills)
                .HasForeignKey(cs => cs.CandidateId);

            //skil - vise kandidata
            modelBuilder.Entity<CandidateSkill>()
                .HasOne(cs =>cs.Skill)
                .WithMany(s=>s.CandidateSkills)
                .HasForeignKey(cs=>cs.SkillId);

            //email jedinstven
            modelBuilder.Entity<Candidate>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Candidate>()
                .Property(c => c.Email)
                .HasConversion(
                    v => v.ToLower(),
                    v => v
                );

            //naziv skila jedinstven
            modelBuilder.Entity<Skill>()
                .HasIndex(s => s.Name)
                .IsUnique();

            modelBuilder.Entity<Skill>()
                .Property(s => s.Name)
                .HasConversion(
                    v => v.ToLower(),
                    v => v
                );

        }
    }
}
