using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FilmApi.Models;
using Xunit;

namespace FilmApi.Tests;

/// <summary>
/// Tests d'intégration : HTTP → API → Service → Repository → MongoDB.
/// </summary>
public sealed class FilmApiIntegrationTests : IClassFixture<MongoFixture>, IAsyncLifetime, IDisposable
{
    private readonly MongoFixture _mongo;
    private readonly FilmApiAppFactory _factory;
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public FilmApiIntegrationTests(MongoFixture mongo)
    {
        _mongo = mongo;
        _factory = new FilmApiAppFactory(mongo);
        _client = _factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _mongo.InitializeAsync();
        await _mongo.ClearFilmsAsync();
    }

    public void Dispose() => _factory.Dispose();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task POST_films_Returns_201()
    {
        // Arrange
        var director = new DirectorBuilder().WithId("d1").WithLastName("Dupont").WithFirstName("Jean").WithNationality("FR");
        var genre = new GenreBuilder().WithId("g1").WithName("Drame");
        var country = new CountryBuilder().WithCode("FR").WithName("France");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Mon Film")
            .WithSummary("Résumé.")
            .WithYear(2024)
            .WithDurationMinutes(90)
            .WithReleaseDate(null)
            .WithDirector(director)
            .WithGenre(genre)
            .WithProductionCountry(country)
            .Build();

        // Act
        var response = await _client.PostAsJsonAsync("/films", request, JsonOptions);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task POST_films_Returns_FilmId()
    {
        // Arrange
        var director = new DirectorBuilder().WithId("d1").WithLastName("Dupont").WithFirstName("Jean").WithNationality("FR");
        var genre = new GenreBuilder().WithId("g1").WithName("Drame");
        var country = new CountryBuilder().WithCode("FR").WithName("France");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Mon Film")
            .WithSummary("Résumé.")
            .WithYear(2024)
            .WithDurationMinutes(90)
            .WithReleaseDate(null)
            .WithDirector(director)
            .WithGenre(genre)
            .WithProductionCountry(country)
            .Build();

        // Act
        var response = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        var film = await response.Content.ReadFromJsonAsync<Film>(JsonOptions);
        
        // Assert
        Assert.NotNull(film);
        Assert.False(string.IsNullOrEmpty(film.Id));
    }
    
    [Fact]
    public async Task POST_films_Returns_FilmYear()
    {
        // Arrange
        var director = new DirectorBuilder().WithId("d1").WithLastName("Dupont").WithFirstName("Jean").WithNationality("FR");
        var genre = new GenreBuilder().WithId("g1").WithName("Drame");
        var country = new CountryBuilder().WithCode("FR").WithName("France");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Mon Film")
            .WithSummary("Résumé.")
            .WithYear(2024)
            .WithDurationMinutes(90)
            .WithReleaseDate(null)
            .WithDirector(director)
            .WithGenre(genre)
            .WithProductionCountry(country)
            .Build();

        // Act
        var response = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        var film = await response.Content.ReadFromJsonAsync<Film>(JsonOptions);
        
        // Assert
        Assert.NotNull(film);
        Assert.Equal(2024, film.Year);
    }

    [Fact]
    public async Task POST_films_Returns_FilmTitle()
    {
        // Arrange
        var director = new DirectorBuilder().WithId("d1").WithLastName("Dupont").WithFirstName("Jean").WithNationality("FR");
        var genre = new GenreBuilder().WithId("g1").WithName("Drame");
        var country = new CountryBuilder().WithCode("FR").WithName("France");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Mon Film")
            .WithSummary("Résumé.")
            .WithYear(2024)
            .WithDurationMinutes(90)
            .WithReleaseDate(null)
            .WithDirector(director)
            .WithGenre(genre)
            .WithProductionCountry(country)
            .Build();

        // Act
        var response = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        var film = await response.Content.ReadFromJsonAsync<Film>(JsonOptions);

        // Assert
        Assert.NotNull(film);
        Assert.Equal("Mon Film", film.Title);
    }

    [Fact]
    public async Task GET_films_id_Returns_200()
    {
        // Arrange
        var director = new DirectorBuilder().WithId("d2").WithLastName("Martin").WithFirstName("Marie").WithNationality("FR");
        var genre = new GenreBuilder().WithId("g2").WithName("Comédie");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Mon Film")
            .WithSummary("Résumé.")
            .WithYear(2024)
            .WithDurationMinutes(90)
            .WithReleaseDate(null)
            .WithDirector(director)
            .WithGenre(genre)
            .WithProductionCountry(null)
            .Build();
        var postResponse = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        postResponse.EnsureSuccessStatusCode();
        var created = await postResponse.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created);

        // Act
        var response = await _client.GetAsync($"/films/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GET_films_id_Returns_DirectorLastName()
    {
        // Arrange
        var director = new DirectorBuilder().WithId("d2").WithLastName("Martin").WithFirstName("Marie").WithNationality("FR");
        var genre = new GenreBuilder().WithId("g2").WithName("Comédie");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Mon Film")
            .WithSummary("Résumé.")
            .WithYear(2024)
            .WithDurationMinutes(90)
            .WithReleaseDate(null)
            .WithDirector(director)
            .WithGenre(genre)
            .WithProductionCountry(null)
            .Build();
        var postResponse = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        postResponse.EnsureSuccessStatusCode();
        var created = await postResponse.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created);

        // Act
        var response = await _client.GetAsync($"/films/{created.Id}");
        var film = await response.Content.ReadFromJsonAsync<Film>(JsonOptions);
        
        // Assert
        Assert.NotNull(film);
        Assert.Equal("Martin", film.Director.LastName);   
    }

    [Fact]
    public async Task GET_films_id_Returns_FilmId()
    {
        // Arrange
        var director = new DirectorBuilder().WithId("d2").WithLastName("Martin").WithFirstName("Marie").WithNationality("FR"); 
        var genre = new GenreBuilder().WithId("g2").WithName("Comédie");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Mon Film")
            .WithSummary("Résumé.")
            .WithYear(2024)
            .WithDurationMinutes(90)
            .WithReleaseDate(null)
            .WithDirector(director)
            .WithGenre(genre)
            .WithProductionCountry(null)
            .Build();
        var postResponse = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        postResponse.EnsureSuccessStatusCode();
        var created = await postResponse.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created);

        // Act
        var response = await _client.GetAsync($"/films/{created.Id}");
        var film = await response.Content.ReadFromJsonAsync<Film>(JsonOptions);
        
        // Assert
        Assert.NotNull(film);
        Assert.Equal(created.Id, film.Id);
    }
    
    [Fact]
    public async Task GET_films_id_Returns_FilmTitle()
    {
        // Arrange
        var director = new DirectorBuilder().WithId("d2").WithFirstName("Marie").WithLastName("Martin").WithNationality("FR");
        var genre = new GenreBuilder().WithId("g2").WithName("Comédie");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Film pour GET")
            .WithSummary("Résumé GET")
            .WithYear(2023)
            .WithDurationMinutes(100)
            .WithReleaseDate(null)
            .WithDirector(director)
            .WithGenre(genre)
            .WithProductionCountry(null)
            .Build();
        
        var postResponse = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        postResponse.EnsureSuccessStatusCode();
        var created = await postResponse.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created);

        // Act
        var response = await _client.GetAsync($"/films/{created.Id}");
        var film = await response.Content.ReadFromJsonAsync<Film>(JsonOptions);
        
        // Assert
        Assert.NotNull(film);
        Assert.Equal("Film pour GET", film.Title);
    }
}
