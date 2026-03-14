using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Application.Validators;

namespace ProvaTecnica.Application.Tests.Validators;

public class ClientValidatorTests
{
    private readonly Fixture _fixture;

    public ClientValidatorTests()
    {
        _fixture = new Fixture();
    }

    #region Validate

    [Fact]
    public void Client_ValidInputs_ReturnsNoErrors()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();
        var phone = new string('1', 9);

        // Act
        var result = ClientValidator.Validate(name, address, phone);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void Client_EmptyPhone_ReturnsError()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();
        var phone = "";

        // Act
        var result = ClientValidator.Validate(name, address, phone);

        // Assert
        result.Should().ContainSingle(e => e.Contains("Phone is required"));
    }

    [Fact]
    public void Client_PhoneOver50Chars_ReturnsError()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();
        var phone = new string('1', 51);

        // Act
        var result = ClientValidator.Validate(name, address, phone);

        // Assert
        result.Should().ContainSingle(e => e.Contains("50"));
    }

    [Fact]
    public void Client_AllFieldsInvalid_ReturnsMultipleErrors()
    {
        // Arrange
        var name = "";
        var address = "";
        var phone = "";

        // Act
        var result = ClientValidator.Validate(name, address, phone);

        // Assert
        result.Should().HaveCountGreaterThan(1);
    }

    #endregion Validate
}