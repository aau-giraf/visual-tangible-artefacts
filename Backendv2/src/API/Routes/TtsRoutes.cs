using Backendv2.src.API.Controllers;
using Backendv2.src.API.Dtos;

namespace Backendv2.src.API.Routes
{
    /// <summary>
    /// Maps routes for sending and receiving text-to-speech requests.
    /// </summary>
    /// <remarks>Registers text-to-speech endpoints under the route group.</remarks>
    public static class TtsRoutes
    {
        /// <summary>
        /// Maps the text-to-speech request and response routes.
        /// </summary>
        /// <param name="group">The route group builder to which the text-to-speech routes are added.</param>
        /// <returns>The route group builder with the text-to-speech routes mapped.</returns>
        public static RouteGroupBuilder MapTtsRoutes(this RouteGroupBuilder group)
        {
            // Maps the POST route for sending text-to-speech requests to the AI API.
            group.MapPost("/tts", async (TtsReqDto dto, TtsHandler ttsHandler, CancellationToken ct) =>
            {
                await ttsHandler.SendAsync(dto, ct);
                return Results.Accepted(value: new { dto.TtsId });
            });


            // Maps the POST route for receiving generated speech audio from the AI API.
            group.MapPost("/tts/receive", async (TtsResDto dto, TtsHandler ttsHandler) =>
            {
                return await ttsHandler.ReceiveAsync(dto);
            });

            return group;

        }
    }
}