using System;
using System.Collections.Generic;

namespace Gai.Models;

public partial class Driver
{
    public int Id { get; set; }

    public string Фио { get; set; } = null!;

    public string НомерВодительскогоУдостоверения { get; set; } = null!;

    public DateTime? ДатаРождения { get; set; }

    public string? Адрес { get; set; }

    public string? Телефон { get; set; }

    public DateTime? ДатаВыдачиПрав { get; set; }

    public DateTime? ДатаОкончанияПрав { get; set; }

    public string? КатегорииПрав { get; set; }

    public string? Статус { get; set; }

    public virtual ICollection<Fine> Fines { get; set; } = new List<Fine>();

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
