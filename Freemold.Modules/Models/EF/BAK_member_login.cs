using System;
using System.Collections.Generic;

namespace Freemold.Modules;

public partial class BAK_member_login
{
    public int? UID { get; set; }

    public string? MEMBER_ID { get; set; }

    public string? MEMBER_PW { get; set; }

    public string? MEMBER_APPROVAL { get; set; }

    public string? MEMBER_GUBUN { get; set; }

    public int? MEMBER_UID { get; set; }

    public string? HOME_APPROVAL { get; set; }

    public string? HOME_URL { get; set; }

    public string? HOME_LEVEL { get; set; }

    public string? HOME_TYPE { get; set; }

    public string? HOME_COLOR { get; set; }

    public string? HOME_LAYOUT { get; set; }

    public string? TmpData { get; set; }

    public string? ChkPassword { get; set; }

    public DateTime? ChkPasswordDate { get; set; }

    public int? Visit { get; set; }

    public DateTime? LastDate { get; set; }

    public string? ADMIN_YN { get; set; }

    public string BRegType { get; set; } = null!;

    public string BRegID { get; set; } = null!;

    public string BRegIP { get; set; } = null!;

    public DateTime BRegDate { get; set; }

    public int BIdx { get; set; }
}
