using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Xunit;

namespace Syllabus.Tests;

public class SyllabusVisibilityTests : ControllerTestBase
{
    [Theory]
    [InlineData(UserRole.Student, 1)]
    [InlineData(UserRole.Teacher, 3)]
    [InlineData(UserRole.Administrator, 3)]
    public async Task ListAndDetailsRespectRole(UserRole role, int count)
    {
        var draft = SeedSyllabus();
        var archived = SeedSyllabus();
        archived.Status = SyllabusStatus.Archived;
        var published = SeedSyllabus();
        published.Status = SyllabusStatus.Published;
        var controller = AsTeacher(new SyllabusController(db));
        var users = AsTeacher(new UserController(db));
        (await db.Users.SingleAsync()).Role = role;
        await db.SaveChangesAsync();

        Assert.Equal(role, Ok(await users.GetRole()));
        var list = Ok(await controller.GetAll());
        Assert.Equal(count, System.Linq.Enumerable.Count(list));
        Assert.Equal(published.Id, Ok(await controller.GetById(published.Id)).Id);
        foreach (var item in new[] { draft, archived })
        {
            var result = await controller.GetById(item.Id);
            if (role == UserRole.Student)
                Assert.IsType<NotFoundObjectResult>(result.Result);
            else
                Assert.Equal(item.Id, Ok(result).Id);
        }
    }

    [Theory]
    [InlineData(SyllabusStatus.Draft)]
    [InlineData(SyllabusStatus.Archived)]
    public async Task StudentCannotReadUnpublishedSections(SyllabusStatus status)
    {
        var outcome = SeedLearningOutcome();
        var lesson = SeedSyllabusClass();
        var workload = SeedSyllabusWorkload();
        var outcomes = AsTeacher(new LearningOutcomeController(db));
        var classes = AsTeacher(new SyllabusClassController(db));
        var workloads = AsTeacher(new SyllabusWorkloadController(db));
        (await db.Users.SingleAsync()).Role = UserRole.Student;
        foreach (var syllabus in db.Syllabuses)
            syllabus.Status = status;
        await db.SaveChangesAsync();

        Assert.Empty(Ok(await outcomes.GetAll()));
        Assert.Empty(Ok(await classes.GetAll()));
        Assert.Empty(Ok(await workloads.GetAll()));
        Assert.IsType<NotFoundObjectResult>((await outcomes.GetById(outcome.Id)).Result);
        Assert.IsType<NotFoundObjectResult>((await classes.GetById(lesson.Id)).Result);
        Assert.IsType<NotFoundObjectResult>((await workloads.GetById(workload.Id)).Result);

        foreach (var syllabus in db.Syllabuses)
            syllabus.Status = SyllabusStatus.Published;
        await db.SaveChangesAsync();
        Assert.Single(Ok(await outcomes.GetAll()));
        Assert.Single(Ok(await classes.GetAll()));
        Assert.Single(Ok(await workloads.GetAll()));
    }
}
