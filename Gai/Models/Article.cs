using System;
using System.Collections.Generic;

namespace Gai.Models;

public partial class Article
{
    public int Id { get; set; }

    public string НомерСтатьи { get; set; } = null!;

    public decimal МинимальнаяСуммаШтрафа { get; set; }

    public virtual ICollection<Fine> Fines { get; set; } = new List<Fine>();
}
