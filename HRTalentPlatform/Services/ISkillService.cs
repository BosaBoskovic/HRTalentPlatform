using HRTalentPlatform.DTOs;

namespace HRTalentPlatform.Services
{
    public interface ISkillService
    {
        Task<List<SkillDto>> GetAllSkills();
        Task<SkillDto?> GetSkillById(int id);
        Task<SkillDto?>CreateSkill(string name);
        Task<bool> DeleteSkill(int id);

    }
}
