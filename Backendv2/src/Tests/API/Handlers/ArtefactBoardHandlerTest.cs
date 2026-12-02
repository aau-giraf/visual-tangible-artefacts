using Microsoft.EntityFrameworkCore;
using Xunit;
using Backendv2.DB.Data;
using Backendv2.DB.Data.Models.VTAModels;



namespace TestProject.API.Handlers; 

public class ArtefactBoardHandlerTests
{
    private static VtaContext CreateContext(string TestDatabase)
    {
        var options = new DbContextOptionsBuilder<VtaContext>()
           .UseInMemoryDatabase(TestDatabase)
           .Options;

        return new VtaContext(options);
    }


    [Fact]
    public async Task GetArtefactBoardRelation()
    {

    }

    [Fact]
    public async Task GetGridDefaultValue()
    {

    }


    [Fact]
    public async Task UpdateGrid()
    {

    }


    [Fact]
    public async Task DeleteArtefactBoardRelation()
    {

    }

}

