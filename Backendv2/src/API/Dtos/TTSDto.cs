namespace Backendv2.src.API.Dtos
{
    /// <summary>
    /// Request sent to the AI API (<c>/api/tts</c>) to convert text to speech.
    /// </summary>
    public record TtsReqDto
    {
        /// <summary>
        /// The text to convert to speech.
        /// </summary>
        public required string Text { get; init; }

        /// <summary>
        /// Unique ID for this request. Echoed back in <see cref="TtsResDto.TtsId"/> so the audio can be matched to the request.
        /// Generated automatically if not set.
        /// </summary>
        public Guid TtsId { get; init; } = Guid.NewGuid();

        /// <summary>
        /// The app that made the request (e.g. "vta"). Decides which backend the audio is sent back to.
        /// Defaults to "vta".
        /// </summary>
        public string OriginApp { get; init; } = "vta";

        /// <summary>
        /// Language code for the speech, e.g. "da" for Danish.
        /// </summary>
        public required string Lang { get; init; }
    }

    /// <summary>
    /// Response from the AI API containing the generated speech, sent back to the backend of the originating app.
    /// </summary>
    public record TtsResDto
    {
        /// <summary>
        /// The text that was converted to speech.
        /// </summary>
        public required string Text { get; init; }

        /// <summary>
        /// ID of the request this audio belongs to. Matches <see cref="TtsReqDto.TtsId"/>.
        /// </summary>
        public Guid TtsId { get; init; }

        /// <summary>
        /// The generated audio as a base64-encoded .wav file.
        /// </summary>
        public required string Audio { get; init; }
    }
}