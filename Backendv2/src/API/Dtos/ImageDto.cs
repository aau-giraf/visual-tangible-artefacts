using Backendv2.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Routes.DTOs.ImageDto;

public class ImageDto
{
    public int Id {get; set;}

    public ImageDto() { }
    public ImageDto(LocalImage Image) =>
    (Id) = (Image.Id);
}