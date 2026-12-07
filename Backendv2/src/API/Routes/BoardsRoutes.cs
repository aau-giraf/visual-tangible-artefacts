// local
using Backendv2.src.API.Handlers;

namespace Backendv2.src.API.Routes;


public static class BoardsRoutes
{
    public static RouteGroupBuilder MapBoardsRoutes(this RouteGroupBuilder group)
    {
        //Get all boards for a user
        //TODO : Implement logic to get all boards for a user
        //group.MapGet("/", () => "Hello from Boards!");
        group.MapGet("/", BoardsHandler.GetAllBoards);


        //Get a specific board by id
        //TODO : Implement logic to get a specific board by id
        //group.MapGet("/{boardId}", (int boardId) => $"Hello from Boards with id: {boardId}");
        group.MapGet("/{boardId}", BoardsHandler.GetBoard);
        //Create a new board for a user
        //TODO : Implement logic to create a new board for a user
        //group.MapPost("/", () => "Hello from Boards POST!");

         group.MapPost("/", BoardsHandler.NewBoard);


        //return the group so that it can be used in the Program.cs file
        return group;
    }
}