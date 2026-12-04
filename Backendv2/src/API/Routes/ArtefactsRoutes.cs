// dotnet 10
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;

// local
using Backendv2.src.DB.Data;
using Backendv2.src.API.Handlers;


namespace Backendv2.src.API.Routes;


public static class ArtefactRoutes
{
    public static RouteGroupBuilder MapArtefactRoutes(this RouteGroupBuilder group)
    {

    // GET /users/{id}/boards/{id}/images/{id}
    // gets an artefact for a board 
      group.MapGet("/{imageId}", async(int artefactId, int boardId, VtaContext db) => {
        await ArtefactHandler.GetArtefact(artefactId, boardId, db);
        });

    // GET /users/{id}/boards/{id}/images
    // gets all artefact for a board
      group.MapGet("/", async(int imageId, int boardId, VtaContext db) =>
      {
        await ArtefactHandler.GetAllArtefacts(boardId, db);
      });

      return group;
    }
}