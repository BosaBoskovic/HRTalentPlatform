using HRTalentPlatform.Data;
using HRTalentPlatform.DTOs;
using HRTalentPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace HRTalentPlatform.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly AppDbContext _context;

        public CandidateService(AppDbContext context)
        {
            _context = context;
        }

        private CandidateDto MapToDto(Candidate c) => new CandidateDto
        {
            Id = c.Id,
            FullName = c.FullName,
            DateOfBirth = c.DateOfBirth,
            ContactNumber = c.ContactNumber,
            Email = c.Email,
            Skills = c.CandidateSkills.Select(cs => new SkillDto
            {
                Id = cs.Skill.Id,
                Name = cs.Skill.Name
            }).ToList()
        };

        public async Task<List<CandidateDto>> GetAllCandidates()
        {
            var candidates = await _context.Candidates
                .Include(c => c.CandidateSkills)
                    .ThenInclude(cs => cs.Skill)
                .ToListAsync();

            return candidates.Select(MapToDto).ToList();
        }

        public async Task<CandidateDto?> GetCandidateById(int id)
        {
            var candidate = await _context.Candidates
                .Include(c => c.CandidateSkills)
                    .ThenInclude(cs => cs.Skill)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (candidate == null) return null;
            return MapToDto(candidate);
        }

        public async Task<CandidateDto> CreateCandidate(CreateCandidateDto dto)
        {
            var emailExists = await _context.Candidates
                .AnyAsync(c => c.Email == dto.Email.ToLower());

            if (emailExists)
                throw new InvalidOperationException("Kandidat sa tim emailom vec postoji.");

            var candidate = new Candidate
            {
                FullName = dto.FullName,
                DateOfBirth = dto.DateOfBirth,
                ContactNumber = dto.ContactNumber,
                Email = dto.Email.ToLower()
            };

            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();

            return MapToDto(candidate);
        }

        public async Task<CandidateDto?> UpdateCandidate(int id, UpdateCandidateDto dto)
        {
            var candidate = await _context.Candidates
                .Include(c => c.CandidateSkills)
                    .ThenInclude(cs => cs.Skill)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (candidate == null) return null;

            var emailTaken = await _context.Candidates
                .AnyAsync(c => c.Email == dto.Email.ToLower() && c.Id != id);

            if (emailTaken)
                throw new InvalidOperationException("Taj email vec koristi drugi kandidat.");

            candidate.FullName = dto.FullName;
            candidate.DateOfBirth = dto.DateOfBirth;
            candidate.ContactNumber = dto.ContactNumber;
            candidate.Email = dto.Email.ToLower();

            await _context.SaveChangesAsync();
            return MapToDto(candidate);
        }

        public async Task<bool> DeleteCandidate(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null) return false;

            _context.Candidates.Remove(candidate);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<CandidateDto?> AddSkillToCandidate(int candidateId, int skillId)
        {
            var candidate = await _context.Candidates
                .Include(c => c.CandidateSkills)
                    .ThenInclude(cs => cs.Skill)
                .FirstOrDefaultAsync(c => c.Id == candidateId);

            if (candidate == null) return null;

            var skill = await _context.Skills.FindAsync(skillId);
            if (skill == null) return null;

            var alreadyHas = candidate.CandidateSkills
                .Any(cs => cs.SkillId == skillId);

            if (alreadyHas)
                throw new InvalidOperationException("Kandidat vec posjeduje taj skill.");

            candidate.CandidateSkills.Add(new CandidateSkill
            {
                CandidateId = candidateId,
                SkillId = skillId
            });

            await _context.SaveChangesAsync();
            return MapToDto(candidate);
        }

        public async Task<bool> RemoveSkillFromCandidate(int candidateId, int skillId)
        {
            var entry = await _context.CandidateSkills
                .FirstOrDefaultAsync(cs => cs.CandidateId == candidateId && cs.SkillId == skillId);

            if (entry == null) return false;

            _context.CandidateSkills.Remove(entry);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<CandidateDto>> SearchCandidates(string? name, List<int>? skillIds)
        {
            var query = _context.Candidates
                .Include(c => c.CandidateSkills)
                    .ThenInclude(cs => cs.Skill)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.FullName.ToLower().Contains(name.ToLower()));

            if (skillIds != null && skillIds.Count > 0)
                foreach (var skillId in skillIds)
                    query = query.Where(c => c.CandidateSkills.Any(cs => cs.SkillId == skillId));

            var results = await query.ToListAsync();
            return results.Select(MapToDto).ToList();
        }
    }
}
