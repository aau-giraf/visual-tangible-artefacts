using Backendv2.src.API.Controllers;
using Backendv2.src.API.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Configuration;
using System.Net;
using Xunit;

namespace TestProject.API
{

    public abstract class TtsTestBase : IDisposable
    {
        /// <summary>
        /// The temporary folder used as the audio output path for each test.
        /// </summary>
        protected readonly string _tempDir;

        /// <summary>
        /// The TtsHandler under test.
        /// </summary>
        protected readonly TtsHandler _handler;


        /// <summary>
        /// Runs before each test: creates a unique temp folder and a default TtsHandler that writes to it.
        /// </summary>
        protected TtsTestBase()
        {
            // Create a unique temporary folder for each test to avoid conflicts and ensure isolation
            _tempDir = Path.Combine(Path.GetTempPath(), "tts-tests", Guid.NewGuid().ToString());
            _handler = CreateHandler(new HttpClient());
        }

        /// <summary>
        /// Creates a TtsHandler that uses the given HttpClient and writes to the temp folder.
        /// </summary>
        protected TtsHandler CreateHandler(HttpClient http)
        {
            // Create an in-memory configuration with the TTS_AUDIO_PATH set to the temp folder
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["TTS_AUDIO_PATH"] = _tempDir
                })
                .Build();

            // Create a TtsHandler with the provided HttpClient and the in-memory configuration
            return new TtsHandler(http, config);
        }


        /// <summary>
        /// Deletes the temporary audio folder after each test. Called automatically by xUnit.
        /// </summary>
        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }
    }

    public class TestTtsReceive : TtsTestBase
    {
        /// <summary>
        /// Receiving a DTO with empty audio returns 400 "Audio is missing".
        /// </summary>
        [Fact]
        public async Task Receive_BadRequest_WhenAudioIsEmpty()
        {
            // Arrange
            // Create a DTO with empty audio
            var dto = new TtsResDto 
            { 
                Text = "x", 
                TtsId = Guid.NewGuid(), 
                Audio = "" 
            };

            // Act
            // Receive the DTO
            var result = await _handler.ReceiveAsync(dto);

            // Assert
            // The result should be a BadRequest<string> with the expected error message
            var badRequest = Assert.IsType<BadRequest<string>>(result);
            Assert.Equal("Audio is missing", badRequest.Value);
        }

        /// <summary>
        /// Receiving a DTO with whitespace-only audio returns 400 "Audio is missing".
        /// </summary>
        [Fact]
        public async Task Receive_BadRequest_WhenAudioIsWhitespace()
        {
            // Arrange
            // Create a DTO with whitespace-only audio
            var dto = new TtsResDto
            {
                Text = "x",
                TtsId = Guid.NewGuid(),
                Audio = "   "
            };

            // Act
            // Receive the DTO
            var result = await _handler.ReceiveAsync(dto);

            // Assert
            // The result should be a BadRequest<string> with the expected error message
            var badRequest = Assert.IsType<BadRequest<string>>(result);
            Assert.Equal("Audio is missing", badRequest.Value);
        }


        /// <summary>
        /// Receiving a DTO with audio that is not valid base64 returns 400 "Audio is not valid base64".
        /// </summary>
        [Fact]
        public async Task Receive_BadRequest_WhenAudioIsNotBase64()
        {
            // Arrange
            // Create a DTO with audio that is not valid base64
            var dto = new TtsResDto
            {
                Text = "x",
                TtsId = Guid.NewGuid(),
                Audio = "not-base64!!"
            };

            // Act
            // Receive the DTO
            var result = await _handler.ReceiveAsync(dto);

            // Assert
            // The result should be a BadRequest<string> with the expected error message
            var badRequest = Assert.IsType<BadRequest<string>>(result);
            Assert.Equal("Audio is not valid base64", badRequest.Value);
        }


        /// <summary>
        /// Receiving a DTO with valid base64 audio returns 202 and writes the decoded bytes to {ttsId}.wav.
        /// </summary>
        [Fact]
        public async Task Receive_Accepted_WhenAudioIsValid()
        {
            // Arrange
            // Create a DTO with valid base64 audio data
            var audioBytes = new byte[] { 1, 2, 3, 4, 5 };
            var dto = new TtsResDto
            {
                Text = "Hej",
                TtsId = Guid.NewGuid(),
                Audio = Convert.ToBase64String(audioBytes)
            };

            // Act
            // Receive the DTO
            var result = await _handler.ReceiveAsync(dto);

            // Assert
            // The result should be 202 Accepted
            var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
            Assert.Equal(202, status.StatusCode);

            // The audio file should be created in the temp directory with the name {ttsId}.wav
            var filePath = Path.Combine(_tempDir, $"{dto.TtsId}.wav");
            Assert.Equal(audioBytes, await File.ReadAllBytesAsync(filePath, TestContext.Current.CancellationToken));
        }
    }

    public class TestTtsSend : TtsTestBase
    {
        /// <summary>
        /// Fake HTTP handler that always responds with the given status code.
        /// </summary>
        private sealed class StubHandler(HttpStatusCode status) : HttpMessageHandler
        {
            // Override SendAsync to return a response with the specified status code
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            {
                var response = new HttpResponseMessage(status);
                return Task.FromResult(response);
            }
        }

        /// <summary>
        /// Sending a request when the AI API returns 202 does not throw.
        /// </summary>
        [Fact]
        public async Task Send_DoesNotThrow_WhenAccepted()
        {
            // Arrange
            // Stub the AI API to return the given status code
            var http = new HttpClient(new StubHandler(HttpStatusCode.Accepted)) { BaseAddress = new Uri("http://localhost/") };
            var handler = CreateHandler(http);
            var req = new TtsReqDto { Text = "Hej", Lang = "da" };

            // Act
            // Send the request to the stubbed AI API
            var exception = await Record.ExceptionAsync(() =>
            {
                return handler.SendAsync(req, TestContext.Current.CancellationToken);
            });

            // Assert
            // Stub the AI API to return 202
            Assert.Null(exception);
        }

        /// <summary>
        /// Sending a request when the AI API does not return 202 throws HttpRequestException.
        /// </summary>
        [Theory]
        [InlineData(HttpStatusCode.OK)]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task Send_Throws_WhenNotAccepted(HttpStatusCode status)
        {
            // Arrange
            // Create a stub HTTP client that always returns the specified status code
            var http = new HttpClient(new StubHandler(status)) 
            { 
                BaseAddress = new Uri("http://localhost/") 
            };
            var handler = CreateHandler(http);
            var req = new TtsReqDto { Text = "Hej", Lang = "da" };

            // Act
            // Send the request to the stubbed AI API
            var exception = await Assert.ThrowsAsync<HttpRequestException>(() =>
            {
                return handler.SendAsync(req, TestContext.Current.CancellationToken);
            });

            // Assert
            // Stub the AI API to return the given status code
            Assert.Contains(((int)status).ToString(), exception.Message);
        }
    }
}
