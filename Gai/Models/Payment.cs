using System;
using System.Collections.Generic;

namespace Gai.Models;

public partial class Payment
{
    public int Id { get; set; }

    public int IdШтрафа { get; set; }

    public DateOnly ДатаПлатежа { get; set; }

    public virtual Fine IdШтрафаNavigation { get; set; } = null!;
}
