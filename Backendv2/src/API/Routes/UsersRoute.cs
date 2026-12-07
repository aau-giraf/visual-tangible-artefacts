// Dotnet 10
using System.Net.Http;

// local 
using Backendv2.src.DB.Data;
using Backendv2.src.API.Handlers;
using Backendv2.src.API.Dtos.UserDtos;


namespace Backendv2.src.API.Routes;

public static class UsersRoutes
{
    public static RouteGroupBuilder MapUsersRoutes(this RouteGroupBuilder group)
    {
        // POST: /auth/register
        // Register a user 
        group.MapPost("/auth/register", (UserHandler UserHandler, RegisterUserDto Request) => 
            UserHandler.CreateUser(Request));
        
        // POST: /login
        // Login a user
        group.MapPost("/login", (UserHandler UserHandler, HttpContext context, LoginUserDto Request) => 
            UserHandler.LoginUser(context, Request));

        // GET: /users/{UserId}
        // Get specific user by ID
        group.MapGet("/{UserId}", (UserHandler UserHandler, int UserId) =>
            UserHandler.GetUserByUsername(UserId));

        // PATCH: /users/{id}
        // Update a specic user
        group.MapPatch("/{UserId}", (UserHandler UserHandler, UpdateUserDto Request, int UserId) => 
            UserHandler.UpdateUser(Request, UserId));

        // DELETE: /users/{id}
        // Delete a specific user
        group.MapDelete("/{UserId}", (UserHandler UserHandler, int UserId) => 
            UserHandler.DeleteUser(UserId));
        
        
        // PUT: /users/{id}/password
        // Specific user can change password
        group.MapPut("/{userId}/password", (UserHandler UserHandler, ChangeUserPasswordDto Request, int userId) => 
            UserHandler.ChangeUserPassword(Request, userId));
        
        // GET: /users/{id}/settings
        // Get user settings
        group.MapGet("/{UserId}/settings", (int UserId, VtaContext Db) => (
            UserSettingsHandler.GetUserSettings(UserId, Db)
        ));
        
        // PATCH: /users/{id}/settings
        // Update user settings
        group.MapPatch("/{userId}/settings", (int UserId, UserSettingsDto InputUsersetting, VtaContext Db) => (
            UserSettingsHandler.UpdateUserSettings(UserId, InputUsersetting, Db)
        ));

        //Return group so it can be used in the program.cs file
        return group;

    }
} 
    