namespace BeautyPlanner.IdentityService.UnitTests.Builders;

public class UserBuilder
{
    private string _username = "jane.doe";
    private string _email = "jane.doe@example.com";
    private string _password = "Password123!";
    private Guid _vanityId = Guid.NewGuid();

    public UserBuilder WithUsername(string username)
    {
        _username = username;
        return this;
    }

    public UserBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    public UserBuilder WithPassword(string password)
    {
        _password = password;
        return this;
    }

    public UserBuilder WithVanityId(Guid vanityId)
    {
        _vanityId = vanityId;
        return this;
    }

    public ApplicationUser Build()
    {
        var user = new ApplicationUser
        {
            UserName = _username,
            Email = _email,
            VanityId = _vanityId
        };

        user.Id = _vanityId.ToString("D");
        return user;
    }

    public RegisterModel BuildRegisterModel()
    {
        return new RegisterModel(_username, _email, _password);
    }

    public LoginModel BuildLoginModel()
    {
        return new LoginModel(_username, _password);
    }

    public ChangePasswordModel BuildChangePasswordModel(string currentPassword = "OldPassword123!", string newPassword = "NewPassword123!")
    {
        return new ChangePasswordModel(currentPassword, newPassword);
    }

    public CreateUserModel BuildCreateUserModel(string role = Roles.Client)
    {
        return new CreateUserModel(_username, _email, _password, role);
    }
}
