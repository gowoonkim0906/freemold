using Freemold.Admin.Filters;
using Freemold.Admin.Models;
using Freemold.Modules.Models;
using Freemold.Modules.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Freemold.Admin.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMemberService _memberService;

        public HomeController(ILogger<HomeController> logger, IMemberService memberService)
        {
            _logger = logger;
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> AjaxLoginCheck(string id, string password)
        {
            try
            {
                AdminLoginRequestModel item = new AdminLoginRequestModel();
                item.memberid = id;
                item.memberpwd = password;
                item.regip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
                item.domain = Request.Host.Host;
                item.useragent = Request.Headers.UserAgent.ToString();
                item.referer   = Request.Headers.Referer.ToString();


                string returnval = await _memberService.SetAdminLogin(item);

                if (returnval == "1")
                {

                    HttpContext.Session.SetString("admin", item.memberid);

                }

                return Json(new { item1 = returnval });

            }
            catch
            {
                return Json(new { item1 = "fail" });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminLogout()
        {
            HttpContext.Session.Remove("admin");   // 로그인 때 저장한 세션 제거
            HttpContext.Session.Clear();           // 나머지 세션 값도 전부 삭제

            return Redirect("/");             // 로그인 페이지 주소에 맞게 수정
        }

        
    }
}
