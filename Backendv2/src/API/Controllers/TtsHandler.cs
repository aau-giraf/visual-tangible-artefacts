using System.Net;
using System.Net.Mime;
using Backendv2.src.API.Dtos;

namespace Backendv2.src.API.Controllers
{
    /// <summary>
    /// Handles text-to-speech requests and received audio data.
    /// </summary>
    /// <remarks>Forwards requests to the configured AI API and stores valid base64-encoded WAV audio using
    /// the configured audio path.</remarks>
    public class TtsHandler
    {
        // Gets the HTTP client used to communicate with the AI API.
        private readonly HttpClient _http;

        /// Stores the file path of the associated audio resource
        private readonly string _audioPath;

        /// <summary>
        /// Initializes a new instance of the TtsHandler class.
        /// </summary>
        /// <param name="http">The HTTP client used to communicate with the text-to-speech service.</param>
        /// <param name="config">The application configuration containing the TTS audio output path. Defined in .env</param>
        /// <exception cref="InvalidOperationException">Thrown when the TTS_AUDIO_PATH configuration value is not set.</exception>
        public TtsHandler(HttpClient http, IConfiguration config)
        {
            _http = http; 
            _audioPath = config["TTS_AUDIO_PATH"] ?? throw new InvalidOperationException("TTS_AUDIO_PATH is not set"); // Throws on first use if TTS_AUDIO_PATH is not defined in .env
            Directory.CreateDirectory(_audioPath); // Ensure the directory exists
        }


        // Send: VTA -> AI API
        /// <summary>
        /// Sends a text-to-speech request to the AI API.
        /// </summary>
        /// <param name="req">The text-to-speech request to send.</param>
        /// <param name="ct">The cancellation token for the request.</param>
        /// <returns>A task that completes when the AI API accepts the request.</returns>
        /// <exception cref="HttpRequestException">The AI API does not return an accepted status.</exception>
        public async Task SendAsync(TtsReqDto req, CancellationToken ct = default)
        {
            var res = await _http.PostAsJsonAsync("api/tts", req, ct); // Sends the request to the AI API
            if (res.StatusCode != HttpStatusCode.Accepted) 
                throw new HttpRequestException($"AI API returned {(int)res.StatusCode}");// Throws if the AI API does not return an accepted status
        }
        // Creates a http 202 response to the VTA application, and sends the request body to the AI API (At this point no AI services are available, but when they are available, change the url in .env).
        // Invoke-RestMethod -Uri "http://localhost:8080/ai/tts" -Method POST -ContentType "application/json" -Body '{"text":"Hej, det her er en test.","ttsId":"3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34","originApp":"vta","lang":"da"}'



        // Receive: AI API -> VTA
        /// <summary>
        /// Receives generated speech audio and stores it as a WAV file.
        /// </summary>
        /// <remarks>The audio is decoded from Base64 and written using the text-to-speech
        /// identifier.</remarks>
        /// <param name="dto">The text-to-speech response containing the audio data and associated identifier.</param>
        /// <returns>A bad request result when the audio is missing or invalid; otherwise, an accepted result.</returns>
        public async Task<IResult> ReceiveAsync(TtsResDto dto)
        {
            byte[] audio;

            if (string.IsNullOrWhiteSpace(dto.Audio))
                return Results.BadRequest("Audio is missing");


            // Decode the Base64 audio data and write it to a WAV file
            try
            {
                audio = Convert.FromBase64String(dto.Audio);
            }
            catch (FormatException)
            {
                return Results.BadRequest("Audio is not valid base64");
            }

            // Write the audio data to a WAV file in the configured audio path
            await File.WriteAllBytesAsync(Path.Combine(_audioPath, $"{dto.TtsId}.wav"), audio);

            return Results.Accepted();
        }
        // Creates a file in \visual-tangible-artefacts\Backendv2\tmp\tts\ (or whatever is set in .env) with the name {ttsId}.wav
        // and the audio data from the request body. The file can then be played by the VTA application.
        // $sr=16000;$n=8000;$ms=New-Object IO.MemoryStream;$w=New-Object IO.BinaryWriter($ms);$w.Write([Text.Encoding]::ASCII.GetBytes("RIFF"));$w.Write([int](36+$n*2));$w.Write([Text.Encoding]::ASCII.GetBytes("WAVEfmt "));$w.Write([int]16);$w.Write([int16]1);$w.Write([int16]1);$w.Write([int]$sr);$w.Write([int]($sr*2));$w.Write([int16]2);$w.Write([int16]16);$w.Write([Text.Encoding]::ASCII.GetBytes("data"));$w.Write([int]($n*2));0..($n-1)|%{$w.Write([int16](12000*[math]::Sin(2*[math]::PI*440*$_/$sr)))};$w.Flush();Invoke-RestMethod -Uri "http://localhost:8080/ai/tts/receive" -Method POST -ContentType "application/json" -Body (@{text="Hej, det her er en test.";ttsId="3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34";audio=[Convert]::ToBase64String($ms.ToArray())}|ConvertTo-Json)

        // Creates a http 400 response becouse of invalid base64 audio data. The file will not be created.
        // Invoke-RestMethod -Uri "http://localhost:8080/ai/tts/receive" -Method POST -ContentType "application/json" -Body '{"text":"x","ttsId":"3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34","audio":"not-base64!!"}'

    }
}
