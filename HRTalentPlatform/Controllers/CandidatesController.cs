using HRTalentPlatform.DTOs;
using HRTalentPlatform.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRTalentPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatesController : ControllerBase
    {
        private readonly ICandidateService _candidateService;

        public CandidatesController(ICandidateService candidateService)
        {
            _candidateService = candidateService;
        }

        // GET api/candidates
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var candidates = await _candidateService.GetAllCandidates();
            return Ok(candidates);
        }

        // GET api/candidates/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var candidate = await _candidateService.GetCandidateById(id);
            if (candidate == null) return NotFound("Kandidat nije pronađen.");
            return Ok(candidate);
        }

        // GET api/candidates/search?name=ana&skillIds=1&skillIds=2
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? name, [FromQuery] List<int>? skillIds)
        {
            var results = await _candidateService.SearchCandidates(name, skillIds);
            return Ok(results);
        }

        // POST api/candidates
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCandidateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var candidate = await _candidateService.CreateCandidate(dto);
                return CreatedAtAction(nameof(GetById), new { id = candidate.Id }, candidate);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // PUT api/candidates/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCandidateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var candidate = await _candidateService.UpdateCandidate(id, dto);
                if (candidate == null) return NotFound("Kandidat nije pronađen.");
                return Ok(candidate);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // DELETE api/candidates/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _candidateService.DeleteCandidate(id);
            if (!deleted) return NotFound("Kandidat nije pronađen.");
            return NoContent();
        }

        // POST api/candidates/5/skills/3
        [HttpPost("{candidateId}/skills/{skillId}")]
        public async Task<IActionResult> AddSkill(int candidateId, int skillId)
        {
            try
            {
                var candidate = await _candidateService.AddSkillToCandidate(candidateId, skillId);
                if (candidate == null) return NotFound("Kandidat ili skill nije pronađen.");
                return Ok(candidate);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // DELETE api/candidates/5/skills/3
        [HttpDelete("{candidateId}/skills/{skillId}")]
        public async Task<IActionResult> RemoveSkill(int candidateId, int skillId)
        {
            var removed = await _candidateService.RemoveSkillFromCandidate(candidateId, skillId);
            if (!removed) return NotFound("Kandidat nema taj skill.");
            return NoContent();
        }
    }
}
