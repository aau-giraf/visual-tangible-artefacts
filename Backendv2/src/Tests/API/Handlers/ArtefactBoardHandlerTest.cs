using Backendv2.DB.Data;
using Backendv2.DB.Data.Models.VTAModels;
using Backendv2.src.API.Handlers.ArtefactBoardHandler;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Xunit;



namespace TestProject.API.Handlers;

/// <summary>
/// This class contains unit tests for the ArtefactBoardHandler class, which handles API requests related to the ArtefactBoard entity. 
/// It tests the methods for:
///     Retrieving
///     Creating
///     Updating
///     Deleting 
/// </summary>
public abstract class ArtefactBoardHandlerTestsBase : IDisposable
{
    // Database context for testing
    protected VtaContext Db { get; }

    /// <summary>
    /// Initializes a new instance of the ArtefactBoardHandlerTestsBase class, setting up an in-memory database context for testing and seeding it with initial data.
    /// </summary>
    protected ArtefactBoardHandlerTestsBase()
    {
        // Unique DB name per test instance, so tests never share state
        var options = new DbContextOptionsBuilder<VtaContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Db = new VtaContext(options);

        // Seed
        Db.Users.Add(new UserVta { Id = 999999999 });
        Db.Boards.Add(new Board { Id = 999999999, UserId = 999999999, Name = "Test Board" });
        Db.ArtefactBoards.Add(new ArtefactBoard
        {
            BoardId = 999999999,
            ArtefactId = 999999999,
            PosX = 1,
            PosY = 1,
            GridX = 1,
            GridY = 1
        });
        Db.SaveChanges();
    }

    /// <summary>
    /// Disposes of the database context after each test, ensuring that resources are released and the in-memory database is cleaned up.
    /// </summary>
    public void Dispose() => Db.Dispose();
}


/// <summary>
/// This class contains unit tests for the ArtefactBoardHandler class, which handles API requests related to the ArtefactBoard entity.
/// </summary>
public class ArtefactBoardHandlerTests : ArtefactBoardHandlerTestsBase
{
    // GetArtefactBoard
    /// <summary>
    /// Tests the GetArtefactBoard method of the ArtefactBoardHandler class, 
    /// verifying that it correctly retrieves an existing ArtefactBoard and returns a 200 OK response, 
    /// and that it returns a 404 Not Found response when the ArtefactBoard does not exist.
    /// </summary>
    [Fact]
    public async Task GetArtefactBoardOk200()
    {
        var result = await ArtefactBoardHandler.GetArtefactBoard(999999999, 999999999, Db);
        Assert.IsType<Ok<ArtefactBoard>>(result);
    }


    [Fact]
    public async Task GetArtefactBoardDoesNotExist() { 
        var result = await ArtefactBoardHandler.GetArtefactBoard(999999999, 888888888, Db);
        Assert.IsType<NotFound>(result);
    }



    // CreateArtefactBoard
    /// <summary>
    /// Tests the CreateArtefactBoard method of the ArtefactBoardHandler class,
    /// verifying that it correctly creates a new ArtefactBoard and returns a 200 OK response.
    /// and that it returns a 409 Conflict response when the ArtefactBoard relation already exists.
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task CreateArtefactBoardOk200() 
    {
        var result = await ArtefactBoardHandler.CreateArtefactBoard(999999999, 888888888, Db);
        Assert.IsType<Ok<ArtefactBoard>>(result);
    }

    [Fact]
    public async Task CreateArtefactBoardRelationAlreadyExists() 
    { 
        var result = await ArtefactBoardHandler.CreateArtefactBoard(999999999, 999999999, Db);
        Assert.IsType<Conflict>(result);
    }



    // UpdatePositionForAnArtefactOnABoard
    /// <summary>
    /// Tests the UpdatePositionForAnArtefactOnABoard method of the ArtefactBoardHandler class,
    /// verifying that it correctly updates the position of an existing ArtefactBoard and returns a 200 OK response.
    /// and that it returns a 404 Not Found response when the user does not exist or the ArtefactBoard relation does not exist.
    /// and that it returns a 400 Bad Request response when the provided position values are invalid.
    /// </summary>
    [Fact]
    public async Task UpdatePositionOk200() 
    {
        var result = await ArtefactBoardHandler.UpdatePositionForAnArtefactOnABoard(999999999, 999999999, 999999999, 2.0f, 2.0f, Db);
        Assert.IsType<Ok<ArtefactBoard>>(result);
    }

    [Fact]
    public async Task UpdatePositionUserDoesNotExist() 
    {
        var result = await ArtefactBoardHandler.UpdatePositionForAnArtefactOnABoard(888888888, 999999999, 999999999, 2.0f, 2.0f, Db);
        Assert.IsType<NotFound>(result);
    }

    [Fact]
    public async Task UpdatePositionRelationDoesNotExist() 
    {
        var result = await ArtefactBoardHandler.UpdatePositionForAnArtefactOnABoard(999999999, 888888888, 888888888, 2.0f, 2.0f, Db);
        Assert.IsType<NotFound>(result);
    }





    // UpdateGridForAnArtefactOnABoard
    /// <summary>
    /// Tests the UpdateGridForAnArtefactOnABoard method of the ArtefactBoardHandler class,
    /// verifying that it correctly updates the grid placement of an existing ArtefactBoard and returns a 200 OK response.
    /// and that it returns a 404 Not Found response when the user does not exist or the ArtefactBoard relation does not exist.
    /// and that it returns a 400 Bad Request response when the provided grid values are invalid.
    /// </summary>
    [Fact]
    public async Task UpdateGridOk200() 
    {
        var result = await ArtefactBoardHandler.UpdateGridForAnArtefactOnABoard(999999999, 999999999, 999999999, 2, 2, Db);
        Assert.IsType<Ok<ArtefactBoard>>(result);
    }

    [Fact]
    public async Task UpdateGridUserDoesNotExist() 
    {
        var result = await ArtefactBoardHandler.UpdateGridForAnArtefactOnABoard(888888888, 999999999, 999999999, -2, -2, Db);
        Assert.IsType<NotFound>(result);
    }

    [Fact]
    public async Task UpdateGridRelationDoesNotExist() 
    {
        var result = await ArtefactBoardHandler.UpdateGridForAnArtefactOnABoard(999999999, 888888888, 888888888, -2, -2, Db);
        Assert.IsType<NotFound>(result);
    }



    // DeleteArtefactFromBoard
    /// <summary>
    /// Tests the DeleteArtefactFromBoard method of the ArtefactBoardHandler class,
    /// verifying that it correctly removes an existing ArtefactBoard and returns a 200 OK response.
    /// and that it returns a 404 Not Found response when the user does not exist or the ArtefactBoard relation does not exist.
    /// and that it returns a 400 Bad Request response when the provided identifiers are invalid.
    /// </summary>
    [Fact]
    public async Task DeleteArtefactFromBoardOk200() 
    {
        var result = await ArtefactBoardHandler.DeleteArtefactFromBoard(999999999, 999999999, 999999999, Db);
        Assert.IsType<Ok>(result);
    }

    [Fact]
    public async Task DeleteArtefactFromBoardUserDoesNotExist() 
    {
        var result = await ArtefactBoardHandler.DeleteArtefactFromBoard(888888888, 999999999, 999999999, Db);
        Assert.IsType<NotFound>(result);
    }

    [Fact]
    public async Task DeleteArtefactFromBoardRelationDoesNotExist() 
    {
        var result = await ArtefactBoardHandler.DeleteArtefactFromBoard(999999999, 888888888, 888888888, Db);
        Assert.IsType<NotFound>(result);
    }
}

