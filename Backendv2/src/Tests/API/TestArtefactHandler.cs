using Xunit;
using Microsoft.EntityFrameworkCore;
using Backendv2.DB.Data;
using Backendv2.src.API.Controllers.ArtefactHandler;
using Backendv2.src.API.Routes.DTOs.ArtefactsDto; 
using Microsoft.AspNetCore.Http.HttpResults;

//Backendv2/src/Tests/TestProject.csproj
namespace Tests;

public class ArtefactHandlerTests
{
    private static VtaDevContext CreateContext(string TestDatabase)
    {
        var options = new DbContextOptionsBuilder<VtaDevContext>()
           .UseInMemoryDatabase(TestDatabase)
           .Options;

        return new TestVtaDevContext(options);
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
        ImageId = 7,
        UseCount = 3
    });

        db.ArtefactBoards.Add(new ArtefactBoard
    {
        BoardId = 4,
        ImageId = 7
    });

     await db.SaveChangesAsync();

     var result = await ArtefactHandler.GetArtefact(7, 4, db);
     var artefact = Assert.IsType<Ok<ArtefactsDto>>(result);
     Assert.Equal(7, artefact.Value!.ImageId);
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
        ImageId = 7,
        UseCount = 3
    });

        db.ArtefactBoards.Add(new ArtefactBoard
    {
        BoardId = 9,
        ImageId = 8
    });

        db.Boards.Add(new Board
    {
        Id = 4,
        UserId = 1,
        Name = "My Board"
    });


        await db.SaveChangesAsync();

        var result = await ArtefactHandler.GetArtefact(8, 7, db);
        Assert.IsType<NotFound>(result);
    }

    [Fact]
    //Test if an artefact does not exist for and existing board.
    public async Task getArtefact_returnNotFoundMissingArtefact()
    {
        using var db = CreateContext("TestDatabase3");

            db.Boards.Add(new Board
        {
            Id = 4,
            UserId = 1,
            Name = "My Board"
        });

            db.ArtefactBoards.Add(new ArtefactBoard
        {
            BoardId = 4,
            ImageId = 8
        });

        await db.SaveChangesAsync();

        var result = await ArtefactHandler.GetArtefact(4, 7, db);
        Assert.IsType<NotFound>(result);
    }


    //Tests for GetAllArtefacts

    [Fact]
    //Test if it gets all artefacts for a board.
    public async Task getAllartefacts_returnOk()

    {
           using var db =  CreateContext("TestDatabase4");
               db.Artefacts.AddRange(

                new Artefact {ImageId = 1, UseCount = 2},

                new Artefact {ImageId = 2, UseCount = 3},

                new Artefact {ImageId = 3, UseCount = 4}
               );

               db.ArtefactBoards.AddRange(

                new ArtefactBoard {BoardId = 2, ImageId = 1},

                new ArtefactBoard {BoardId = 3, ImageId = 2},

                new ArtefactBoard {BoardId = 4, ImageId = 3}
               );

        await db.SaveChangesAsync();


          var results = await ArtefactHandler.GetAllArtefacts();
          var artefacts = Assert.IsType<Ok<List<ArtefactsDto>>>(results);
          Assert.Equal(2, artefacts.Value!.Count);
              
    }













}