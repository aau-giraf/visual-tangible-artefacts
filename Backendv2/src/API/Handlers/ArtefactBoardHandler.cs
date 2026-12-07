//local
using Backendv2.src.DB.Data;
using Backendv2.src.API.Dtos;
using Backendv2.src.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Handlers;

/// <summary>
/// This class handles the API requests related to the ArtefactBoard entity. It provides methods for retrieving, creating, updating, and deleting ArtefactBoard records in the database.
/// </summary>
public static class ArtefactBoardHandler
{
    // Get an ArtefactBoard by its BoardId and ArtefactId
    /// <summary>
    /// Gets an ArtefactBoard by its BoardId and ArtefactId.
    /// </summary>
    /// <param name="BoardId"></param>
    /// <param name="ArtefactId"></param>
    /// <param name="Db"></param>
    /// <returns> Returns the ArtefactBoard data </returns>
    public static async Task<IResult> GetArtefactBoard(int BoardId, int ArtefactId, VtaContext Db)
    {
        //Finds the board and artefact from the relation
        var ArtefactBoard = await Db.ArtefactBoards.FindAsync(BoardId, ArtefactId);
        if (ArtefactBoard is null) { return TypedResults.NotFound(); }
        //Returns Status200OK response with the ArtefactBoard data
        return TypedResults.Ok(new ArtefactBoardDto(ArtefactBoard));
    }

    //Creates an ArtefactBaord 
    /// <summary>
    /// Creates a new ArtefactBoard with the specified BoardId and ArtefactId. The position and grid values are set to default values of 1.
    /// </summary>
    /// <param name="BoardId"></param>
    /// <param name="ArtefactId"></param>
    /// <param name="Db"></param>
    /// <returns> Returns the created ArtefactBoard data </returns>
    public static async Task<IResult> CreateArtefactBoard(int BoardId, int ArtefactId, VtaContext Db)
    {
        // Check if the ArtefactBoard already exists
        var existingArtefactBoard = await Db.ArtefactBoards.FindAsync(BoardId, ArtefactId);
        if (existingArtefactBoard != null) { return TypedResults.Conflict(); }

        //BoardId and ArtefactId is from the parameters. 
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
    /// <summary>
    /// Updates the position (PosX and PosY) for an artefact on a board. 
    /// It first checks if the user exists, then retrieves the ArtefactBoard relation and updates its position values. 
    /// Finally, it saves the changes to the database.
    /// </summary>
    /// <param name="UserId"></param>
    /// <param name="BoardId"></param>
    /// <param name="ArtefactId"></param>
    /// <param name="PosX"></param>
    /// <param name="PosY"></param>
    /// <param name="Db"></param>
    /// <returns> Returns the updated ArtefactBoard data </returns>
    public static async Task<IResult> UpdatePositionForAnArtefactOnABoard(int UserId, int BoardId, int ArtefactId, float PosX, float PosY, VtaContext Db)
    {
        //Finds the user with UserId in Boards 
        var User = await Db.Boards.FindAsync(UserId);
        if (User is null) { return TypedResults.NotFound();}

        //Finds the board and artefact from the relation
        var ArtefactBoard = await Db.ArtefactBoards.FindAsync(BoardId, ArtefactId);
        if (ArtefactBoard is null) { return TypedResults.NotFound();}

        //The position is set to be the same as the values from the parameter (PosX and PosY) 
        ArtefactBoard.PosX = PosX;
        ArtefactBoard.PosY = PosY;

        //Save the changes to the database 
        await Db.SaveChangesAsync();

        //Returns Status200OK response 
        return TypedResults.Ok();
    }


    //Updates the grid placement for an artefact (GridX and GridY) 
    /// <summary>
    /// Updates the grid placement (GridX and GridY) for an artefact on a board.
    /// </summary>
    /// <param name="UserId"></param>
    /// <param name="BoardId"></param>
    /// <param name="ArtefactId"></param>
    /// <param name="GridX"></param>
    /// <param name="GridY"></param>
    /// <param name="Db"></param>
    /// <returns> Returns the updated ArtefactBoard data </returns>
    public static async Task<IResult> UpdateGridForAnArtefactOnABoard(int UserId, int BoardId, int ArtefactId, int GridX, int GridY, VtaContext Db)
    {
        //Finds the user with UserId in Boards 
        var User = await Db.Boards.FindAsync(UserId);
        if (User is null) { return TypedResults.NotFound();}

        //Finds the board and artefact from the relation
        var ArtefactBoard = await Db.ArtefactBoards.FindAsync(BoardId, ArtefactId);
        if (ArtefactBoard is null) { return TypedResults.NotFound();}

        //The grid is set to be the same as the values from the parameter (GridX and GridY) 
        ArtefactBoard.GridX = GridX;
        ArtefactBoard.GridY = GridY;

        //Save the changes to the database 
        await Db.SaveChangesAsync();

        //Returns Status200OK response 
        return TypedResults.Ok();
    }


    //Deletes an artefact from a board by removing the corresponding ArtefactBoard relation from the database.
    /// <summary>
    /// Deletes an artefact from a board by removing the corresponding ArtefactBoard relation from the database.
    /// </summary>
    /// <param name="UserId"></param>
    /// <param name="BoardId"></param>
    /// <param name="ArtefactId"></param>
    /// <param name="Db"></param>
    /// <returns> Returns a result indicating the outcome of the operation </returns>
    public static async Task<IResult> DeleteArtefactFromBoard(int UserId, int BoardId, int ArtefactId, VtaContext Db)
    {
        //Finds the user with UserId in Boards 
        var User = await Db.Boards.FindAsync(UserId);
        if (User is null) { return TypedResults.NotFound();}

        //Finds the board and artefact from the relation
        var ArtefactBoard = await Db.ArtefactBoards.FindAsync(BoardId, ArtefactId);
        if (ArtefactBoard is null) { return TypedResults.NotFound();}
        
        //Deletes the ArtefactBoard relation 
        Db.ArtefactBoards.Remove(ArtefactBoard);

        //Save the changes to the database 
        await Db.SaveChangesAsync();

        //Returns Status200OK response 
        return TypedResults.Ok(); 
    }

}