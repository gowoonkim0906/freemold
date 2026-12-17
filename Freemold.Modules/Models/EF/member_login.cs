using System;
using System.Collections.Generic;

namespace Freemold.Modules;

public partial class member_login
{
    public int UID { get; set; }

    public string MEMBER_ID { get; set; } = null!;

    public string MEMBER_PW { get; set; } = null!;

    public string MEMBER_APPROVAL { get; set; } = null!;

    public string MEMBER_GUBUN { get; set; } = null!;

    public int MEMBER_UID { get; set; }

    public string HOME_APPROVAL { get; set; } = null!;

    public string HOME_URL { get; set; } = null!;

    public string HOME_LEVEL { get; set; } = null!;

    public string HOME_TYPE { get; set; } = null!;

    public string HOME_COLOR { get; set; } = null!;

    public string HOME_LAYOUT { get; set; } = null!;

    public string? TmpData { get; set; }

    public string ChkPassword { get; set; } = null!;

    public DateTime? ChkPasswordDate { get; set; }

    public int Visit { get; set; }

    public DateTime? LastDate { get; set; }

    public string? ADMIN_YN { get; set; }
}
