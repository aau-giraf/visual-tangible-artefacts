// dotnet 10
using Xunit;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http.HttpResults;

// Local
using Backendv2.src.API.Dtos;
using Backendv2.src.API.Handlers;


namespace Tests.API.Handlers
{

    public abstract class TtsTestBase
    {
        /// <summary>
        /// The TtsHandler under test.
        /// </summary>
        protected readonly TtsHandler _handler;


        /// <summary>
        /// Runs before each test and creates a default TtsHandler.
        /// </summary>
        protected TtsTestBase()
        {
            _handler = CreateHandler(new HttpClient());
        }

        /// <summary>
        /// Creates a TtsHandler using the given HttpClient.
        /// </summary>
        protected TtsHandler CreateHandler(HttpClient http)
        {
            return new TtsHandler(http);
        }
    }

    public class TestTtsReceive : TtsTestBase
    {
        /// <summary>
        /// Receiving a DTO with empty audio returns 400 "Audio is missing".
        /// </summary>
        [Fact]
        public void Receive_BadRequest_WhenAudioIsEmpty()
        {
            // Arrange
            // Create a DTO with empty audio
            var dto = new TtsResDto 
            { 
                Text = "x", 
                TtsId = Guid.NewGuid(), 
                Audio = Array.Empty<byte>()
            };

            // Act
            // Receive the DTO
            var result = _handler.Receive(dto);

            // Assert
            // The result should be a BadRequest<string> with the expected error message
            var badRequest = Assert.IsType<BadRequest<string>>(result);
            Assert.Equal("Audio is missing", badRequest.Value);
        }


        /// <summary>
        /// Receiving a DTO with valid audio bytes returns 202 Accepted.
        /// </summary>
        [Fact]
        public void Receive_Accepted_WhenAudioIsValid()
        {
            // Arrange
            // Create a DTO with valid audio bytes
            var audioBytes = new byte[] { 1, 2, 3, 4, 5 };
            var dto = new TtsResDto
            {
                Text = "Hej",
                TtsId = Guid.NewGuid(),
                Audio = audioBytes
            };

            // Act
            // Receive the DTO
            var result = _handler.Receive(dto);

            // Assert
            // The result should be 202 Accepted
            var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
            Assert.Equal(202, status.StatusCode);
        }
    }

    public class TestTtsGetAudio : TtsTestBase
    {
        /// <summary>
        /// Retrieving audio with an existing TtsId returns the stored WAV audio.
        /// </summary>
        [Fact]
        public void GetAudio_ReturnsAudio_WhenTtsIdExists()
        {
            // Arrange
            var audioBytes = new byte[] { 1, 2, 3, 4, 5 };
            var ttsId = Guid.NewGuid();

            var dto = new TtsResDto
            {
                Text = "Hej",
                TtsId = ttsId,
                Audio = audioBytes
            };

            _handler.Receive(dto);

            // Act
            var result = _handler.GetAudio(ttsId);

            // Assert
            var file = Assert.IsType<FileContentHttpResult>(result);
            Assert.Equal("audio/wav", file.ContentType);
            Assert.Equal(audioBytes, file.FileContents);
        }


        /// <summary>
        /// Retrieving audio with a non-existing TtsId returns 404 Not Found.
        /// </summary>
        [Fact]
        public void GetAudio_NotFound_WhenTtsIdDoesNotExist()
        {
            // Arrange
            var ttsId = Guid.NewGuid();

            // Act
            var result = _handler.GetAudio(ttsId);

            // Assert
            Assert.IsType<NotFound>(result);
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
            // Verify that no exception was thrown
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
