using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.ModelBinding;

namespace WebApi.Controllers
{
    public abstract class BaseApiController : ApiController
    {

        public HttpResponseMessage Found(object obj)
        {
            return ControllerContext.Request.CreateResponse(HttpStatusCode.OK, obj);
        }

        public HttpResponseMessage Found()
        {
            return ControllerContext.Request.CreateResponse(HttpStatusCode.OK);
        }

        public HttpResponseMessage DoesNotExist()
        {
            return ControllerContext.Request.CreateResponse(HttpStatusCode.NotFound);
        }

        public HttpResponseMessage InvalidRequest(object message)
        {

            if (message is ModelStateDictionary modelState && !modelState.IsValid)
            {
                List<string> errors = modelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage)
                                .ToList();
                return ControllerContext.Request.CreateResponse(HttpStatusCode.BadRequest, errors);
            }

            return ControllerContext.Request.CreateResponse(HttpStatusCode.BadRequest, message);
        }

    }
}