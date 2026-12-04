using Backendv2.DB.Data;
using Backendv2.DB.Data.Models.VTAModels;
using Backendv2.src.API.DTOs.userSettingsDto;

namespace  Backendv2.src.API.Controllers.UserSettingsHandler;


public class UserSettingsHandler
{
    public static async Task<IResult> GetUserSettings(int Id, VtaDevContext Db)
    {
        // Retun the user settings if the user is found in the database if not then send 404
        return await Db.UserSettings.FindAsync(Id)
            is UserSetting UserSetting
                ? TypedResults.Ok(new UserSettingsDto(UserSetting))
                : TypedResults.NotFound();
    }

    public static async Task<IResult> UpdateUserSettings(int Id, UserSettingsDto InputUsersetting, VtaDevContext Db)
    {
        // Find the user in the database and make it a variable
        var User = await Db.UserSettings.FindAsync(Id); 

        // If the user is not in the database then return 404
        if (User is null) {return TypedResults.NotFound();}


        if (InputUsersetting.Language is null)
        {
            return TypedResults.BadRequest("Language is required");
        }


        // Take the input and update only the fields that was given 
        if (InputUsersetting.Contrast != User.Contrast) { User.Contrast = InputUsersetting.Contrast; }
        if (InputUsersetting.LightDarkmode != User.LightDarkmode) { User.LightDarkmode = InputUsersetting.LightDarkmode; }
        if (InputUsersetting.Language != User.Language) { User.Language = InputUsersetting.Language; }
        if (InputUsersetting.SentenceBar != User.SentenceBar) { User.SentenceBar = InputUsersetting.SentenceBar; }


        // Save the input into the database
        await Db.SaveChangesAsync();

        // Retun 204 
        return TypedResults.NoContent();
    }
}