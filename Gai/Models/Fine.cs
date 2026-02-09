using System;
using System.Collections.Generic;

namespace Gai.Models;

public partial class Fine
{
    public int Id { get; set; }

    public string Уин { get; set; } = null!;

    public int IdВодителя { get; set; }

    public int IdТранспортногоСредства { get; set; }

    public int IdСотрудника { get; set; }

    public int IdСтатьи { get; set; }

    public DateOnly ДатаНарушения { get; set; }

    public string? СтатусОплаты { get; set; }
    public decimal СуммаШтрафа { get; set; }

    public virtual Driver IdВодителяNavigation { get; set; } = null!;

    public virtual PoliceOfficer IdСотрудникаNavigation { get; set; } = null!;

    public virtual Article IdСтатьиNavigation { get; set; } = null!;

    public virtual Vehicle IdТранспортногоСредстваNavigation { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public override string ToString()
    {
        return $"Штраф {Id}: УИН={Уин}, Сумма={СуммаШтрафа:N2}, Статья={IdСтатьи}";
    }
}
