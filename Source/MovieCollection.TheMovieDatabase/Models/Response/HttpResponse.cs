using System.Net;

namespace MovieCollection.TheMovieDatabase.Models
{
    public class HttpResponse<T>
    {
        /// <summary>
        /// Gets or sets the response content.
        /// </summary>
        public T? Response { get; internal set; }

        /// <summary>
        /// Gets a value that indicates if the HTTP response was successful.
        /// </summary>
        public bool IsSuccessStatusCode { get; internal set; }

        /// <summary>
        /// Gets or sets the status code of the HTTP response.
        /// </summary>
        public HttpStatusCode StatusCode { get; internal set; }
    }
}
