using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace MinhaCarteira.AppServer.Helper;

public static class ServicoHelper
{
    public static OkResult Ok() => new();
    public static BadRequestResult BadRequest() => new();
    public static StatusCodeResult StatusCode([ActionResultStatusCode] int statusCode) => new(statusCode);
    public static OkObjectResult Ok([ActionResultObjectValue] object value)
        => new(value);
    public static BadRequestObjectResult BadRequest([ActionResultObjectValue] object error)
        => new(error);
    public static BadRequestObjectResult BadRequest([ActionResultObjectValue] object error, HttpStatusCode? statusCode)
        => new(error) { StatusCode = (int)(statusCode ?? HttpStatusCode.BadRequest) };
    public static ObjectResult StatusCode([ActionResultStatusCode] int statusCode, [ActionResultObjectValue] object value)
    {
        return new ObjectResult(value)
        {
            StatusCode = statusCode
        };
    }
}