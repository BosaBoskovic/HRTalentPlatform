using HRTalentPlatform.Data;
using HRTalentPlatform.DTOs;
using HRTalentPlatform.Models;
using HRTalentPlatform.Services;
using Microsoft.EntityFrameworkCore;

namespace HRTalentPlatform.Tests;

public class CandidateServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly CandidateService _service;

    public CandidateServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _service = new CandidateService(_context);

        SeedDatabase();
    }

    private void SeedDatabase()
    {
        var skills = new List<Skill>
        {
            new Skill { Id = 1, Name = "c# programming" },
            new Skill { Id = 2, Name = "java programming" },
            new Skill { Id = 3, Name = "database design" }
        };
        _context.Skills.AddRange(skills);

        var candidates = new List<Candidate>
        {
            new Candidate
            {
                Id = 1,
                FullName = "Ana Anic",
                DateOfBirth = new DateTime(1995, 3, 15),
                ContactNumber = "0611234567",
                Email = "ana.anic@gmail.com"
            },
            new Candidate
            {
                Id = 2,
                FullName = "Marko Markovic",
                DateOfBirth = new DateTime(1990, 7, 20),
                ContactNumber = "0627654321",
                Email = "marko.markovic@gmail.com"
            }
        };
        _context.Candidates.AddRange(candidates);
        _context.SaveChanges();

        _context.CandidateSkills.AddRange(
            new CandidateSkill { CandidateId = 1, SkillId = 1 },
            new CandidateSkill { CandidateId = 1, SkillId = 3 },
            new CandidateSkill { CandidateId = 2, SkillId = 2 }
        );
        _context.SaveChanges();
    }

    public void Dispose() => _context.Dispose();


    [Fact]
    public async Task GetAllCandidates_ReturnsAllCandidates()
    {
        var result = await _service.GetAllCandidates();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllCandidates_IncludesSkills()
    {
        var result = await _service.GetAllCandidates();
        var ana = result.First(c => c.Id == 1);

        Assert.Equal(2, ana.Skills.Count);
    }


    [Fact]
    public async Task GetCandidateById_ExistingId_ReturnsCandidate()
    {
        var result = await _service.GetCandidateById(1);

        Assert.NotNull(result);
        Assert.Equal("Ana Anic", result.FullName);
    }

    [Fact]
    public async Task GetCandidateById_NonExistingId_ReturnsNull()
    {
        var result = await _service.GetCandidateById(999);

        Assert.Null(result);
    }


    [Fact]
    public async Task CreateCandidate_ValidDto_ReturnsCandidateDto()
    {
        var dto = new CreateCandidateDto
        {
            FullName = "Jovana Jovanovic",
            DateOfBirth = new DateTime(2000, 1, 1),
            ContactNumber = "0651112233",
            Email = "jovana@gmail.com"
        };

        var result = await _service.CreateCandidate(dto);

        Assert.NotNull(result);
        Assert.Equal("Jovana Jovanovic", result.FullName);
        Assert.Equal("jovana@gmail.com", result.Email); // stored lowercase
    }

    [Fact]
    public async Task CreateCandidate_EmailIsSavedLowercase()
    {
        var dto = new CreateCandidateDto
        {
            FullName = "Test Testic",
            DateOfBirth = new DateTime(1998, 5, 5),
            ContactNumber = "0611111111",
            Email = "TEST.TESTIC@GMAIL.COM"
        };

        var result = await _service.CreateCandidate(dto);

        Assert.Equal("test.testic@gmail.com", result.Email);
    }

    [Fact]
    public async Task CreateCandidate_DuplicateEmail_ThrowsInvalidOperationException()
    {
        var dto = new CreateCandidateDto
        {
            FullName = "Ana Duplikat",
            DateOfBirth = new DateTime(1995, 3, 15),
            ContactNumber = "0699999999",
            Email = "ana.anic@gmail.com" // already exists
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateCandidate(dto));
    }

    [Fact]
    public async Task CreateCandidate_DuplicateEmailCaseInsensitive_ThrowsInvalidOperationException()
    {
        var dto = new CreateCandidateDto
        {
            FullName = "Ana Duplikat",
            DateOfBirth = new DateTime(1995, 3, 15),
            ContactNumber = "0699999999",
            Email = "ANA.ANIC@GMAIL.COM" // same email, different case
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateCandidate(dto));
    }


    [Fact]
    public async Task UpdateCandidate_ValidData_ReturnsUpdatedDto()
    {
        var dto = new UpdateCandidateDto
        {
            FullName = "Ana Anic Updated",
            DateOfBirth = new DateTime(1995, 3, 15),
            ContactNumber = "0611234567",
            Email = "ana.updated@gmail.com"
        };

        var result = await _service.UpdateCandidate(1, dto);

        Assert.NotNull(result);
        Assert.Equal("Ana Anic Updated", result.FullName);
        Assert.Equal("ana.updated@gmail.com", result.Email);
    }

    [Fact]
    public async Task UpdateCandidate_NonExistingId_ReturnsNull()
    {
        var dto = new UpdateCandidateDto
        {
            FullName = "Ghost",
            DateOfBirth = new DateTime(1990, 1, 1),
            ContactNumber = "0600000000",
            Email = "ghost@gmail.com"
        };

        var result = await _service.UpdateCandidate(999, dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCandidate_EmailTakenByOther_ThrowsInvalidOperationException()
    {
        var dto = new UpdateCandidateDto
        {
            FullName = "Ana Anic",
            DateOfBirth = new DateTime(1995, 3, 15),
            ContactNumber = "0611234567",
            Email = "marko.markovic@gmail.com" // belongs to candidate 2
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateCandidate(1, dto));
    }

    [Fact]
    public async Task UpdateCandidate_SameEmailSameCandidate_DoesNotThrow()
    {
        var dto = new UpdateCandidateDto
        {
            FullName = "Ana Anic",
            DateOfBirth = new DateTime(1995, 3, 15),
            ContactNumber = "0611234567",
            Email = "ana.anic@gmail.com" // same candidate, same email — ok
        };

        var result = await _service.UpdateCandidate(1, dto);

        Assert.NotNull(result);
    }


    [Fact]
    public async Task DeleteCandidate_ExistingId_ReturnsTrue()
    {
        var result = await _service.DeleteCandidate(1);

        Assert.True(result);
        Assert.Null(await _context.Candidates.FindAsync(1));
    }

    [Fact]
    public async Task DeleteCandidate_NonExistingId_ReturnsFalse()
    {
        var result = await _service.DeleteCandidate(999);

        Assert.False(result);
    }


    [Fact]
    public async Task AddSkillToCandidate_ValidIds_ReturnsUpdatedCandidate()
    {
        var result = await _service.AddSkillToCandidate(1, 2);

        Assert.NotNull(result);
        Assert.Contains(result.Skills, s => s.Id == 2);
    }

    [Fact]
    public async Task AddSkillToCandidate_NonExistingCandidate_ReturnsNull()
    {
        var result = await _service.AddSkillToCandidate(999, 1);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddSkillToCandidate_NonExistingSkill_ReturnsNull()
    {
        var result = await _service.AddSkillToCandidate(1, 999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddSkillToCandidate_AlreadyHasSkill_ThrowsInvalidOperationException()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddSkillToCandidate(1, 1));
    }


    [Fact]
    public async Task RemoveSkillFromCandidate_ExistingEntry_ReturnsTrue()
    {
        var result = await _service.RemoveSkillFromCandidate(1, 1);

        Assert.True(result);
        Assert.False(_context.CandidateSkills.Any(cs => cs.CandidateId == 1 && cs.SkillId == 1));
    }

    [Fact]
    public async Task RemoveSkillFromCandidate_NonExistingEntry_ReturnsFalse()
    {
        var result = await _service.RemoveSkillFromCandidate(1, 2); // candidate 1 doesn't have skill 2

        Assert.False(result);
    }


    [Fact]
    public async Task SearchCandidates_ByName_ReturnsMatchingCandidates()
    {
        var result = await _service.SearchCandidates("Ana", null);

        Assert.Single(result);
        Assert.Equal("Ana Anic", result[0].FullName);
    }

    [Fact]
    public async Task SearchCandidates_ByNameCaseInsensitive_ReturnsMatchingCandidates()
    {
        var result = await _service.SearchCandidates("ana", null);

        Assert.Single(result);
        Assert.Equal("Ana Anic", result[0].FullName);
    }

    [Fact]
    public async Task SearchCandidates_BySkillId_ReturnsMatchingCandidates()
    {
        var result = await _service.SearchCandidates(null, new List<int> { 2 });

        Assert.Single(result);
        Assert.Equal("Marko Markovic", result[0].FullName);
    }

    [Fact]
    public async Task SearchCandidates_ByNameAndSkill_ReturnsMatchingCandidates()
    {
        var result = await _service.SearchCandidates("Ana", new List<int> { 1 });

        Assert.Single(result);
        Assert.Equal("Ana Anic", result[0].FullName);
    }

    [Fact]
    public async Task SearchCandidates_ByNameAndSkill_NoMatch_ReturnsEmpty()
    {
        var result = await _service.SearchCandidates("Ana", new List<int> { 2 });

        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchCandidates_MultipleSkills_ReturnsOnlyCandidatesWithAll()
    {
        var result = await _service.SearchCandidates(null, new List<int> { 1, 3 });

        Assert.Single(result);
        Assert.Equal("Ana Anic", result[0].FullName);
    }

    [Fact]
    public async Task SearchCandidates_NoFilters_ReturnsAll()
    {
        var result = await _service.SearchCandidates(null, null);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task SearchCandidates_PartialNameMatch_ReturnsCandidate()
    {
        var result = await _service.SearchCandidates("mark", null);

        Assert.Single(result);
        Assert.Equal("Marko Markovic", result[0].FullName);
    }
}