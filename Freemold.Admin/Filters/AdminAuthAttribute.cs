using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Freemold.Admin.Filters
{
    public class AdminAuthAttribute: ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var http = context.HttpContext;

            // 컨트롤러에 붙였더라도 [AllowAnonymous] 붙은 액션은 제외
            if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
                return;

            string? admin = http.Session.GetString("admin");
            if (!string.IsNullOrEmpty(admin))
                return;

            bool isAjax = http.Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (isAjax)
                context.Result = new UnauthorizedResult();   // AJAX는 401
            else
                context.Result = new RedirectResult("/");    // 로그인 페이지 주소로 수정
        }
    }
}
