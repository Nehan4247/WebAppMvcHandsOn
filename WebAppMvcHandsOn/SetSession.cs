using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAppMvcHandsOn
{

    public class SetSession : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var res = context.HttpContext.Session.GetString("UserEmail");
            if (res == null)
            {
                context.Result = new RedirectToRouteResult(
                        new RouteValueDictionary {
                           { "controller" , "Action"},
                            {"action","Login" }
                        });

            }
        }


        
    }
}
