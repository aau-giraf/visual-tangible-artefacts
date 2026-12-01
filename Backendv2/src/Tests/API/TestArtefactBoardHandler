using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Backendv2.DB.Data;
using Backendv2.src.API.Controllers.boardsController;
using Backendv2.src.API.DTOs.BoardsDto;
using Microsoft.AspNetCore.Http.HttpResults;


namespace Backendv2.src.Tests.API;

public class ArtefactBoardHandlerTests
{
    private static VtaDevContext CreateContext(string TestDatabase)
    {
        var options = new DbContextOptionsBuilder<VtaDevContext>()
           .UseInMemoryDatabase(TestDatabase)
           .Options;

        return new VtaDevContext(options);
    }

    
}

