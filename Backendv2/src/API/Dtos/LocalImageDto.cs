using Backendv2.src.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Dtos;

public class LocalImageDto
{
    public int Id {get; set;}

    public LocalImageDto() { }
    public LocalImageDto(LocalImage LocalImage) =>
    (Id) = (LocalImage.Id);
}