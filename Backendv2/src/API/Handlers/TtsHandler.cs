// dotnet 10
using System.Net;
using System.Collections.Concurrent;

// local
using Backendv2.src.API.Dtos;

namespace Backendv2.src.API.Handlers
{
    /// <summary>
    /// Handles text-to-speech requests and received audio data.
    /// </summary>
    /// <remarks>Forwards requests to the configured AI API and stores received WAV audio bytes in memory.</remarks>
    public class TtsHandler
    {
        // Gets the HTTP client used to communicate with the AI API.
        private readonly HttpClient _http;

        // Stores received audio bytes, indexed by TtsId.
        private static readonly ConcurrentDictionary<Guid, byte[]> _audio = new();


        /// <summary>
        /// Initializes a new instance of the <see cref="TtsHandler"/> class with the specified HTTP client.
        /// </summary>
        /// <param name="http">The HTTP client used to communicate with the AI API.</param>
        public TtsHandler(HttpClient http)
        {
            _http = http;
        }


        public async Task<IResult> SendAsync(TtsReqDto req, CancellationToken ct = default)
        {
            var res = await _http.PostAsJsonAsync("api/tts", req, ct); // Sends the request to the AI API
            if (res.StatusCode != HttpStatusCode.Accepted)
                throw new HttpRequestException($"AI API returned {(int)res.StatusCode}"); // Throws if the AI API does not return an accepted status

            return Results.Accepted(value: new { req.TtsId });
        }
        // Creates a http 202 response to the VTA application, and sends the request body to the AI API (At this point no AI services are available, but when they are available, change the url in .env).
        // Invoke-RestMethod -Uri "http://localhost:8080/ai/tts" -Method POST -ContentType "application/json" -Body '{"text":"Hej, det her er en test.","ttsId":"3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34","originApp":"vta","lang":"da"}'



        // Receive: AI API -> VTA Backend
        public IResult Receive(TtsResDto dto)
        {
            if (dto.Audio == null || dto.Audio.Length == 0)
                return Results.BadRequest("Audio is missing");

            _audio[dto.TtsId] = dto.Audio;

            return Results.Accepted();
        }
        // Stores the received WAV audio bytes in memory under the corresponding TtsId. Nothing is written to disk.

        // Example of a valid request: builds a 0.5 second sine wave WAV, Base64 encodes it and sends it to /receive. Responds 202.
        // $sr=16000;$n=8000;$ms=New-Object IO.MemoryStream;$w=New-Object IO.BinaryWriter($ms);$w.Write([Text.Encoding]::ASCII.GetBytes("RIFF"));$w.Write([int](36+$n*2));$w.Write([Text.Encoding]::ASCII.GetBytes("WAVEfmt "));$w.Write([int]16);$w.Write([int16]1);$w.Write([int16]1);$w.Write([int]$sr);$w.Write([int]($sr*2));$w.Write([int16]2);$w.Write([int16]16);$w.Write([Text.Encoding]::ASCII.GetBytes("data"));$w.Write([int]($n*2));0..($n-1)|%{$w.Write([int16](12000*[math]::Sin(2*[math]::PI*440*$_/$sr)))};$w.Flush();Invoke-RestMethod -Uri "http://localhost:8080/ai/tts/receive" -Method POST -ContentType "application/json" -Body (@{text="Hej, det her er en test.";ttsId="3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34";audio=[Convert]::ToBase64String($ms.ToArray())}|ConvertTo-Json)

        // Example of a request with invalid Base64 audio data. JSON deserialization fails before Receive is called. Responds 400.
        // Invoke-RestMethod -Uri "http://localhost:8080/ai/tts/receive" -Method POST -ContentType "application/json" -Body '{"text":"x","ttsId":"3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34","audio":"not-base64!!"}'


        // Get: VTA frontend -> backend
        public IResult GetAudio(Guid ttsId)
        {
            if (_audio.TryRemove(ttsId, out var audio))
            {
                return Results.File(audio, "audio/wav");
            }

            return Results.NotFound();
        }


        // Returns the stored WAV audio and removes it from memory. Returns 404 if no audio exists for the given TtsId.
        // Invoke-WebRequest -Uri "http://localhost:8080/ai/tts/3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34" -OutFile test.wav
    }
}