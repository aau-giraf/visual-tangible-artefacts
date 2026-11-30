// Dotnet
using System.Net.Http;

// local 
using Backendv2.src.API.Handler;
using Backendv2.DB.Data;
using Backendv2.src.API.DTOs.RegisterUserDto;


namespace Backendv2.src.API.Routes.Users;


public static class usersRoutes
{
    public static RouteGroupBuilder MapUsersRoutes(this RouteGroupBuilder group)
    {
        // GET: /users
        // Get all users
        // TODO : Implement logic to get all users
        //group.MapGet("/", () => UserController.GetAllUsers(Db));

        // POST: users/auth/register
        // Register a user 
        group.MapPost("/auth/register", (IHttpClientFactory factory, RegisterUserDto Request) => UserHandler.CreateUser(factory.CreateClient("CoreAPI"), Request));
        
        // GET: /users/{username}
        // Get specific user by username
        group.MapGet("/{Username}", (string Username, IHttpClientFactory factory) =>
            UserHandler.GetUserByUsername(factory.CreateClient("CoreAPI"), Username));

        // PATCH: /users/{id}
        // Update a specic user
        // TODO : implement logic to update a specific user
        group.MapPatch("/{userId}", (int userId) => "controller");

         // DELETE: /users/{id}
        // Delete a specific user
        // TODO : implement logic to delete specific user
        group.MapDelete("/{userId}", (int userId) => "controller.Delete(userId)");
        
        
        // PUT: /users/{id}/password
        // Specific user can change password
        // TODO : implement lofic so specific user can change password
        group.MapPut("/{userId}/password", (int userId) => "controller");
        
        // GET: /users/{id}/settings
        // Get user settings
        // TODO : implement logic to get user settings
        group.MapGet("/{userId}/settings", (int userId) => "controller");
        
        // PATCH: /users/{id}/settings
        // Update user settings
        // TODO : implement logic to ubdate user settings
        group.MapPatch("/{userId}/settings", (int userId) => "controller");

        //Return group so it can be used in the program.cs file
        return group;

    }
} 
    