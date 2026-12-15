using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Pizzeria.Models;

public partial class Category
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime? RegTime { get; set; }

    [JsonIgnore]
    public virtual ICollection<Pizza> Pizzas { get; set; } = new List<Pizza>();
}
