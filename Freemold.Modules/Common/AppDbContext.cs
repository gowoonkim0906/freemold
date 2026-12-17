using Freemold.Modules.Models;
using Freemold.Modules.Models.EF;
using Freemold.Modules.Models.EntityConfigs;
using Freemold.Modules.Models.Table;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;

namespace Freemold.Modules.Common
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public virtual DbSet<BAK_BANNER> BAK_BANNER { get; set; }
        public virtual DbSet<BAK_BANNER_KEYWORD> BAK_BANNER_KEYWORD { get; set; }

        public virtual DbSet<BAK_BOARD_DATA> BAK_BOARD_DATA { get; set; }

        public virtual DbSet<BAK_BOARD_REGCONTENT> BAK_BOARD_REGCONTENT { get; set; }

        public virtual DbSet<BakCategory> BakCategories { get; set; }

        public virtual DbSet<BakFavorite> BakFavorites { get; set; }

        public virtual DbSet<BakFavoriteUser> BakFavoriteUsers { get; set; }

        public virtual DbSet<BAK_member1> BAK_member1 { get; set; }

        public virtual DbSet<BAK_member4> BAK_member4 { get; set; }

        public virtual DbSet<BAK_member_login> BAK_member_login { get; set; }

        public virtual DbSet<BakNaverimgUpload> BakNaverimgUploads { get; set; }

        public virtual DbSet<BAK_product_list> BAK_product_list { get; set; }

        public virtual DbSet<BakProductUser> BakProductUsers { get; set; }

        public virtual DbSet<BakQna> BakQnas { get; set; }

        public virtual DbSet<Category> Categories { get; set; }

        public virtual DbSet<Category1> Categories1 { get; set; }

        public virtual DbSet<CategoryOri> CategoryOris { get; set; }

        public virtual DbSet<Httpreferer> Httpreferers { get; set; }

        public virtual DbSet<member1> member1 { get; set; }

        public virtual DbSet<member4> member4 { get; set; }

        public virtual DbSet<member_login> member_login { get; set; }

        public virtual DbSet<product_list> product_list { get; set; }

        public virtual DbSet<Qna> Qnas { get; set; }

        public virtual DbSet<TB_ADMIN_LOG> TB_ADMIN_LOG { get; set; }

        public virtual DbSet<TB_BANNER> TB_BANNER { get; set; }

        public virtual DbSet<TB_BANNER_CLICK> TB_BANNER_CLICK { get; set; }

        public virtual DbSet<TB_BANNER_KEYWORD> TB_BANNER_KEYWORD { get; set; }

        public virtual DbSet<TB_BANNER_TYPE_CAT> TB_BANNER_TYPE_CAT { get; set; }

        public virtual DbSet<TB_BANNER_CATEGORY> TB_BANNER_CATEGORY { get; set; }

        public virtual DbSet<TB_BANNER_TYPE> TB_BANNER_TYPE { get; set; }

        public virtual DbSet<TB_BLOCK_IP> TB_BLOCK_IP { get; set; }

        public virtual DbSet<TB_BOARD_DATA> TB_BOARD_DATA { get; set; }

        public virtual DbSet<TB_BOARD_WVIEW> TB_BOARD_WVIEW { get; set; }

        public virtual DbSet<TB_CATEGORY> TB_CATEGORY { get; set; }

        public virtual DbSet<TB_CODE> TB_CODE { get; set; }

        public virtual DbSet<TbCompareChain> TbCompareChains { get; set; }

        public virtual DbSet<TbCompareFolder> TbCompareFolders { get; set; }

        public virtual DbSet<TbCompareIng> TbCompareIngs { get; set; }

        public virtual DbSet<TbConnection> TbConnections { get; set; }

        public virtual DbSet<TbConnectionSm> TbConnectionSms { get; set; }

        public virtual DbSet<TB_CONNECTION_ALLINKBEAUTY> TB_CONNECTION_ALLINKBEAUTY { get; set; }

        public virtual DbSet<TbCount> TbCounts { get; set; }

        public virtual DbSet<TbError> TbErrors { get; set; }

        public virtual DbSet<TbFavorite> TbFavorites { get; set; }

        public virtual DbSet<TbFavoriteChain> TbFavoriteChains { get; set; }

        public virtual DbSet<TbFavoriteFolder> TbFavoriteFolders { get; set; }

        public virtual DbSet<TbFavoriteUser> TbFavoriteUsers { get; set; }

        public virtual DbSet<TB_FINDIDPW_LOG> TB_FINDIDPW_LOG { get; set; }

        public virtual DbSet<TbHelp> TbHelps { get; set; }

        public virtual DbSet<TbHelpClick> TbHelpClicks { get; set; }

        public virtual DbSet<TbHelpMemo> TbHelpMemos { get; set; }

        public virtual DbSet<TbHomepage> TbHomepages { get; set; }

        public virtual DbSet<TbIptable> TbIptables { get; set; }

        public virtual DbSet<TbMailMReport> TbMailMReports { get; set; }

        public virtual DbSet<TbMsg> TbMsgs { get; set; }

        public virtual DbSet<TbProductUser> TbProductUsers { get; set; }

        public virtual DbSet<TbQuickmenu> TbQuickmenus { get; set; }

        public virtual DbSet<TbRecentView> TbRecentViews { get; set; }

        public virtual DbSet<TbSmInquiry> TbSmInquiries { get; set; }

        public virtual DbSet<TbSmsAuth> TbSmsAuths { get; set; }

        public virtual DbSet<TbStandardProdMain> TbStandardProdMains { get; set; }

        public virtual DbSet<TbSubmenu> TbSubmenus { get; set; }

        public virtual DbSet<TbSuggest> TbSuggests { get; set; }

        public virtual DbSet<TbUserSearch> TbUserSearches { get; set; }

        public virtual DbSet<TbUserSearchRaw> TbUserSearchRaws { get; set; }

        public virtual DbSet<TmList> TmLists { get; set; }

        public virtual DbSet<TmpAm> TmpAms { get; set; }

        public virtual DbSet<TB_ALLINKBEAUTY_CONTACT> TB_ALLINKBEAUTY_CONTACT { get; set; }

        public virtual DbSet<TB_ALLINKBEAUTY_CONTACT_US> TB_ALLINKBEAUTY_CONTACT_US { get; set; }

        public virtual DbSet<TB_EMAIL_SEND> TB_EMAIL_SEND { get; set; }

        public virtual DbSet<VwCategory> VwCategories { get; set; }

        public virtual DbSet<VwCategoryList> VwCategoryLists { get; set; }

        public virtual DbSet<VwCategorySm> VwCategorySms { get; set; }

        public virtual DbSet<VwCatprodChain> VwCatprodChains { get; set; }

        public virtual DbSet<VwMemberList> VwMemberLists { get; set; }

        public virtual DbSet<VwNcategory> VwNcategories { get; set; }

        public virtual DbSet<VW_NCATEGORY_LIST> VW_NCATEGORY_LIST { get; set; }

        public virtual DbSet<VwProductList> VwProductLists { get; set; }
        public virtual DbSet<VwProductListSm> VwProductListSms { get; set; }

        public DbSet<UspKbeautyProductModel> UspKbeautyProductList { get; set; } = null!;

        public IQueryable<FnSplit> FnSplit(string text, string sep)
        => FromExpression(() => FnSplit(text, sep));

        protected override void OnModelCreating(ModelBuilder builder)
        {
            TbConfig.Configure(builder);

            

            // TVF 반환 타입은 Keyless
            builder.Entity<FnSplit>().HasNoKey();

            // 메서드 정확히 찾기
            var mi = typeof(AppDbContext).GetMethod(
                nameof(AppDbContext.FnSplit),
                BindingFlags.Public | BindingFlags.Instance,
                binder: null,
                types: new[] { typeof(string), typeof(string) },   // 파라미터 둘 다 string
                modifiers: null
            ) ?? throw new InvalidOperationException("FnSplit(string,string) 메서드를 찾을 수 없습니다.");

            builder
                .HasDbFunction(mi)
                .HasSchema("dbo")
                .HasName("FN_SPLIT");
        }
    }
}
