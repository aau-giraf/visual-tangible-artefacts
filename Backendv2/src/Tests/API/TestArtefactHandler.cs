using Xunit;
using Microsoft.EntityFrameworkCore;
using Backendv2.DB.Data.Models.VTAModels;
using Backendv2.src.API.Controllers.ArtefactHandler;
using Backendv2.src.API.Routes.DTOs.ArtefactsDto; 
using Microsoft.AspNetCore.Http.HttpResults;

//Backendv2/src/Tests/TestProject.csproj
namespace Tests;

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
    public async Task getArtefact_returnAnArtefact()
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

        await db.SaveChangesAsync();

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
    public async Task getArtefact_returnNotFoundMissingBoard()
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

        await db.SaveChangesAsync();

        var result = await ArtefactHandler.GetArtefact(8, 4, db);
        Assert.IsType<NotFound>(result);
    }

    //Tests for GetAllArtefacts

    [Fact]
    //Test if it gets all artefacts for a board.
    public async Task getAllartefacts_returnOk()

    {
           using var db =  CreateContext("TestDatabase4");
               db.Artefacts.AddRange(

                new Artefact {Id = 0, ImageId = 1, UseCount = 2},

                new Artefact {Id = 1, ImageId = 2, UseCount = 3},

                new Artefact {Id = 2, ImageId = 3, UseCount = 4}
               );

               db.ArtefactBoards.AddRange(

                new ArtefactBoard {BoardId = 2, ArtefactId = 1},

                new ArtefactBoard {BoardId = 3, ArtefactId = 2},

                new ArtefactBoard {BoardId = 4, ArtefactId = 3}
               );

        await db.SaveChangesAsync();


          var results = await ArtefactHandler.GetAllArtefacts();
          var artefacts = Assert.IsType<Ok<List<ArtefactsDto>>>(results);
          Assert.Equal(2, artefacts.Value!.Count);
              
    }













}