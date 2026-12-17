using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Freemold.Admin.Controllers
{
    public class BaseController : Controller
    {
        protected string? AdminId => HttpContext.Session.GetString("admin");
        protected string ClientIp =>
                    HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewBag.AdminId = AdminId;
            ViewBag.ClientIp = ClientIp;
            base.OnActionExecuting(context);
        }
    }
}
