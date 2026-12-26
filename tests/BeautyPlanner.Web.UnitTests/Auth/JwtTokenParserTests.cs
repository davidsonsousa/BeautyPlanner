using System.Security.Claims;
using System.Text;
using BeautyPlanner.Web.Auth;

namespace BeautyPlanner.Web.UnitTests.Auth;

public class JwtTokenParserTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_Should_Return_Null_For_Missing_Token(string? token)
    {
        Assert.Null(JwtTokenParser.Parse(token));
    }

    [Theory]
    [InlineData("header-only")]
    [InlineData("header.payload")]
    [InlineData("a.b.c.d")]
    public void Parse_Should_Return_Null_For_Wrong_Segment_Count(string token)
    {
        Assert.Null(JwtTokenParser.Parse(token));
    }

    [Fact]
    public void Parse_Should_Return_Null_For_Malformed_Payload()
    {
        Assert.Null(JwtTokenParser.Parse(MakeJwt("{not json")));
    }

    [Fact]
    public void Parse_Should_Return_Null_When_Payload_Is_Not_An_Object()
    {
        Assert.Null(JwtTokenParser.Parse(MakeJwt("[1,2,3]")));
    }

    [Fact]
    public void Parse_Should_Return_Null_Without_Name_Or_Sub()
    {
        Assert.Null(JwtTokenParser.Parse(MakeJwt("{\"jti\":\"id-1\"}")));
    }

    [Fact]
    public void Parse_Should_Read_Name_Sub_Jti_And_Roles()
    {
        var principal = JwtTokenParser.Parse(MakeJwt("{\"name\":\"alice\",\"jti\":\"id-1\",\"role\":[\"Admin\",\"Staff\"]}"));

        Assert.NotNull(principal);
        Assert.Equal("alice", principal!.FindFirst(ClaimTypes.Name)?.Value);
        Assert.Equal("alice", principal.FindFirst("sub")?.Value);
        Assert.Equal("id-1", principal.FindFirst("jti")?.Value);
        Assert.Equal(new[] { "Admin", "Staff" }, principal.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList());
    }

    [Fact]
    public void Parse_Should_Fall_Back_To_Sub_When_Name_Is_Missing()
    {
        var principal = JwtTokenParser.Parse(MakeJwt("{\"sub\":\"bob\",\"jti\":\"id-2\"}"));

        Assert.NotNull(principal);
        Assert.Equal("bob", principal!.FindFirst(ClaimTypes.Name)?.Value);
        Assert.Equal("bob", principal.FindFirst("sub")?.Value);
        Assert.Equal("id-2", principal.FindFirst("jti")?.Value);
    }

    [Fact]
    public void Parse_Should_Support_A_Single_String_Role()
    {
        var principal = JwtTokenParser.Parse(MakeJwt("{\"name\":\"carol\",\"role\":\"Client\"}"));

        Assert.NotNull(principal);
        Assert.Equal(new[] { "Client" }, principal!.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList());
    }

    [Fact]
    public void Parse_Should_Skip_Non_String_And_Empty_Role_Entries()
    {
        var principal = JwtTokenParser.Parse(MakeJwt("{\"name\":\"dave\",\"role\":[\"Admin\",42,\"\"]}"));

        Assert.NotNull(principal);
        Assert.Equal(new[] { "Admin" }, principal!.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList());
    }

    private static string MakeJwt(string payloadJson)
    {
        var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(payloadJson))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        return $"eyJhbGciOiJIUzI1NiJ9.{payload}.c2ln";
    }
}
