using System;
using System.Collections.Generic;

namespace Catalog.Data.Models;
/// <summary>
/// Represents a genre entity in the catalog system, containing
/// descriptive information such as name and description, and
/// defining its many-to-many relationship with films through
/// the FilmGenre junction entity.
/// </summary>
public partial class Genre
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<FilmGenre> FilmGenres { get; set; } = new List<FilmGenre>();
}
