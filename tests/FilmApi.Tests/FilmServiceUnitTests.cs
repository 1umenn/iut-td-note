using FilmApi.Models;
using FilmApi.Repositories;
using FilmApi.Services;
using NSubstitute;
using Xunit;

namespace FilmApi.Tests;

/// <summary>
/// Tests unitaires du FilmService avec un mock du repository.
/// </summary>
public class FilmServiceUnitTests
{
    [Fact]
    public async Task CreateAsync_Calls_Repository_AddAsync_And_Returns_Film()
    {
        // ARRANGE
        var substituteRepo = Substitute.For<IFilmRepository>();
        var director = new DirectorBuilder();
        var genre = new GenreBuilder();
        var expectedFilm = new FilmBuilder()
            .WithGenre(genre)
            .WithDirector(director)
            .Build();
        
        // ACT
        substituteRepo
            .AddAsync(Arg.Any<Film>())
            .Returns(expectedFilm);
        var service = new FilmService(substituteRepo);
        var request = new CreateFilmRequestBuilder().Build();
        var result = await service.CreateAsync(request);

        // ASSERT
        Assert.Equal("film1", result.Id);
        Assert.Equal("Dune", result.Title);
        Assert.Equal(2021, result.Year);
        await substituteRepo
            .Received(1)
            .AddAsync(Arg.Is<Film>(f => f.Title == "Dune"));
    }

    [Fact]
    public async Task GetByIdAsync_Returns_Film_When_Exists()
    {
        // ARRANGE
        var substituteRepo = Substitute.For<IFilmRepository>();
        var director = new DirectorBuilder()
            .WithId("d2")
            .WithLastName("Nolan")
            .WithFirstName("Christopher")
            .WithNationality("GB");
        var film = new FilmBuilder().WithId("f2").WithTitle("Inception")
            .WithYear(2010)
            .WithDirector(director)
            .Build();

        // ACT
        substituteRepo.GetByIdAsync("f2").Returns(film);
        var service = new FilmService(substituteRepo);
        var result = await service.GetByIdAsync("f2");

        // ASSERT
        Assert.NotNull(result);
        Assert.Equal("Inception", result.Title);
        Assert.Equal("Nolan", result.Director.LastName);
    }

    [Fact]
    public async Task DeleteAsync_Returns_True_When_Repository_Deletes()
    {
        // ARRANGE
        var substituteRepo = Substitute.For<IFilmRepository>();
        
        // ACT
        substituteRepo.DeleteByIdAsync("f1").Returns(true);
        var service = new FilmService(substituteRepo);
        var result = await service.DeleteAsync("f1");
        
        // ASSERT
        Assert.True(result);
        await substituteRepo.Received(1).DeleteByIdAsync("f1");
    }

    [Fact]
    public async Task DeleteAsync_Returns_False_When_Not_Found()
    {
        // ARRANGE
        var substituteRepo = Substitute.For<IFilmRepository>();

        // ACT
        substituteRepo.DeleteByIdAsync("missing").Returns(false);
        var service = new FilmService(substituteRepo);
        var result = await service.DeleteAsync("missing");

        // ASSERT
        Assert.False(result);
    }
}
