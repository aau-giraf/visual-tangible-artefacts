using Xunit;
using Microsoft.EntityFrameworkCore;
using Backendv2.DB.Data;
using Backendv2.src.API.Controllers.boardsController;
using Backendv2.src.API.DTOs.BoardsDto;
using Microsoft.AspNetCore.Http.HttpResults;

//Backendv2/src/Tests/TestProject.csproj
namespace Tests;

public class ArtefactHandlerTests
{
    private static VtaDevContext CreateContext(string TestDatabase)
    {
        var options = new DbContextOptionsBuilder<VtaDevContext>()
           .UseInMemoryDatabase(TestDatabase)
           .Options;

        return new VtaDevContext(options);
    }









}