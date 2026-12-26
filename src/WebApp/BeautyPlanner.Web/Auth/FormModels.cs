namespace BeautyPlanner.Web.Auth;

/// <summary>Outcome of an auth operation, with a human-readable error when it failed.</summary>
public record AuthResult(bool Succeeded, string? Error)
{
    public static AuthResult Success() => new(true, null);

    public static AuthResult Failure(string error) => new(false, error);
}

/// <summary>Login form — validated before it is sent to the Identity service.</summary>
public class LoginFormModel
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public bool Validate(out string[] errors)
    {
        var list = new List<string>();
        if (string.IsNullOrWhiteSpace(Username))
        {
            list.Add("Username is required.");
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            list.Add("Password is required.");
        }

        errors = list.ToArray();
        return list.Count == 0;
    }
}

/// <summary>Registration form — validated before it is sent to the Identity service.</summary>
public class RegisterFormModel
{
    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;

    public bool Validate(out string[] errors)
    {
        var list = new List<string>();

        if (string.IsNullOrWhiteSpace(Username))
        {
            list.Add("Username is required.");
        }
        else if (Username.Trim().Length < 3)
        {
            list.Add("Username must be at least 3 characters.");
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            list.Add("Email is required.");
        }
        else
        {
            var at = Email.IndexOf('@');
            if (at is < 1 || !Email.AsSpan(at + 1).Contains('.'))
            {
                list.Add("Enter a valid email address.");
            }
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            list.Add("Password is required.");
        }
        else if (Password.Length < 8)
        {
            list.Add("Password must be at least 8 characters.");
        }

        if (ConfirmPassword != Password)
        {
            list.Add("Passwords do not match.");
        }

        errors = list.ToArray();
        return list.Count == 0;
    }
}

/// <summary>Change-password form.</summary>
public class ChangePasswordFormModel
{
    public string CurrentPassword { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmNewPassword { get; set; } = string.Empty;

    public bool Validate(out string[] errors)
    {
        var list = new List<string>();

        if (string.IsNullOrWhiteSpace(CurrentPassword))
        {
            list.Add("Current password is required.");
        }

        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            list.Add("New password is required.");
        }
        else if (NewPassword.Length < 8)
        {
            list.Add("New password must be at least 8 characters.");
        }

        if (ConfirmNewPassword != NewPassword)
        {
            list.Add("New passwords do not match.");
        }

        errors = list.ToArray();
        return list.Count == 0;
    }
}
