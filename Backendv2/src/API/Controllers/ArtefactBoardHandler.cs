using Backendv2.src.API.DTOs;
using Backendv2.DB.Data;
using Microsoft.EntityFrameworkCore;
using Backendv2.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Controllers;

public class ArtefactBoardHandler
{
    //Creates an ArtefactBaord 
    public static async Task<IResult> CreateArtefactBoard(int BoardId, int ArtefactId, VtaContext Db)
    {
        //BoardId and ImageId is from the parameters. 
        //The rest is set to 1 as default 
        var ArtefactBoard = new ArtefactBoard
        {
            BoardId = BoardId,
            ArtefactId = ArtefactId,
            PosX = 1,
            PosY = 1,
            GridX = 1,
            GridY = 1
        };

        //Adds the variable ArtefactBoard to the database 
        Db.ArtefactBoards.Add(ArtefactBoard);

        //Save the changes made to the database 
        await Db.SaveChangesAsync();

        //Returns Status204NoContent response 
        return TypedResults.Ok();
    }


    // Updates the position for an artefact on the board (PosX and PosY) 
    public static async Task<IResult> UpdatePositionForAnArtefactOnABoard(int UserId, int BoardId, int ImageId, float PosX, float PosY, VtaContext Db)
    {
        //Finds the user with UserId in Boards 
        var User = await Db.Boards.FindAsync(UserId);
        if (User is null) { return TypedResults.NotFound();}

        //Finds the board and artefact from the relation
        var ArtefactBoard = await Db.ArtefactBoards.FindAsync(BoardId, ImageId);
        if (ArtefactBoard is null) { return TypedResults.NotFound();}

        //The position is set to be the same as the values from the parameter (PosX and PosY) 
        ArtefactBoard.PosX = PosX;
        ArtefactBoard.PosY = PosY;

        //Adds the variable ArtefactBoard to the database 
        Db.ArtefactBoards.Add(ArtefactBoard);

        //Save the changes to the database 
        await Db.SaveChangesAsync();

        //Returns Status200OK response 
        return TypedResults.Ok();
    }


    //Updates the grid placement for an artefact (GridX and GridY) 
    public static async Task<IResult> UpdateGridForAnArtefactOnABoard(int UserId, int BoardId, int ImageId, int GridX, int GridY, VtaContext Db)
    {
        //Finds the user with UserId in Boards 
        var User = await Db.Boards.FindAsync(UserId);
        if (User is null) { return TypedResults.NotFound();}

        //Finds the board and artefact from the relation
        var ArtefactBoard = await Db.ArtefactBoards.FindAsync(BoardId, ImageId);
        if (ArtefactBoard is null) { return TypedResults.NotFound();}

        //The grid is set to be the same as the values from the parameter (GridX and GridY) 
        ArtefactBoard.GridX = GridX;
        ArtefactBoard.GridY = GridY;

        //Adds the variable ArtefactBoard to the database 
        Db.ArtefactBoards.Add(ArtefactBoard);

        //Save the changes to the database 
        await Db.SaveChangesAsync();

        //Returns Status200OK response 
        return TypedResults.Ok();
    }


    public static async Task<IResult> DeleteArtefactFromBoard(int UserId, int BoardId, int ImageId, VtaContext Db)
    {
        //Finds the user with UserId in Boards 
        var User = await Db.Boards.FindAsync(UserId);
        if (User is null) { return TypedResults.NotFound();}

        //Finds the board and artefact from the relation
        var ArtefactBoard = await Db.ArtefactBoards.FindAsync(BoardId, ImageId);
        if (ArtefactBoard is null) { return TypedResults.NotFound();}
        
        //Deletes the ArtefactBoard relation 
        Db.ArtefactBoards.Remove(ArtefactBoard);

        //Save the changes to the database 
        await Db.SaveChangesAsync();

        //Returns Status200OK response 
        return TypedResults.Ok(); 
    }
}

