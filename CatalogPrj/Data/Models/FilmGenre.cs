using System;
using System.Collections.Generic;

namespace Catalog.Data.Models;
/// <summary>
/// Represents a junction entity that defines the many-to-many
/// relationship between films and genres in the catalog system.
/// Stores references to both film and genre entities and enables
/// navigation between them.
/// </summary>
public partial class FilmGenre
{
    public int Id { get; set; }

    public int? FilmId { get; set; }

    public int? GenreId { get; set; }

    public virtual Film? Film { get; set; }

    public virtual Genre? Genre { get; set; }
}
