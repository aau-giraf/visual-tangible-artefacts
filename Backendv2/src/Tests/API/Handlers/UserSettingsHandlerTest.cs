// dotnet 10
using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;

// local
using Backendv2.src.DB.Data;
using Backendv2.src.API.Handlers;
using Backendv2.src.API.Dtos.UserDtos;
using Backendv2.src.DB.Data.Models.VTAModels;


namespace Tests.API.Handlers;

public class UserSettingsHandlerTests
{
    // Each test gets its own isolated in-memory database
    private static VtaContext CreateContext(string TestDb)
    {
        var options = new DbContextOptionsBuilder<VtaContext>()
            .UseInMemoryDatabase(TestDb)
            .Options;
        return new VtaContext(options);
    }

    // Add the usersettings contex to then db
    private static async Task SeedAsync(string TestDb, UserSetting Setting)
    {
        using var db = CreateContext(TestDb);
        db.UserSettings.Add(Setting);
        await db.SaveChangesAsync();
    }

    // Test for if a user exists in the database
    [Fact]
    public async Task GetUserSettingsUserExists()
    {
        // Create the in-memory database with data
        var TestDb = Guid.NewGuid().ToString();
        await SeedAsync(TestDb, new UserSetting { UserId = 1, LightDarkmode = true, Language = "da" });

        // Set the db and result up with the function we want to test
        using var Db = CreateContext(TestDb);
        var Result = await UserSettingsHandler.GetUserSettings(1, Db);

        // Check that we get the right code and data back
        var Ok = Assert.IsType<Ok<UserSettingsDto>>(Result);
        Assert.NotNull(Ok.Value);
        Assert.Equal("da", Ok.Value.Language);
    }

    // Test for if a user dont exists in the database
    [Fact]
    public async Task GetUserSettingsUserDontExists()
    {
        // Create the in-memory database
        using var Db = CreateContext(Guid.NewGuid().ToString());

        //result up with the function we want to test and the user 999 (that dont exists)
        var Result = await UserSettingsHandler.GetUserSettings(999, Db);

        // Checks if we get the notfound respones back
        Assert.IsType<NotFound>(Result);
    }

    // Test for if a user dont exists in the database
    [Fact]
    public async Task UpdateUserSettingsUserDontExists()
    {
        // Create the in-memory database
        using var Db = CreateContext(Guid.NewGuid().ToString());

        // Setup the result up with the function we want to test
        var Result = await UserSettingsHandler.UpdateUserSettings(999, new UserSettingsDto { Language = "en" }, Db);

        // checks that we get the 404 notfound respons back
        Assert.IsType<NotFound>(Result);
    }

    // Runs this test 2 times. One with the data (true , true) and one with (false, false)
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdateUserSettingsNotVaild(bool light)
    {
        // Create the in-memory database
        var TestDb = Guid.NewGuid().ToString();
        await SeedAsync(TestDb, new UserSetting { UserId = 1, LightDarkmode = true, Language = "en" });
        using var Db = CreateContext(TestDb);

        // Setup the database with the new info
        var Result = await UserSettingsHandler.UpdateUserSettings(
            1, new UserSettingsDto { LightDarkmode = light }, Db);

        // Checks if we get the 400 respons 
        Assert.IsType<BadRequest<string>>(Result);
    }

    // Test for updates in the database
    [Fact]
    public async Task UpdateUserSettingsInDb()
    {
        // Create the in-memort database
        var TestDb = Guid.NewGuid().ToString();
        await SeedAsync (TestDb, new UserSetting {UserId = 1, LightDarkmode = true, Language = "dk" });
        using var Db = CreateContext(TestDb);

        // Set the result into a new update
        var Result = await UserSettingsHandler.UpdateUserSettings(
            1, new UserSettingsDto {LightDarkmode = false, Language = "en"}, Db
        );

        // Check if we get the right responsed
        Assert.IsType<NoContent>(Result);

        // Checkes if the fields are updated with the right values
        using var verify = CreateContext(TestDb);
        var saved = await verify.UserSettings.FindAsync([1], TestContext.Current.CancellationToken);
        Assert.NotNull(saved);
        Assert.False(saved.LightDarkmode);
        Assert.Equal("en", saved!.Language);
    }
}   