namespace Backendv2.src.API.Routes;

using Backendv2.src.API.Handlers.ArtefactBoardHandler;
using Microsoft.AspNetCore.Routing;


public static class ArtefactBoardRoutes
{
    //localhost:8080/artefactboards
    /// <summary>
    /// Maps the routes for the ArtefactBoard endpoints.
    /// </summary>
    /// <param name="group"></param>
    /// <returns> Returns the updated route group builder </returns>
    public static RouteGroupBuilder MapArtefactBoardRoutes(this RouteGroupBuilder group)
    {
        group.MapGet("get/{boardId}/{artefactId}", ArtefactBoardHandler.GetArtefactBoard);
        group.MapPost("create/{boardId}/{artefactId}", ArtefactBoardHandler.CreateArtefactBoard);
        group.MapPut("update/{userId}/{boardId}/{artefactId}/position", ArtefactBoardHandler.UpdatePositionForAnArtefactOnABoard);
        group.MapPut("update/{userId}/{boardId}/{artefactId}/grid", ArtefactBoardHandler.UpdateGridForAnArtefactOnABoard);
        group.MapDelete("delete/{userId}/{boardId}/{artefactId}", ArtefactBoardHandler.DeleteArtefactFromBoard);

        return group;
    }
}


