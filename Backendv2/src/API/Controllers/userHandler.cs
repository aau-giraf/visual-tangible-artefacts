// dotnet 10
using System;
using System.Net;
using System.Text;
using System.Data.Common;
using System.Globalization;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Eventing.Reader;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Cryptography.X509Certificates;

// Local
using Backendv2.DB.Data;
using Backendv2.src.API.Dtos.UserDtos;
using Backendv2.src.API.Routes.DTOs.userSettingsDto;



namespace Backendv2.src.API.Handler
{
    public class UserHandler
    {
        // Gets user the user by username and sends the req to Core if we get an error from them we send it back down
        // Note: This method assumes that the Core API uses the user ID in the URL to identify which user to retrieve.
        // Note: This method does not give the jwt token and therfore will it fail in Core
        public static async Task<IResult> GetUserByUsername(HttpClient Core, int UserId)
        {
            // Send the get request to Core.
            using HttpResponseMessage Response = await Core.GetAsync($"users/{UserId}");

            // If Core rejects the get request (e.g. 404 for user not found), pass the status and message back down.
            if (Response.IsSuccessStatusCode)
            {
                var user = await Response.Content.ReadAsStringAsync();
                return TypedResults.Ok(user);
            }

            // If the get request was unsuccessful, return the status code from Core.
            return TypedResults.StatusCode((int)Response.StatusCode);
        }

        // Creates the user and sends the req to Core if we get an error from them we send it back down
        // note: Does not work as Core dont yet have a route for creating a user, so this will always return a 404
        public static async Task<IResult> CreateUser(HttpClient Core, RegisterUserDto Request)
        {
            // Send the registration request to Core.
            using HttpResponseMessage Response = await Core.PostAsJsonAsync("users/auth/register", Request);

            // If Core rejects the registration (e.g. 400 for invalid input), pass the status and message back down.
            if (!Response.IsSuccessStatusCode)
            {
                var error = await Response.Content.ReadAsStringAsync();
                return TypedResults.Problem(error, statusCode: (int)Response.StatusCode);
            }

            // If the registration was successful, return a Created result.
            return TypedResults.Created();
        }

        // Updates the user and sends the req to Core if we get an error from them we send it back down
        // Note: This method assumes that the Core API uses the user ID in the URL to identify which user to update.
        public static async Task<IResult> UpdateUser(HttpClient Core, UpdateUserDto Request, int UserId)
        {
            // Send the update request to Core.
            using HttpResponseMessage Response = await Core.PatchAsJsonAsync($"/users/{UserId}", Request);

            // If Core rejects the update request (e.g. 400 for invalid input), pass the status and message back down.
            if (!Response.IsSuccessStatusCode)
            {
                var error = await Response.Content.ReadAsStringAsync();
                return TypedResults.Problem(error, statusCode: (int)Response.StatusCode);
            }

            // If the update was successful, return an OK result.
            return TypedResults.Ok();
        }

        // Deletes the user and sends the req to Core if we get an error from them we send it back down
        // Note: This method assumes that the Core API uses the user ID in the URL to identify which user to delete.
        public static async Task<IResult> DeleteUser(HttpClient Core, int Id)
        {
            // Send the delete request to Core.
            using HttpResponseMessage Response = await Core.DeleteAsync($"/users/{Id}");

            // If Core rejects the delete request (e.g. 404 for user not found), pass the status and message back down.
            if (!Response.IsSuccessStatusCode)
            {
                var error = await Response.Content.ReadAsStringAsync();
                return TypedResults.Problem(error, statusCode: (int)Response.StatusCode);
            }

            // If the delete was successful, return an OK result.
            return TypedResults.Ok();
        }

        // Changes the password for a specific user and sends the request to Core. If Core returns an error, it is passed back down.
        // Note: This method assumes that the Core API uses the user ID in the URL to identify which user's password to change.
        public static async Task<IResult> ChangeUserPassword(HttpClient Core, ChangeUserPasswordDto ChangeUserPasswordDto, int Id)
        {
            // Send the password change request to Core.
            using HttpResponseMessage Response = await Core.PutAsJsonAsync($"/users/{Id}/password", ChangeUserPasswordDto);

            // If Core rejects the password change (e.g. 400 for invalid input), pass the status and message back down.
            if (!Response.IsSuccessStatusCode)
            {
                var error = await Response.Content.ReadAsStringAsync();
                return TypedResults.Problem(error, statusCode: (int)Response.StatusCode);
            }

            // If the password change was successful, return an OK result.
            return TypedResults.Ok();
        }

        public static async Task<IResult> GetUserSettings(int Id, VtaDevContext Db)
        {
            return await Db.UserSettings.FindAsync(Id)
                is UserSetting UserSetting
                    ? TypedResults.Ok(UserSetting)
                    : TypedResults.NotFound();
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

        // Login user sends the req to Core and if we get an error from them we send it back down
        public static async Task<IResult> LoginUser(
            HttpClient Core, HttpContext context, LoginUserDto request)
        {
            // Forward the login credentials to Core.
            using var response = await Core.PostAsJsonAsync("users/login", request);

            // If Core rejects the login (e.g. 401 for wrong credentials), pass the status and message back down.
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return TypedResults.Problem(error, statusCode: (int)response.StatusCode);
            }

            // Core sends the JWT as a "Set-Cookie" header (cookie name: "jwt"), not in the body.
            // A response can contain several Set-Cookie headers, so TryGetValues returns a collection.
            if (response.Headers.TryGetValues("Set-Cookie", out var cookies))
            {
                // Copy each cookie header from Core's response to VTA's response, so the browser stores the cookie.
                // Append (not assign) so multiple cookies don't overwrite each other.
                foreach (var cookie in cookies)
                    context.Response.Headers.Append("Set-Cookie", cookie);
            }

            // The body only contains user info (FirstName, LastName, Username).
            // Return it as raw JSON to avoid double-encoding a string.
            var user = await response.Content.ReadAsStringAsync();
            return TypedResults.Content(user, "application/json");
        }
    }
}
