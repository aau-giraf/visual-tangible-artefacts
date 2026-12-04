//Made by using scaffolding. Started in VtaContext. Have been mordified so it can be in separate files 
//Command: dotnet ef dbcontext scaffold "Name=VTAConnectionString” Npgsql.EntityFrameworkCore.PostgreSQL -o Models -f
using Backendv2.src.DB.Data.Models.VTAModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backendv2.src.DB.Data.Configurations.VTAConfigurations;

public class ImageConfiguration : IEntityTypeConfiguration<ImageVta>
{
    public void Configure(EntityTypeBuilder<ImageVta> entity)
    {
        entity.HasKey(e => e.Id); // needed as FK principal
        entity.ToTable("image");
        entity.Property(e => e.Id).HasColumnName("id");
    }
}