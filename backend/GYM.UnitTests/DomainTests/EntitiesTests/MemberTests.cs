using FluentAssertions;
using GYM.Domain.Entities;
using GYM.Domain.Errors;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.UnitTests.DomainTests.EntitiesTests;

public sealed class MemberTests
{
    [Fact]
    public void Create_JoinDateInFuture_ReturnsValidationFailure()
    {
        var result = Member.Create(
            Id.Create(3).Value,
            null,
            "Emergency",
            "+1111111111",
            DateOnly.FromDateTime(DateTime.UtcNow.Date).AddDays(1),
            null);

        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should()
            .Contain(error => error.Code == DomainErrors.Entities.Member.JoinDate.InTheFuture.Code);
    }

    [Fact]
    public void Create_EmergencyContactPhoneTooLong_ReturnsValidationFailure()
    {
        var result = Member.Create(
            Id.Create(4).Value,
            null,
            "Emergency",
            new string('1', Member.Constants.EmergencyContactPhoneMaxLength + 1),
            DateOnly.FromDateTime(DateTime.UtcNow.Date),
            null);

        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().Contain(error =>
            error.Code == DomainErrors.Entities.Member.EmergencyContactPhone.TooLong.Code);
    }

    [Fact]
    public void Update_ValidData_UpdatesAllowedFieldsAndPreservesJoinDate()
    {
        var member = Member.Create(
            Id.Create(8).Value,
            Id.Create(9).Value,
            "Old Contact",
            "+2000000000",
            DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-60)),
            "Old notes").Value;

        var createdAt = member.CreatedAt;
        var joinDate = member.JoinDate;

        var result = member.Update(
            null,
            "  New Contact  ",
            "  +3000000000  ",
            false,
            "  Updated notes  ");

        result.IsSuccess.Should().BeTrue();
        member.TrainerId.Should().BeNull();
        member.EmergencyContactName.Should().Be("New Contact");
        member.EmergencyContactPhone.Should().Be("+3000000000");
        member.IsActive.Should().BeFalse();
        member.Notes.Should().Be("Updated notes");
        member.JoinDate.Should().Be(joinDate);
        member.CreatedAt.Should().Be(createdAt);
        member.UpdatedAt.Should().NotBeNull();
        member.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Update_NotesTooLong_ReturnsValidationFailure()
    {
        var member = Member.Create(
            Id.Create(10).Value,
            null,
            null,
            null,
            DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-5)),
            "ok").Value;

        var result = member.Update(
            null,
            null,
            null,
            true,
            new string('x', Member.Constants.NotesMaxLength + 1));

        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should()
            .Contain(error => error.Code == DomainErrors.Entities.Member.Notes.TooLong.Code);
    }
}