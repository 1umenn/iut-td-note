using FilmApi.Models;

namespace FilmApi.Tests;

public class GenreBuilder
{
    private string _id = "g1";
    private string _name = "Science-Fiction";

    public Genre Build()
    {
        return new Genre
        {
            Id = _id,
            Name = _name
        };
    }

    public GenreBuilder WithId(string id)
    {
        _id = id;
        return this;
    }

    public GenreBuilder WithName(string name)
    {
        _name = name;
        return this;
    }
}