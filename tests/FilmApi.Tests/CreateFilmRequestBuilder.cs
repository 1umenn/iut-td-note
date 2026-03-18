using FilmApi.Models;
using Microsoft.AspNetCore.Identity;

namespace FilmApi.Tests;

public class CreateFilmRequestBuilder
{
    private string _title  = "Dune";
    private string _summary = "Un jeune duc...";
    private int _year = 2021;
    private int _durationMinutes = 155;
    private DateTime? _releaseDate = new DateTime(2021, 9, 15);
    private DirectorBuilder _director = new DirectorBuilder();
    private List<GenreBuilder> _genres = new List<GenreBuilder>();
    private List<ActorBuilder> _actors = new List<ActorBuilder>();
    private CountryBuilder? _productionCountry = new CountryBuilder();

    public CreateFilmRequest Build()
    {
        return new CreateFilmRequest(
            Title: _title,
            Summary: _summary,
            Year: _year,
            DurationMinutes: _durationMinutes,
            ReleaseDate: _releaseDate,
            Director: _director.Build(),
            Genres: _genres.Select(x => x.Build()).ToList(),
            Actors: _actors.Select(x => x.Build()).ToList(),
            ProductionCountry: _productionCountry?.Build()
        );
    }
    
    public CreateFilmRequestBuilder WithProductionCountry(CountryBuilder? country)
    {
        _productionCountry = country;
        return this;
    }
    
    public CreateFilmRequestBuilder WithDirector(DirectorBuilder director)
    {
        _director = director;
        return this;
    }
    
    public CreateFilmRequestBuilder WithGenre(GenreBuilder genre)
    {
        _genres.Add(genre);
        return this;
    }
    
    public CreateFilmRequestBuilder WithActor(ActorBuilder actor)
    {
        _actors.Add(actor);
        return this;
    }

    public CreateFilmRequestBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }
    
    public CreateFilmRequestBuilder WithSummary(string summary)
    {
        _summary = summary;
        return this;
    }
    
    public CreateFilmRequestBuilder WithYear(int year)
    {
        _year = year;
        return this;
    }
    
    public CreateFilmRequestBuilder WithDurationMinutes(int durationMinutes)
    {
        _durationMinutes = durationMinutes;
        return this;
    }
    
    public CreateFilmRequestBuilder WithReleaseDate(DateTime? releaseDate)
    {
        _releaseDate = releaseDate;
        return this;
    }
}