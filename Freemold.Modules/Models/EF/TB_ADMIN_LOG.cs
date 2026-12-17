using System;
using System.Collections.Generic;

namespace Freemold.Modules;

public partial class TB_ADMIN_LOG
{
    public int Idx { get; set; }

    public string MemberID { get; set; } = null!;

    public string Domain { get; set; } = null!;

    public string UserAgent { get; set; } = null!;

    public string? Referer { get; set; }

    public string LoginStatus { get; set; } = null!;

    public string RegIP { get; set; } = null!;

    public DateTime RegDate { get; set; }
}
