using System;
using System.Collections.Generic;

namespace Freemold.Modules;

public partial class TB_FINDIDPW_LOG
{
    public int Idx { get; set; }

    public int ConIdx { get; set; }

    public string FindType { get; set; } = null!;

    public string? mName { get; set; }

    public string? mID { get; set; }

    public string? AddInfo { get; set; }

    public string RegIP { get; set; } = null!;

    public DateTime RegDate { get; set; }
}
