using HRTalentPlatform.Data;
using HRTalentPlatform.DTOs;
using HRTalentPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace HRTalentPlatform.Services
{
    public class SkillService : ISkillService
    {
        private readonly AppDbContext _context;

        public SkillService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SkillDto>> GetAllSkills()
        {
            return await _context.Skills
                .Select(s => new SkillDto { Id = s.Id, Name = s.Name })
                .ToListAsync();
        }

        public async Task<SkillDto?> GetSkillById(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill == null) return null;

            return new SkillDto { Id = skill.Id, Name = skill.Name };
        }

        public async Task<SkillDto> CreateSkill(string name)
        {
            var exists = await _context.Skills
                .AnyAsync(s => s.Name == name.ToLower());

            if (exists)
                throw new InvalidOperationException($"Skill '{name}' vec postoji.");

            var skill = new Skill { Name = name.ToLower() };
            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();

            return new SkillDto { Id = skill.Id, Name = skill.Name };
        }

        public async Task<bool> DeleteSkill(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill == null) return false;

            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
