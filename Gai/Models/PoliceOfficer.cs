using System;
using System.Collections.Generic;

namespace Gai.Models;

public partial class PoliceOfficer
{
    public int Id { get; set; }

    public string Фио { get; set; } = null!;

    public string НомерЖетона { get; set; } = null!;

    public virtual ICollection<Fine> Fines { get; set; } = new List<Fine>();
}
