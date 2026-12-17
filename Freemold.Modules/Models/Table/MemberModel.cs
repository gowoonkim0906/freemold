using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Freemold.Modules.Models
{
    public class MemberModel
    {
    }

    public class JoinAuthModel { 
        public int mobilechk { get; set; }  
        public int emailchk { get; set; }
        public string authkey { get; set; } = "";
    }

    public class DuplicateCheckRequest
    {
        public string email { get; set; } = "";
        public string mobile { get; set; } = "";
    }

    public class DupCheckResponse
    { 
        public bool emailexists { get; set; }   = false;
        public bool mobileexists { get; set; } = false;
    }


    public class MemberInfo
    {
        public int memberuid { get; set; }
        public string memberid { get; set; } = "";
        public string membername { get; set; } ="";
        public string memberemail { get; set; } = "";
        public string membermobile { get; set; } = "";
        public string membergubun { get; set; } = "";
        public string memberpwd { get; set; } = "";
    }


    public class CompanyMemberModel
    {
        public int uid { get; set; }
        public string companyname { get; set; } = "";
    }

    public class AdminLoginRequestModel
    {
        public string memberid { get; set; } = null!;
        public string memberpwd { get; set; } = null!;
        public string domain { get; set; } = null!;  
        public string useragent { get; set; } = "";
        public string referer { get; set; } = "";  
        public string loginstatus { get; set; } = null!;
        public string regip { get; set; } = null!; //로그인 아이피
    }

}
