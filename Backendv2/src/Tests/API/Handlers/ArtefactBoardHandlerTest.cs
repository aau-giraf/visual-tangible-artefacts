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
    public async Task GetArtefactBoard_ReturnsOk_WhenRelationExists() { }

    [Fact]
    public async Task GetArtefactBoard_ReturnsNotFound_WhenRelationDoesNotExist() { }



    // CreateArtefactBoard
    [Fact]
    public async Task CreateArtefactBoard_PersistsRelation_WithDefaultPositionAndGrid() { }

    [Fact]
    public async Task CreateArtefactBoard_Throws_WhenRelationAlreadyExists() { }



    // UpdatePositionForAnArtefactOnABoard
    [Fact]
    public async Task UpdatePosition_UpdatesPosXAndPosY_WhenUserAndRelationExist() { }

    [Fact]
    public async Task UpdatePosition_ReturnsNotFound_WhenUserDoesNotExist() { }

    [Fact]
    public async Task UpdatePosition_ReturnsNotFound_WhenRelationDoesNotExist() { }

    [Fact]
    public async Task UpdatePosition_DoesNotChangeOtherRelations() { }




    // UpdateGridForAnArtefactOnABoard
    [Fact]
    public async Task UpdateGrid_UpdatesGridXAndGridY_WhenUserAndRelationExist() { }

    [Fact]
    public async Task UpdateGrid_ReturnsNotFound_WhenUserDoesNotExist() { }

    [Fact]
    public async Task UpdateGrid_ReturnsNotFound_WhenRelationDoesNotExist() { }



    // DeleteArtefactFromBoard
    [Fact]
    public async Task DeleteArtefactFromBoard_RemovesRelation_WhenUserAndRelationExist() { }

    [Fact]
    public async Task DeleteArtefactFromBoard_ReturnsNotFound_WhenUserDoesNotExist() { }

    [Fact]
    public async Task DeleteArtefactFromBoard_ReturnsNotFound_WhenRelationDoesNotExist() { }

    [Fact]
    public async Task DeleteArtefactFromBoard_DoesNotRemoveOtherRelations() { }

}

