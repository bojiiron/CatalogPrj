using System;
using System.Collections.Generic;

namespace Catalog.Data.Models;
/// <summary>
/// Represents an actor entity in the catalog system, containing
/// basic personal information such as name, age, and nationality,
/// as well as a navigation relationship to the films in which
/// the actor has participated through the FilmActor entity.
/// </summary>
public partial class Actor
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? Age { get; set; }

    public string? Nationality { get; set; }

    public virtual ICollection<FilmActor> FilmActors { get; set; } = new List<FilmActor>();
}
