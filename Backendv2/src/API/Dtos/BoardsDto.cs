using Backendv2.src.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Dtos;

public class BoardsDto
{
    public string Name { get; set; } = string.Empty;

    public BoardsDto() { }
    public BoardsDto(Board Board) =>
    (Name) = (Board.Name);
}