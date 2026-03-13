using System;
using System.Collections.Generic;

namespace BasketbollOrm.Models;

public partial class Player
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public double Score { get; set; }

    public bool IsStar { get; set; }
}
