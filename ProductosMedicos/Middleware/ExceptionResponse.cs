using System.Net;

namespace ProductosMedicos.Middleware
{
    public record ExceptionResponse(HttpStatusCode StatusCode,string description); /
}
