//Made by using scaffolding 
//Command: dotnet ef dbcontext scaffold "Name=VTAConnectionString” Npgsql.EntityFrameworkCore.PostgreSQL -o Models -f

namespace Backendv2.src.DB.Data.Models.VTAModels;

public partial class UserSetting
{
    public int UserId { get; set; }

    public bool Contrast { get; set; }

    public bool LightDarkmode { get; set; }

    public string Language { get; set; } = null!;

    public bool SentenceBar { get; set; }

    public virtual LocalUser User { get; set; } = null!;
}
