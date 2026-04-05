

using eCommerce.Shared.Library.Logs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace eCommerce.Shared.Library.Middleware
{
    public class GlobalException(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            //Declare variables
            string message = "sorry internal server error occurred, Kindly Try again";
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string title = "Error";

            try
            {
                await next(context);
                // check if Response is Too Many Request // 429 status code
                if (context.Response.StatusCode == StatusCodes.Status429TooManyRequests)
                {
                    message = "Too Many request made";
                    statusCode = (int)StatusCodes.Status429TooManyRequests;
                    title = "Warning";
                    await ModifyHeader(context, message, statusCode, title);
                }

                // if Response is UnAuthorized // 401 status code
                if(context.Response.StatusCode == StatusCodes.Status401Unauthorized)
                {
                    message = "You are not authorized to access";
                    statusCode = (int)StatusCodes.Status401Unauthorized;
                    title = "Alert";
                    await ModifyHeader(context, message, statusCode, title);
                }

                // if resposonse is forbidden

                if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
                {
                    message = "You are not allowed to access";
                    statusCode = (int)StatusCodes.Status403Forbidden;
                    title = "Out of access";
                    await ModifyHeader(context, message, statusCode, title);
                }
            }
            catch (Exception ex)
            {
                //Log Original  exception
                LogException.LogExceptions(ex);

                // check if Exceptions is TimeOut // 408 request timeout

                if(ex is TaskCanceledException || ex is TimeoutException)
                {
                    title = "Out of time";
                    message = "Request timeout .. try again";
                    statusCode = StatusCodes.Status408RequestTimeout;

                }

                // if none of the Exceptions  then do the default

                await ModifyHeader(context, message, statusCode, title);

            }
        }


        private static async Task ModifyHeader(HttpContext context, string message, int statusCode, string title)
        {
            // display scary-free message to client


            context.Response.ContentType = "application/json";

            var problemDetails = new ProblemDetails
            {
                Title = title,
                Detail = message,
                Status = statusCode
            };

            // Serialize the ProblemDetails (not ProblemDetailsContext) to avoid requiring a constructor
            await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
            return;

        }
    }
}