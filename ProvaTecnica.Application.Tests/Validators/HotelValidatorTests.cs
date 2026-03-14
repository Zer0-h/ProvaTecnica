using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Application.Validators;

namespace ProvaTecnica.Application.Tests.Validators;

public class HotelValidatorTests
{
    private readonly Fixture _fixture;

    public HotelValidatorTests()
    {
        _fixture = new Fixture();
    }

    #region Validate

    [Fact]
    public void Hotel_ValidInputs_ReturnsNoErrors()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();

        // Act
        var result = HotelValidator.Validate(name, address);

        // Assert
        result.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Hotel_EmptyOrWhitespaceName_ReturnsError(string name)
    {
        // Arrange
        var address = _fixture.Create<string>();

        // Act
        var result = HotelValidator.Validate(name, address);

        // Assert
        result.Should().ContainSingle(e => e.Contains("Name is required"));
    }

    [Fact]
    public void Hotel_NameOver200Chars_ReturnsError()
    {
        // Arrange
        var name = new string('A', 201);
        var address = _fixture.Create<string>();

        // Act
        var result = HotelValidator.Validate(name, address);

        // Assert
        result.Should().ContainSingle(e => e.Contains("200"));
    }

    [Fact]
    public void Hotel_EmptyAddress_ReturnsError()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = "";

        // Act
        var result = HotelValidator.Validate(name, address);

        // Assert
        result.Should().ContainSingle(e => e.Contains("Address is required"));
    }

    [Fact]
    public void Hotel_BothFieldsInvalid_ReturnsTwoErrors()
    {
        // Arrange
        var name = "";
        var address = "";

        // Act
        var result = HotelValidator.Validate(name, address);

        // Assert
        result.Should().HaveCount(2);
    }

    #endregion Validate
}