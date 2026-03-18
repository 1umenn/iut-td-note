using FilmApi.Models;

namespace FilmApi.Tests;

public class FilmBuilder
{
    private string _id = "film1";
    private string _title = "Dune";
    private string _summary = "Un jeune duc...";
    private int _year = 2021;
    private int _durationMinutes = 155;
    private DateTime _releaseDate = new DateTime(2021, 9, 15);
    private DirectorBuilder _director = new DirectorBuilder();
    private List<GenreBuilder> _genres = new List<GenreBuilder>();
    private List<ActorBuilder> _actors = new List<ActorBuilder>();
    private CountryBuilder _productionCountry = new CountryBuilder();

    public Film Build()
    {
        return new Film
        {
            Id = _id,
            Title = _title,
            Summary = _summary,
            Year = _year,
            ReleaseDate = _releaseDate,
            DurationMinutes = _durationMinutes,
            Director = _director.Build(),
            Genres = _genres.Select(x => x.Build()).ToList(),
            Actors = _actors.Select(x => x.Build()).ToList(),
            ProductionCountry = _productionCountry.Build()
        };
    }

    public FilmBuilder WithDurationMinutes(int durationMinutes)
    {
        _durationMinutes = durationMinutes;
        return this;
    }

    public FilmBuilder WithReleaseDate(DateTime releaseDate)
    {
        _releaseDate = releaseDate;
        return this;
    }

    public FilmBuilder WithSummary(string summary)
    {
        _summary = summary;
        return this;
    }

    public FilmBuilder WithProductionCountry(CountryBuilder productionCountry)
    {
        _productionCountry = productionCountry;
        return this;
    }

    public FilmBuilder WithId(string id)
    {
        _id = id;
        return this;
    }

    public FilmBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }
    
    public FilmBuilder WithYear(int year)
    {
        _year = year;
        return this;
    }
    
    public FilmBuilder WithDirector(DirectorBuilder director)
    {
        _director = director;
        return this;
    }

    public FilmBuilder WithGenre(GenreBuilder genre)
    {
        _genres.Add(genre);
        return this;
    }
    
    public FilmBuilder WithActors(ActorBuilder actor)
    {
        _actors.Add(actor);
        return this;
    }
}