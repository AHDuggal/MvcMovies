using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
namespace MvcMovies.Models

{
    public class MovieSearchViewModel
    {
        public List<Movie>? Movies { get; set;}
        public SelectList? Geners { get; set; }
        public string? SelectedGenre { get; set; }
        public string? SearchString { get; set; }

    }
}
