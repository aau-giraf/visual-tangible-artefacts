using Backendv2.src.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Dtos.UserDtos;

public class UserDto
{
    public int Id {get; set;}

    public UserDto() { }
    public UserDto(UserVta User) =>
    (Id) = (User.Id);
}