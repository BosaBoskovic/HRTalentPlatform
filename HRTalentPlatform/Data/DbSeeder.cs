using HRTalentPlatform.Models;

namespace HRTalentPlatform.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Skills.Any() || context.Candidates.Any())
                return;


            var skills = new List<Skill>
            {
                new Skill { Name = "c# programming"},
                new Skill { Name = "java programming"},
                new Skill { Name = "database design"},
                new Skill { Name = "english"},
                new Skill { Name = "german"},
                new Skill { Name = "russian"}
            };

            context.Skills.AddRange(skills);
            context.SaveChanges();

            var candidates = new List<Candidate>
            {
                new Candidate {
                    FullName = "Bosa Boskovic",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(2002, 11, 22), DateTimeKind.Utc),
                    ContactNumber = "078362872",
                    Email = "boskovic.bosa22@gmail.com"
                },
                new Candidate
                {
                    FullName = "Nikola Jokic",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1998, 7, 22), DateTimeKind.Utc),
                    ContactNumber = "0617654321",
                    Email = "nikola.jokic@gmail.com"
                },
                new Candidate {
                    FullName = "Bogdan Bogdanovic",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1993, 5, 20), DateTimeKind.Utc),
                    ContactNumber = "0627683320",
                    Email = "bogdan.bogdanovic@gmail.com"
                },
                new Candidate {
                    FullName = "Novak Djokovic",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1987, 1, 10), DateTimeKind.Utc),
                    ContactNumber = "0641112233",
                    Email = "novak.djokovic@gmail.com"
                }
            };

            context.Candidates.AddRange(candidates);
            context.SaveChanges();

            context.CandidateSkills.AddRange(new List<CandidateSkill>
            {
                 new CandidateSkill { CandidateId = candidates[0].Id, SkillId = skills[0].Id },
                new CandidateSkill { CandidateId = candidates[0].Id, SkillId = skills[2].Id },
                new CandidateSkill { CandidateId = candidates[0].Id, SkillId = skills[3].Id },

                new CandidateSkill { CandidateId = candidates[1].Id, SkillId = skills[1].Id },
                new CandidateSkill { CandidateId = candidates[1].Id, SkillId = skills[2].Id },

                new CandidateSkill { CandidateId = candidates[2].Id, SkillId = skills[0].Id },
                new CandidateSkill { CandidateId = candidates[2].Id, SkillId = skills[4].Id },
                new CandidateSkill { CandidateId = candidates[2].Id, SkillId = skills[5].Id },
            });

            context.SaveChanges();
        }
    }
}
