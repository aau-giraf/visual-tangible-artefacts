namespace Backendv2.src.API.Dtos.UserDtos;

public class ChangeUserPasswordDto
{
    public string NewPassword {get; set;} = string.Empty;
    public string OldPassword {get; set;} = string.Empty;
}