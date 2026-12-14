// dotnet 10
using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;

//local
using Backendv2.src.DB.Data;
using Backendv2.src.API.Dtos;
using Backendv2.src.API.Handlers;
using Backendv2.src.DB.Data.Models.VTAModels;

//Backendv2/src/Tests/Test.csproj
namespace Tests.API.Handlers;

public class ArtefactHandlerTests
{
    private static VtaContext CreateContext(string TestDatabase)
    {
        var options = new DbContextOptionsBuilder<VtaContext>()
           .UseInMemoryDatabase(TestDatabase)
           .Options;

        return new VtaContext(options);
    }

//Tests for GetArtefact

    [Fact]
    //Test if an artefact for a board exists.
    public async Task getArtefact_returnOK()
    {
        using var db = CreateContext("TestDatabase0");
    
        db.Boards.Add(new Board
    {
        Id = 4,
        UserId = 1,
        Name = "My Board"
    });

        db.Artefacts.Add(new Artefact
    {
        Id = 7,
        ImageId = 3,
        UseCount = 3
    });

        db.ArtefactBoards.Add(new ArtefactBoard
    {
        BoardId = 4,
        ArtefactId = 7
    });

        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await ArtefactHandler.GetArtefact(7, 4, db);
        var artefact = Assert.IsType<Ok<ArtefactsDto>>(result);
        Assert.Equal(3, artefact.Value!.ImageId);
        Assert.Equal(3, artefact.Value!.UseCount);
    }

    [Fact]
    //Test if artefact and board dont exist.
    public async Task getArtefact_returnNotFound()
    {
           using var db = CreateContext("TestDatabase1");
           var result = await ArtefactHandler.GetArtefact(11, 6 , db);
           Assert.IsType<NotFound>(result);
    }

    [Fact]
    //Test if an artefact exists, but no relation to a board.
    public async Task getArtefact_returnNotFoundNORelation()
    {
        using var db = CreateContext("TestDatabase2");

        db.Artefacts.Add(new Artefact
    {
        Id = 8,
        ImageId = 7,
        UseCount = 3
    });

        db.Boards.Add(new Board
    {
        Id = 4,
        UserId = 1,
        Name = "My Board"
    });

        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await ArtefactHandler.GetArtefact(8, 4, db);
        Assert.IsType<NotFound>(result);
    }

    //Tests for GetAllArtefacts

    [Fact]
    //Test if it gets all artefacts for a board.
    public async Task getAllartefacts_returnOk()

    {
        using var db =  CreateContext("TestDatabase3");

               db.Artefacts.AddRange(

                new Artefact {Id = 1, ImageId = 1, UseCount = 2},

                new Artefact {Id = 2, ImageId = 2, UseCount = 3},

                new Artefact {Id = 3, ImageId = 3, UseCount = 4},

                new Artefact {Id = 4, ImageId = 4, UseCount = 5}
               );

               db.Boards.AddRange(

                new Board {Id = 9, UserId = 8, Name = "Board1"},

                new Board {Id = 7, UserId = 6, Name = "Board2"}
               );

               db.ArtefactBoards.AddRange(

                new ArtefactBoard {BoardId = 9, ArtefactId = 1},

                new ArtefactBoard {BoardId = 9, ArtefactId = 2},

                new ArtefactBoard {BoardId = 7, ArtefactId = 1},

                new ArtefactBoard {BoardId = 9, ArtefactId = 3}
               );

        await db.SaveChangesAsync(TestContext.Current.CancellationToken);


        var results = await ArtefactHandler.GetAllArtefacts(9, db);
        var artefacts = Assert.IsType<Ok<List<ArtefactsDto>>>(results);
        Assert.Equal(4, artefacts.Value!.Count);         
    }
}