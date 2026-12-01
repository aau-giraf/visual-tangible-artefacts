
namespace Backendv2.src.API.Dtos.UserDtos;

public class RegisterUserDto
{
    public string Username {get; set;} = string.Empty;
    public string Password {get; set;} = string.Empty;
    public string Email {get; set;} = string.Empty;
    public string First_name {get; set;} = string.Empty;
    public string Last_name {get; set;} = string.Empty;
    public string Role {get; set;} = string.Empty;
}