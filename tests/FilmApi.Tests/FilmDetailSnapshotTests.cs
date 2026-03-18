using FilmApi.Models;
using FilmApi.Services;
using FilmApi.Repositories;
using NSubstitute;
using Xunit;
using VerifyXunit;

namespace FilmApi.Tests;

public class FilmDetailSnapshotTests
{
    [Fact]
    public async Task GetById_Returns_Complex_Film_Structure()
    {
        var substituteRepo = Substitute.For<IFilmRepository>();
        var director = new DirectorBuilder();
        var actor1 = new ActorBuilder().WithRole("Paul Atréides");
        var actor2 = new ActorBuilder().WithId("a2").WithLastName("Zendaya").WithFirstName("").WithRole("Chani");
        var genre1 = new GenreBuilder().WithId("g1").WithName("Science-Fiction");
        var genre2 = new GenreBuilder().WithId("g2").WithName("Aventure");
        var country = new CountryBuilder().WithCode("US").WithName("États-Unis");

        var film = new FilmBuilder()
            .WithId("film-abc-123")
            .WithTitle("Dune")
            .WithActors(actor1).WithActors(actor2)
            .WithGenre(genre1).WithGenre(genre2)
            .WithYear(2021)
            .WithDurationMinutes(155)
            .WithDirector(director)
            .WithProductionCountry(country)
            .WithSummary("Sur la planète Arrakis...")
            .Build();
        substituteRepo.GetByIdAsync("film-abc-123").Returns(film);

        var service = new FilmService(substituteRepo);
        var result = await service.GetByIdAsync("film-abc-123");

        await Verify(result);
    }
}