// dotnet 10
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

// Local
using Backendv2.DB.Data;
using Backendv2.src.API.DTOs.UserDto;
using Backendv2.src.API.DTOs.RegisterUserDto;
using Backendv2.src.API.DTOs.UpdateUserDto;
//using Backendv2.src.API.DTOs.userSettingsDto;
using Backendv2.DB.Data.Configurations;
using Backendv2.src.API.Routes.DTOs.userSettingsDto;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;


namespace Backendv2.src.API.Handler
{
    public class UserHandler
    {
        public static async Task<IResult> GetAllUsers()
        {
            return TypedResults.NoContent();

        }

        // Gets user but does not account for token
        // Todo fix so that it accunts for token or Core will not accept it
        public static async Task<IResult> GetUserByUsername(HttpClient httpClient, string Username)
        {
            using HttpResponseMessage Response = await httpClient.GetAsync($"users/{Username}");

            if (Response.IsSuccessStatusCode)
            {
                var user = await Response.Content.ReadAsStringAsync();
                return TypedResults.Ok(user);
            }

            if (Response.StatusCode is HttpStatusCode.NotFound)
            {
                return TypedResults.NotFound();
            }

            return TypedResults.StatusCode((int)Response.StatusCode);
        }

        //Create user sends the req to Core and if we get an error from them we send it back down
        public static async Task<IResult> CreateUser(HttpClient httpClient, RegisterUserDto Request)
        {   
            using HttpResponseMessage Response = await httpClient.PostAsJsonAsync("auth/register", Request);

              if (!Response.IsSuccessStatusCode)
            {
                var error = await Response.Content.ReadAsStringAsync();
                return TypedResults.Problem(error, statusCode: (int)Response.StatusCode);
            }

            return TypedResults.Created();
        }

        public static async Task<IResult> UpdateUser(HttpClient httpCient, UpdateUserDto Request)
        {
            using HttpResponseMessage Response = await httpCient.PatchAsJsonAsync("/User/", Request);

             if (!Response.IsSuccessStatusCode)
            {
                var error = await Response.Content.ReadAsStringAsync();
                return TypedResults.Problem(error, statusCode: (int)Response.StatusCode);
            }

            
            return TypedResults.Ok();
        }

        public static async Task<IResult> DeleteUser(int Id, HttpClient Core)
        {
            return TypedResults.NoContent();
        }

        public static async Task<IResult> ChangeUserPassword(int Id, UserDto UserDto, HttpClient Core)
        {
            return TypedResults.NoContent();
        }

        public static async Task<IResult> GetUserSettings(int Id, VtaDevContext Db)
        {
            return await Db.UserSettings.FindAsync(Id)
                is UserSetting UserSetting
                    ? TypedResults.Ok(UserSetting)
                    :TypedResults.NotFound();
        }

        public static async Task<IResult> UpdateUserSettings(int Id, UserSettingsDto UserSettingsDto, VtaDevContext Db)
        
        {
            var UserSetting = await Db.UserSettings.FindAsync(Id);
            if (UserSetting is null) return TypedResults.NotFound();

            UserSetting.Lightmode = UserSettingsDto.Lightmode;
            UserSetting.Darkmode = UserSettingsDto.Darkmode;
            UserSetting.Contrast = UserSettingsDto.Contrast;
            UserSetting.Language = UserSettingsDto.Language;
            UserSetting.SentenceBar = UserSettingsDto.SentenceBar;

            await Db.SaveChangesAsync();
            return TypedResults.NoContent();
        }

    }
}
