using Raven.Abstractions.Exceptions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;


namespace WebApi.Infrastructure
{
    public class ApiExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            HttpStatusCode status;
            string errorMessage = context.Exception.Message;

            if (context.Exception is ArgumentException || context.Exception is ArgumentNullException)
            {
                status = HttpStatusCode.BadRequest;
            }
            else if (context.Exception is KeyNotFoundException)
            {
                status = HttpStatusCode.NotFound;
            }
            else if (context.Exception is BadRequestException)
            {
                status = HttpStatusCode.BadRequest;
            }
            else
            {
                status = HttpStatusCode.InternalServerError;
            }

            var response = new
            {
                error = status.ToString(),
                message = errorMessage
            };

            context.Response = context.Request.CreateResponse(status, response);
        }
    }

}
