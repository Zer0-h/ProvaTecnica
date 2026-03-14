using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Application.Validators;

namespace ProvaTecnica.Application.Tests.Validators;

public class HotelBookingValidatorTests
{
    private readonly Fixture _fixture;

    public HotelBookingValidatorTests()
    {
        _fixture = new Fixture();
    }

    #region Validate

    [Fact]
    public void Booking_ValidInputs_ReturnsNoErrors()
    {
        // Arrange
        var hotelId = _fixture.Create<int>();
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();
        var clientId = _fixture.Create<int>();

        // Act
        var result = HotelBookingValidator.Validate(hotelId, name, address, clientId);

        // Assert
        result.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Booking_InvalidHotelId_ReturnsError(int hotelId)
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();
        var clientId = _fixture.Create<int>();

        // Act
        var result = HotelBookingValidator.Validate(hotelId, name, address, clientId);

        // Assert
        result.Should().ContainSingle(e => e.Contains("HotelId"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Booking_InvalidClientId_ReturnsError(int clientId)
    {
        // Arrange
        var hotelId = _fixture.Create<int>();
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();

        // Act
        var result = HotelBookingValidator.Validate(hotelId, name, address, clientId);

        // Assert
        result.Should().ContainSingle(e => e.Contains("ClientId"));
    }

    [Fact]
    public void Booking_AllFieldsInvalid_ReturnsFourErrors()
    {
        // Arrange
        var hotelId = 0;
        var name = "";
        var address = "";
        var clientId = 0;

        // Act
        var result = HotelBookingValidator.Validate(hotelId, name, address, clientId);

        // Assert
        result.Should().HaveCount(4);
    }

    #endregion Validate
}