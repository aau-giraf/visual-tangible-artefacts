using Backendv2.src.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Dtos;

public class ArtefactsDto
{
    public int ImageId {get; set;}
    public int UseCount {get; set;}

    public ArtefactsDto() { }
    public ArtefactsDto(Artefact Artefact) => 
    (ImageId, UseCount) = (Artefact.ImageId, Artefact.UseCount);
}