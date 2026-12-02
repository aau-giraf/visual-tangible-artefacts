namespace Backendv2.src.API.Routes.artefacts;

using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Backendv2.DB.Data.Models.VTAModels;
using Backendv2.src.API.Controllers.ArtefactHandler;

public static class artefactRoutes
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