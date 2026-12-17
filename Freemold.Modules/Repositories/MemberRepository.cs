using Freemold.Modules.Common;
using Freemold.Modules.Models;
using Freemold.Modules.Models.Table;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Freemold.Modules.Repositories
{
    public class MemberRepository : BaseRepository
    {
        public MemberRepository(AppDbContext _appdbcontext) : base(_appdbcontext)
        { }


        public async Task<JoinAuthModel> JoinAuth(int conidx, string mobile, string email, string authtype, string regip, string memberid)
        {
            try
            {
                var MobileChk = new SqlParameter("@MobileChk", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                var EmailChk = new SqlParameter("@EmailChk", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                var AuthKey = new SqlParameter("@AuthKey", SqlDbType.Char, 6)
                {
                    Direction = ParameterDirection.Output
                };

                await _appdbcontext.Database.ExecuteSqlRawAsync(@"
            EXEC dbo.USP_AUTH 
                @ConIdx = @p0, 
                @Mobile = @p1, 
                @Email = @p2, 
                @AuthType = @p3, 
                @RegIP = @p4, 
                @Memberid = @p5, 
                @MobileChk = @MobileChk OUTPUT, 
                @EmailChk = @EmailChk OUTPUT,
                @AuthKey = @AuthKey OUTPUT",
                    conidx,
                    mobile,
                    email,
                    authtype,
                    regip,
                    memberid,
                    MobileChk,
                    EmailChk,
                    AuthKey
                );


                return new JoinAuthModel
                {
                    mobilechk = (int)(MobileChk.Value ?? 0),
                    emailchk = (int)(EmailChk.Value ?? 0),
                    authkey = (string)(AuthKey.Value?.ToString() ?? "")
                };

            }
            catch (Exception ex)
            {
                return new JoinAuthModel();
            }
        }

        public Task<bool> ExistsByEmailAsync(string email)
        {

            var q =
                from m in _appdbcontext.member4.AsNoTracking()
                join t in _appdbcontext.member_login.AsNoTracking()
                    on m.UID equals t.MEMBER_UID
                where m.EMAIL == email && m.APPROVAL == "Y" && t.MEMBER_APPROVAL != "N"
                select m;

            return q.AnyAsync();
        }

        public Task<bool> ExistsByMobileAsync(string mobile)
        {
            var q =
                from m in _appdbcontext.member4.AsNoTracking()
                join t in _appdbcontext.member_login.AsNoTracking()
                    on m.UID equals t.MEMBER_UID
                where m.MOBILE == mobile && m.APPROVAL == "Y" && t.MEMBER_APPROVAL != "N"
                select m;

            return q.AnyAsync();
        }


        public IQueryable<MemberInfo> MemberInfo()
        {
            var query =
                from m in _appdbcontext.member4.AsNoTracking()
                join t in _appdbcontext.member_login.AsNoTracking()
                    on m.UID equals t.MEMBER_UID
                where  m.APPROVAL == "Y" && t.MEMBER_APPROVAL != "N"
                select new MemberInfo {
                    memberuid = m.UID,
                    memberid = t.MEMBER_ID,
                    membername = m.MEMBER_NAME,
                    memberemail = m.EMAIL,
                    membermobile = m.MOBILE,
                    membergubun = t.MEMBER_GUBUN
                };

            return query;
        }

        public IQueryable<MemberInfo> MemberAdminLogin(string id)
        {
            var query =
                from m in _appdbcontext.member4.AsNoTracking()
                join t in _appdbcontext.member_login.AsNoTracking()
                    on m.UID equals t.MEMBER_UID
                where m.APPROVAL == "Y" && t.MEMBER_APPROVAL != "N" && t.ADMIN_YN == "Y"
                && t.MEMBER_ID == id 
                select new MemberInfo
                {
                    memberuid = m.UID,
                    memberid = t.MEMBER_ID,
                    memberpwd = t.TmpData ?? "",
                    membername = m.MEMBER_NAME,
                    membergubun = t.MEMBER_GUBUN
                };

            return query;
        }

        public async Task<DupCheckResponse> DuplicateCheck(DuplicateCheckRequest duplicatecheckrequest)
        {
            try
            {
                var emailExists = false;
                var mobileExists = false;


                if (!string.IsNullOrWhiteSpace(duplicatecheckrequest.email))
                    emailExists = await ExistsByEmailAsync(duplicatecheckrequest.email);

                if (!string.IsNullOrWhiteSpace(duplicatecheckrequest.mobile))
                    mobileExists = await ExistsByMobileAsync(duplicatecheckrequest.mobile);

                return new DupCheckResponse { emailexists = emailExists, mobileexists = mobileExists };
            }
            catch (Exception ex)
            {
                return new DupCheckResponse();
            }
        }

        public async Task<string> FindidqwLogInsert(TB_FINDIDPW_LOG input, CancellationToken ct = default)
        {
            try
            {
                var entity = new TB_FINDIDPW_LOG
                {
                    ConIdx = input.ConIdx,
                    FindType = input.FindType,
                    mName = input.mName,
                    mID = input.mID,
                    AddInfo = input.AddInfo,
                    RegIP = input.RegIP,
                    RegDate = DateTime.Now
                };

                await _appdbcontext.TB_FINDIDPW_LOG.AddAsync(entity, ct);
                var rows = await _appdbcontext.SaveChangesAsync(ct);

                return rows > 0 ? "success" : "fail";
            }
            catch (Exception ex)
            {
                _appdbcontext.ChangeTracker.Clear();
                return "fail";
            }

            
        }

        //패스워드 변경
        public async Task<string> PasswordUpdate(int memberuid, string pwd)
        {

            string result = "success";

            try
            {
                var p = await _appdbcontext.member_login.FirstAsync(x => x.MEMBER_GUBUN == "4" && x.MEMBER_UID == memberuid);

                //패스워드 수정
                p.MEMBER_PW = pwd;
                p.TmpData = pwd;
                p.ChkPassword = "Y";
                p.ChkPasswordDate = DateTime.Now;

                var rows = await _appdbcontext.SaveChangesAsync();

                if (rows <= 0) result = "fail";
            }
            catch (Exception ex)
            {
                result = "fail";

                _appdbcontext.ChangeTracker.Clear();      // 선택: 메모리 상태 초기화
                throw;
            }


            return result;
        }

        //회사명
        public IQueryable<CompanyMemberModel> GetCompanySearchList(string companyname)
        {
            try
            {
                var query = from p in _appdbcontext.member1
                            where p.APPROVAL == "Y" && p.COMPANY_NAME.Contains(companyname)
                            select new CompanyMemberModel
                            {
                                uid = p.UID,
                                companyname = p.COMPANY_NAME
                            };

                return query;
            }
            catch
            {
                throw;
            }
        }

        public async Task<string> AdminLogInsert(AdminLoginRequestModel item, CancellationToken ct = default)
        {
            try
            {

                var entity = new TB_ADMIN_LOG
                {
                    MemberID = item.memberid,
                    Domain = item.domain,
                    UserAgent = item.useragent,
                    Referer = item.referer,
                    LoginStatus = item.loginstatus,
                    RegIP = item.regip
                };

                await _appdbcontext.TB_ADMIN_LOG.AddAsync(entity, ct);
                var rows = await _appdbcontext.SaveChangesAsync(ct);

                return rows > 0 ? "success" : "fail";
            }
            catch (Exception ex)
            {
                _appdbcontext.ChangeTracker.Clear();
                return "fail";
            }

        }

    }
}
