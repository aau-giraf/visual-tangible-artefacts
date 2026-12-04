using Backendv2.src.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Dtos;

public class ImageDto
{
    public int Id {get; set;}

    public ImageDto() { }
    public ImageDto(ImageVta Image) =>
    (Id) = (Image.Id);
}