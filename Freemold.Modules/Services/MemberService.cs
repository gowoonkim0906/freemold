using Freemold.Modules.Common;
using Freemold.Modules.Models;
using Freemold.Modules.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Freemold.Modules.Services
{
    public class MemberService : IMemberService
    {
        private readonly MemberRepository _memberRepository;
        public MemberService(MemberRepository memberRepository)
        {
            this._memberRepository = memberRepository;
        }


        public async Task<PagedResult<CompanyMemberModel>> CompanyList(string companyname)
        {
            var query = _memberRepository.GetCompanySearchList(companyname).AsNoTracking();

            int totalCount = await query.CountAsync();


            var items = await query
            .OrderBy(x => x.companyname)  //내림차순
            .ToListAsync();


            return new PagedResult<CompanyMemberModel>
            {
                items = items,
                totalcount = totalCount
            };

        }

        //관리자 로그인
        public async Task<string> SetAdminLogin(AdminLoginRequestModel item, CancellationToken ct = default)
        {
           
            try
            {
                string loginchk = "1";
                var adminlogin =  _memberRepository.MemberAdminLogin(item.memberid).AsNoTracking();

                if (await adminlogin.CountAsync() != 1)
                {

                    loginchk = "3";
                }
                else {

                    var admininfo = adminlogin.FirstOrDefault() ?? new MemberInfo();

                    if (admininfo.memberpwd != item.memberpwd)
                    {
                        loginchk = "2";
                    }
                }


                item.loginstatus = loginchk;

                if (await _memberRepository.AdminLogInsert(item) == "success") {
                    return loginchk;
                }
                else {
                    return "fail";
                }


            }
            catch (Exception ex)
            {
                return "fail";
            }

        }
    }
}
