using Microsoft.AspNetCore.Mvc;
using HRTalentPlatform.Services;

namespace HRTalentPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillsController : ControllerBase
    {
        private readonly ISkillService _skillService;

        public SkillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        // GET api/skills
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var skills = await _skillService.GetAllSkills();
            return Ok(skills);
        }

        // GET api/skills/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var skill = await _skillService.GetSkillById(id);
            if (skill == null) return NotFound("Skill nije pronađen.");
            return Ok(skill);
        }

        // POST api/skills
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Naziv skilla ne može biti prazan.");

            try
            {
                var skill = await _skillService.CreateSkill(name);
                return CreatedAtAction(nameof(GetById), new { id = skill.Id }, skill);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // DELETE api/skills/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _skillService.DeleteSkill(id);
            if (!deleted) return NotFound("Skill nije pronađen.");
            return NoContent();
        }
    
    }
}
