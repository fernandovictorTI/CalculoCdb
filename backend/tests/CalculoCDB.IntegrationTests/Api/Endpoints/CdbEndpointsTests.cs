using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CalculoCDB.Application.Commands;
using CalculoCDB.Application.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Shouldly;

namespace CalculoCDB.IntegrationTests.Api.Endpoints;

public class CdbEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly Dictionary<string, string?> TestConfiguration = new()
    {
        ["CdbRates:CdiPercentage"] = "0.9",
        ["CdbRates:TbPercentage"] = "108"
    };

    private readonly HttpClient _client;

    public CdbEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(TestConfiguration));

        }).CreateClient();
    }

    [Fact]
    public async Task Calculate_WithValidRequest_Returns200WithCorrectResult()
    {
        // Arrange
        var request = new CalculateCdbCommand(1000m, 2);

        // Act
        var response = await _client.PostAsJsonAsync("/api/investments/cdb/calculate", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<CdbCalculationResponse>();
        result.ShouldNotBeNull();
        result.InvestedAmount.ShouldBe(1000m);
        result.Months.ShouldBe(2);
        result.AppliedTaxes.ShouldHaveSingleItem();
        result.AppliedTaxes[0].Name.ShouldBe("IR");
        result.AppliedTaxes[0].Rate.ShouldBe(22.5m);
        result.GrossValue.ShouldBe(1019.53447840m);
        result.NetValue.ShouldBe(1015.13922076m);
        result.GrossProfit.ShouldBe(19.53447840m);
        result.NetProfit.ShouldBe(15.13922076m);
    }

    [Fact]
    public async Task Calculate_WithAmountZero_Returns400WithValidationErrors()
    {
        // Arrange
        var request = new CalculateCdbCommand(0m, 6);

        // Act
        var response = await _client.PostAsJsonAsync("/api/investments/cdb/calculate", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        using var body = await response.Content.ReadFromJsonAsync<JsonDocument>();
        body.ShouldNotBeNull();
        body.RootElement.GetProperty("type").GetString().ShouldBe("ValidationError");
        body.RootElement.GetProperty("errors").TryGetProperty("Amount", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Calculate_WithNegativeAmount_Returns400WithValidationErrors()
    {
        // Arrange
        var request = new CalculateCdbCommand(-100m, 6);

        // Act
        var response = await _client.PostAsJsonAsync("/api/investments/cdb/calculate", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        using var body = await response.Content.ReadFromJsonAsync<JsonDocument>();
        body.ShouldNotBeNull();
        body.RootElement.GetProperty("type").GetString().ShouldBe("ValidationError");
        body.RootElement.GetProperty("errors").TryGetProperty("Amount", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Calculate_WithMonthsEqualToOne_Returns400WithValidationErrors()
    {
        // Arrange
        var request = new CalculateCdbCommand(1000m, 1);

        // Act
        var response = await _client.PostAsJsonAsync("/api/investments/cdb/calculate", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        using var body = await response.Content.ReadFromJsonAsync<JsonDocument>();
        body.ShouldNotBeNull();
        body.RootElement.GetProperty("type").GetString().ShouldBe("ValidationError");
        body.RootElement.GetProperty("errors").TryGetProperty("Months", out _).ShouldBeTrue();
    }
}
