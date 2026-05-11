using HRTalentPlatform.Data;
using HRTalentPlatform.Models;
using HRTalentPlatform.Services;
using Microsoft.EntityFrameworkCore;

namespace HRTalentPlatform.Tests;

public class SkillServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly SkillService _service;

    public SkillServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _service = new SkillService(_context);

        SeedDatabase();
    }

    private void SeedDatabase()
    {
        _context.Skills.AddRange(
            new Skill { Id = 1, Name = "c# programming" },
            new Skill { Id = 2, Name = "java programming" }
        );
        _context.SaveChanges();
    }

    public void Dispose() => _context.Dispose();


    [Fact]
    public async Task GetAllSkills_ReturnsAllSkills()
    {
        var result = await _service.GetAllSkills();

        Assert.Equal(2, result.Count);
    }


    [Fact]
    public async Task GetSkillById_ExistingId_ReturnsSkill()
    {
        var result = await _service.GetSkillById(1);

        Assert.NotNull(result);
        Assert.Equal("c# programming", result.Name);
    }

    [Fact]
    public async Task GetSkillById_NonExistingId_ReturnsNull()
    {
        var result = await _service.GetSkillById(999);

        Assert.Null(result);
    }


    [Fact]
    public async Task CreateSkill_NewName_ReturnsSkillDto()
    {
        var result = await _service.CreateSkill("python programming");

        Assert.NotNull(result);
        Assert.Equal("python programming", result.Name);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task CreateSkill_NameIsSavedLowercase()
    {
        var result = await _service.CreateSkill("English");

        Assert.Equal("english", result.Name);
    }

    [Fact]
    public async Task CreateSkill_DuplicateName_ThrowsInvalidOperationException()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateSkill("c# programming"));
    }

    [Fact]
    public async Task CreateSkill_DuplicateNameCaseInsensitive_ThrowsInvalidOperationException()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateSkill("C# PROGRAMMING"));
    }

    [Fact]
    public async Task CreateSkill_PersistsToDatabase()
    {
        await _service.CreateSkill("german");

        var inDb = await _context.Skills.AnyAsync(s => s.Name == "german");
        Assert.True(inDb);
    }


    [Fact]
    public async Task DeleteSkill_ExistingId_ReturnsTrue()
    {
        var result = await _service.DeleteSkill(1);

        Assert.True(result);
        Assert.Null(await _context.Skills.FindAsync(1));
    }

    [Fact]
    public async Task DeleteSkill_NonExistingId_ReturnsFalse()
    {
        var result = await _service.DeleteSkill(999);

        Assert.False(result);
    }
}