//Made by using scaffolding 
//Command: dotnet ef dbcontext scaffold "Name=VTAConnectionString” Npgsql.EntityFrameworkCore.PostgreSQL -o Models -f

namespace Backendv2.src.DB.Data.Models.VTAModels;

public partial class Artefact
{
    public int Id { get; set; }
    
    public int ImageId { get; set; }

    public int UseCount { get; set; }

    public virtual LocalImage Image { get; set; } = null!;
}
