using System;
using System.Collections.Generic;

namespace Gai.Models;

public partial class Vehicle
{
    public int Id { get; set; }

    public int IdВладельца { get; set; }

    public string ГосударственныйНомер { get; set; } = null!;

    public string Vin { get; set; } = null!;

    public virtual ICollection<Fine> Fines { get; set; } = new List<Fine>();

    public virtual Driver IdВладельцаNavigation { get; set; } = null!;
}
