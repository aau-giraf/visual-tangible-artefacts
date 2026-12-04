// dotnet 10
using System;
using System.Text;
using System.Data.Common;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Http.HttpResults;

// local
using Backendv2.src.DB.Data;
using Backendv2.src.API.Dtos;


namespace Backendv2.src.API.Handlers
{
    public class ArtefactHandler
    {
        
        // Get specific artefact for a board.
        public static async Task<IResult> GetArtefact(int artefactId, int boardId, VtaContext db)
        {
            
            var artefact = await db.Artefacts.FindAsync(artefactId);
            //Checks if a relation between an artefact and board exists.
            bool exists = await db.ArtefactBoards
                .AnyAsync(artefactBoard => artefactBoard.BoardId == boardId && artefactBoard.ArtefactId == artefactId);

            if (artefact != null && exists){

                return TypedResults.Ok(new ArtefactsDto(artefact));
            } else {
                return TypedResults.NotFound();
            }
        }

        // Gets all artefacts belonging to a board.
        public static async Task<IResult> GetAllArtefacts(int boardId, VtaContext db)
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