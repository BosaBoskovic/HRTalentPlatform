using HRTalentPlatform.DTOs;

namespace HRTalentPlatform.Services
{
    public interface ICandidateService
    {
        Task<List<CandidateDto>> GetAllCandidates();
        Task<CandidateDto?> GetCandidateById(int id);
        Task<CandidateDto> CreateCandidate(CreateCandidateDto dto);
        Task<CandidateDto?> UpdateCandidate(int id, UpdateCandidateDto dto);
        Task<bool> DeleteCandidate(int id);
        Task<CandidateDto?> AddSkillToCandidate(int candidateId, int skillId);
        Task<bool> RemoveSkillFromCandidate(int candidateId, int skillId);
        Task<List<CandidateDto>> SearchCandidates(string? name, List<int>? skillIds);
    }
}
