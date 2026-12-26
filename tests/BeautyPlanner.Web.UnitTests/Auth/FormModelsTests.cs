using BeautyPlanner.Web.Auth;

namespace BeautyPlanner.Web.UnitTests.Auth;

public class LoginFormModelTests
{
    [Fact]
    public void Validate_Should_Report_Both_Fields_When_Empty()
    {
        var model = new LoginFormModel();

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Equal(2, errors.Length);
        Assert.Contains("Username is required.", errors);
        Assert.Contains("Password is required.", errors);
    }

    [Fact]
    public void Validate_Should_Treat_Whitespace_As_Empty()
    {
        var model = new LoginFormModel { Username = "   ", Password = "  " };

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Equal(2, errors.Length);
    }

    [Fact]
    public void Validate_Should_Pass_When_Both_Fields_Are_Filled()
    {
        var model = new LoginFormModel { Username = "alice", Password = "secret" };

        var valid = model.Validate(out var errors);

        Assert.True(valid);
        Assert.Empty(errors);
    }
}

public class RegisterFormModelTests
{
    [Fact]
    public void Validate_Should_Report_Required_Fields_When_Empty()
    {
        var model = new RegisterFormModel();

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Contains("Username is required.", errors);
        Assert.Contains("Email is required.", errors);
        Assert.Contains("Password is required.", errors);
    }

    [Fact]
    public void Validate_Should_Reject_Short_Username()
    {
        var model = new RegisterFormModel { Username = "ab" };

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Contains("Username must be at least 3 characters.", errors);
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("@example.com")]
    [InlineData("a@")]
    [InlineData("a@b")]
    public void Validate_Should_Reject_Invalid_Email(string email)
    {
        var model = new RegisterFormModel { Email = email };

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Contains("Enter a valid email address.", errors);
    }

    [Fact]
    public void Validate_Should_Accept_Valid_Email()
    {
        var model = new RegisterFormModel { Email = "user@example.com" };

        var valid = model.Validate(out var errors);

        Assert.DoesNotContain("Enter a valid email address.", errors);
        Assert.DoesNotContain("Email is required.", errors);
        _ = valid;
    }

    [Fact]
    public void Validate_Should_Reject_Short_Password()
    {
        var model = new RegisterFormModel { Password = "short7c", ConfirmPassword = "short7c" };

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Contains("Password must be at least 8 characters.", errors);
    }

    [Fact]
    public void Validate_Should_Reject_Mismatched_Passwords()
    {
        var model = new RegisterFormModel { Password = "longenough1", ConfirmPassword = "longenough2" };

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Contains("Passwords do not match.", errors);
    }

    [Fact]
    public void Validate_Should_Pass_For_A_Valid_Registeration()
    {
        var model = new RegisterFormModel
        {
            Username = "alice",
            Email = "user@example.com",
            Password = "longenough1",
            ConfirmPassword = "longenough1",
        };

        var valid = model.Validate(out var errors);

        Assert.True(valid);
        Assert.Empty(errors);
    }
}

public class ChangePasswordFormModelTests
{
    [Fact]
    public void Validate_Should_Report_Required_Fields_When_Empty()
    {
        var model = new ChangePasswordFormModel();

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Contains("Current password is required.", errors);
        Assert.Contains("New password is required.", errors);
    }

    [Fact]
    public void Validate_Should_Reject_Short_New_Password()
    {
        var model = new ChangePasswordFormModel
        {
            CurrentPassword = "current123",
            NewPassword = "short7c",
            ConfirmNewPassword = "short7c",
        };

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Contains("New password must be at least 8 characters.", errors);
    }

    [Fact]
    public void Validate_Should_Reject_Mismatched_New_Passwords()
    {
        var model = new ChangePasswordFormModel
        {
            CurrentPassword = "current123",
            NewPassword = "longenough1",
            ConfirmNewPassword = "longenough2",
        };

        var valid = model.Validate(out var errors);

        Assert.False(valid);
        Assert.Contains("New passwords do not match.", errors);
    }

    [Fact]
    public void Validate_Should_Pass_For_A_Valid_Change()
    {
        var model = new ChangePasswordFormModel
        {
            CurrentPassword = "current123",
            NewPassword = "longenough1",
            ConfirmNewPassword = "longenough1",
        };

        var valid = model.Validate(out var errors);

        Assert.True(valid);
        Assert.Empty(errors);
    }
}
