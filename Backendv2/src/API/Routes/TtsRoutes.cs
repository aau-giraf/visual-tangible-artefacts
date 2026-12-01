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
            // Dataflow: VTA frontend -> backend (this route) -> AI API (tts). Responds 202 with { ttsId }.
            group.MapPost("/tts", SendTts);

            // Maps the POST route for receiving generated speech audio from the AI API.
            // Dataflow: AI API -> backend (this route). The received audio bytes are held in memory under ttsId.
            group.MapPost("/tts/receive", ReceiveTts);

            // Maps the GET route the frontend polls for the generated audio.
            // Dataflow: backend memory -> VTA frontend. Responds 200 with the WAV (and removes it from memory), or 404 if it has not arrived yet.
            group.MapGet("/tts/{ttsId:guid}", GetTts);

            return group;


        }
        private static async Task<IResult> SendTts(TtsReqDto dto, TtsHandler ttsHandler, CancellationToken ct)
        {
            await ttsHandler.SendAsync(dto, ct);
            return Results.Accepted(value: new { dto.TtsId });
        }

        private static IResult ReceiveTts(TtsResDto dto, TtsHandler ttsHandler)
        {
            return ttsHandler.Receive(dto);
        }

        private static IResult GetTts(Guid ttsId, TtsHandler ttsHandler)
        {
            return ttsHandler.GetAudio(ttsId);
        }
    }
}