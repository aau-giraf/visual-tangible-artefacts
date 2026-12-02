// Dotnet 10
using System.Net.Http;

// local 
using Backendv2.src.API.Handler;
using Backendv2.src.API.Dtos.UserDtos;

namespace Backendv2.src.API.Routes;

public static class UsersRoutes
{
    public static RouteGroupBuilder MapUsersRoutes(this RouteGroupBuilder group)
    {
        // POST: /auth/register
        // Register a user 
        group.MapPost("/auth/register", (IHttpClientFactory factory, RegisterUserDto Request) => 
            UserHandler.CreateUser(factory.CreateClient("CoreAPI"), Request));
        
        // POST: /login
        // Login a user
        group.MapPost("/login", (IHttpClientFactory factory, HttpContext context, LoginUserDto Request) => 
            UserHandler.LoginUser(factory.CreateClient("CoreAPI"), context, Request));

        // GET: /users/{UserId}
        // Get specific user by ID
        group.MapGet("/{UserId}", (IHttpClientFactory factory, int UserId) =>
            UserHandler.GetUserByUsername(factory.CreateClient("CoreAPI"), UserId));

        // PATCH: /users/{id}
        // Update a specic user
        group.MapPatch("/{UserId}", (IHttpClientFactory factory, UpdateUserDto Request, int UserId) => 
            UserHandler.UpdateUser(factory.CreateClient("CoreAPI"), Request, UserId));

        // DELETE: /users/{id}
        // Delete a specific user
        group.MapDelete("/{UserId}", (IHttpClientFactory factory, int UserId) => 
            UserHandler.DeleteUser(factory.CreateClient("CoreAPI"), UserId));
        
        
        // PUT: /users/{id}/password
        // Specific user can change password
        group.MapPut("/{userId}/password", (IHttpClientFactory factory, ChangeUserPasswordDto Request, int userId) => 
            UserHandler.ChangeUserPassword(factory.CreateClient("CoreAPI"), Request, userId));
        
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
    