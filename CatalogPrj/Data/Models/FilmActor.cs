using System;
using System.Collections.Generic;

namespace Catalog.Data.Models;
/// <summary>
/// Represents a junction entity that defines the many-to-many
/// relationship between films and actors in the catalog system.
/// Stores references to both film and actor entities and enables
/// navigation between them.
/// </summary>
public partial class FilmActor
{
    public int Id { get; set; }

    public int? FilmId { get; set; }

    public int? ActorId { get; set; }

    public virtual Actor? Actor { get; set; }

    public virtual Film? Film { get; set; }
}
