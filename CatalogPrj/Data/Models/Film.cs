using System;
using System.Collections.Generic;

namespace Catalog.Data.Models;
/// <summary>
/// Represents a film entity in the catalog system, containing
/// essential information such as title, release year, director,
/// description, and rating, along with navigation properties that
/// define its many-to-many relationships with actors and genres.
/// </summary>
public partial class Film
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public int? Year { get; set; }

    public string? Director { get; set; }

    public string? Description { get; set; }

    public int? Rating { get; set; }

    public virtual ICollection<FilmActor> FilmActors { get; set; } = new List<FilmActor>();

    public virtual ICollection<FilmGenre> FilmGenres { get; set; } = new List<FilmGenre>();
}
