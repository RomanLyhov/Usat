using System;
using System.Collections.Generic;

namespace Gai.Models;

public partial class Payment
{
    public int Id { get; set; }

    public int IdШтрафа { get; set; }

    public DateOnly ДатаПлатежа { get; set; }

    // Добавленные поля
    public decimal СуммаПлатежа { get; set; }

    public string СпособОплаты { get; set; } = null!;

    public virtual Fine IdШтрафаNavigation { get; set; } = null!;
}