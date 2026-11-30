using Microsoft.EntityFrameworkCore;
using Backendv2.DB.Data;

namespace Tests;
public class TestVtaDevContext : VtaDevContext
{
    public TestVtaDevContext(DbContextOptions<VtaDevContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Inherit propurties from VtaDevContext.
        base.OnModelCreating(modelBuilder);

        //Adds primary key to artefactBoard for testing.
        modelBuilder.Entity<ArtefactBoard>()
            .HasKey(artefactBoard => new { artefactBoard.BoardId, artefactBoard.ImageId });
    }
}