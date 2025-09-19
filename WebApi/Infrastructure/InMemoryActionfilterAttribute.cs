using Data.InMemoryDB;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Filters;

namespace WebApi.Infrastructure
{
    public class InMemoryActionFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            var container = GlobalConfiguration.Configuration.DependencyResolver;
            var method = actionExecutedContext.Request.Method;
            if (actionExecutedContext.Response != null && 
                actionExecutedContext.Response.IsSuccessStatusCode && (method == HttpMethod.Post || method == HttpMethod.Put || method == HttpMethod.Delete))
            {
                var session = (IInMemorySession)container.GetService(typeof(IInMemorySession));
                session.SaveChanges();
            }
        }
    }
}