//Made by using scaffolding. The files in configurations started in here  
//Command: dotnet ef dbcontext scaffold "Name=VTAConnectionString” Npgsql.EntityFrameworkCore.PostgreSQL -o Models -f
using Microsoft.EntityFrameworkCore;
using Backendv2.src.DB.Data.Models.VTAModels;


namespace Backendv2.src.DB.Data;

/// <summary>
/// The VtaContext class represents the database context for the VTA (Visual Tangible Artefacts) application. 
/// It is responsible for managing the connection to the PostgreSQL database and providing access to the various entity sets (tables) 
/// defined in the application, such as Artefacts, Boards, Users, and their relationships. 
/// This class is generated using Entity Framework Core scaffolding based on the existing database schema.
/// </summary>
public partial class VtaContext : DbContext
{
    public VtaContext()
    {
    }

    public VtaContext(DbContextOptions<VtaContext> options) : base(options)
    {
    }

    public virtual DbSet<Artefact> Artefacts { get; set; }
    public virtual DbSet<ArtefactBoard> ArtefactBoards { get; set; }
    public virtual DbSet<Board> Boards { get; set; }
    public virtual DbSet<ImageVta> Images { get; set; }
    public virtual DbSet<UserVta> Users { get; set; }
    public virtual DbSet<UserSetting> UserSettings { get; set; }
    public virtual DbSet<LocalImage> LocalImages { get; set; }
    public virtual DbSet<LocalUser> LocalUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseNpgsql("Name=VTAConnectionString");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgres_fdw");
        modelBuilder.HasSequence<int>("board_id_seq");
        modelBuilder.HasSequence<int>("artefact_id_seq");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VtaContext).Assembly, t => t.Namespace == "Backendv2.src.DB.Data.Configurations.VTAConfigurations");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}