using Microsoft.EntityFrameworkCore;
using Xunit;
using Backendv2.DB.Data;



namespace Backendv2.src.Tests.API;

public class ArtefactBoardHandlerTests
{
    private static VtaDevContext CreateContext(string TestDatabase)
    {
        var options = new DbContextOptionsBuilder<VtaDevContext>()
           .UseInMemoryDatabase(TestDatabase)
           .Options;

        return new VtaDevContext(options);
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

