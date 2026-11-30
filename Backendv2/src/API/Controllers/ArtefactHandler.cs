using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

using Backendv2.src.API.Routes.DTOs.ArtefactsDto;
using System.Runtime.CompilerServices;
using Backendv2.DB.Data;


namespace Backendv2.src.API.Controllers.ArtefactHandler
{
    public class ArtefactHandler
    {
        
        // Get specific artefact for a board.
        public static async Task<IResult> GetArtefact(int imageId, int boardId, VtaDevContext db)
        {
            
            var artefact = await db.Artefacts.FindAsync(imageId);
            //Checks if a relation between an artefact and board exists.
            bool artefactsBoard = await db.ArtefactBoards
                .AnyAsync(artefactBoard => artefactBoard.BoardId == boardId && artefactBoard.ImageId == imageId);

            if (artefact != null && artefactsBoard == true){

                return TypedResults.Ok(new ArtefactsDto(artefact));
            } else {
                return TypedResults.NotFound();
            }
        }

        // Gets all artefacts belonging to a board.
        public static async Task<IResult> GetAllArtefacts(int boardId, VtaDevContext db)
        {
    
            var artefacts = await db.Artefacts
                .Where (artefact => db.ArtefactBoards
                .Any())
                .Select (artefact => new ArtefactsDto(artefact))
                .ToListAsync(); 
           
            if (artefacts != null)
            {
                return TypedResults.Ok(artefacts);
            } else {
                return TypedResults.NotFound();
            }
        }
    }
}