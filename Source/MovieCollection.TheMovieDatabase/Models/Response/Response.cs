namespace MovieCollection.TheMovieDatabase.Models
{
    using Newtonsoft.Json;

    public class Response
    {
        [JsonProperty("success")]
        public bool? Success { get; set; }

        /// <summary>
        /// Gets or sets the tmdb status code.
        /// </summary>
        /// <remarks>This is different from http status code.</remarks>
        [JsonProperty("status_code")]
        public int? StatusCode { get; set; }

        [JsonProperty("status_message")]
        public string? StatusMessage { get; set; }
    }
}
