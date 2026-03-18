using FilmApi.Models;

namespace FilmApi.Tests;

public class CountryBuilder
{
    private string _code = "US";
    private string _name = "États-Unis";

    public Country Build()
    {
        return new Country
        {
            Code = _code,
            Name = _name
        };
    }

    public CountryBuilder WithCode(string code)
    {
        _code = code;
        return this;
    }

    public CountryBuilder WithName(string name)
    {
        _name = name;
        return this;
    }
}