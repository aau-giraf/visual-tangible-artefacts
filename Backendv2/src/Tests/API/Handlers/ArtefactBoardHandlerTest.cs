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


    // GetArtefactBoard
    [Fact]
    public async Task GetArtefactBoardOk200() { }

    [Fact]
    public async Task GetArtefactBoardDoesNotExist() { }



    // CreateArtefactBoard
    [Fact]
    public async Task CreateArtefactBoardOk200() { }

    [Fact]
    public async Task CreateArtefactBoardRelationAlreadyExists() { }



    // UpdatePositionForAnArtefactOnABoard
    [Fact]
    public async Task UpdatePositionOk200() { }

    [Fact]
    public async Task UpdatePositionUserDoesNotExist() { }

    [Fact]
    public async Task UpdatePositionRelationDoesNotExist() { }





    // UpdateGridForAnArtefactOnABoard
    [Fact]
    public async Task UpdateGridOk200() { }

    [Fact]
    public async Task UpdateGridUserDoesNotExist() { }

    [Fact]
    public async Task UpdateGridRelationDoesNotExist() { }



    // DeleteArtefactFromBoard
    [Fact]
    public async Task DeleteArtefactFromBoardOk200() { }

    [Fact]
    public async Task DeleteArtefactFromBoardUserDoesNotExist() { }

    [Fact]
    public async Task DeleteArtefactFromBoardRelationDoesNotExist() { }
}

