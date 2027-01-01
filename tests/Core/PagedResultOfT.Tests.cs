namespace SimpleResults.Tests.Core;

public class PagedResultOfTTests
{
    [Test]
    public void PagedResultOfT_ShouldCreateInstanceWithDefaultValues()
    {
        // Arrange
        var expectedMessage = ResponseMessages.Error;

        // Act
        var actual = new PagedResult<Person>();

        // Asserts
        actual.Data.Should().BeEmpty();
        actual.PagedInfo.Should().BeNull();
        actual.IsSuccess.Should().BeFalse();
        actual.IsFailed.Should().BeTrue();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.Failure);
    }

    [Test]
    public void ImplicitOperator_WhenConvertedFromResultType_ShouldReturnPagedResultOfT()
    {
        // Arrange
        var expectedMessage = ResponseMessages.NotFound;

        // Act
        PagedResult<Person> actual = Result.NotFound();

        // Asserts
        actual.Data.Should().BeEmpty();
        actual.PagedInfo.Should().BeNull();
        actual.IsSuccess.Should().BeFalse();
        actual.IsFailed.Should().BeTrue();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.NotFound);
    }

    [Test]
    public void TryGetValue_WhenResultIsSuccessful_ShouldReturnTrueAndData()
    {
        // Arrange
        IEnumerable<Person> expectedData =
        [
            new() { Name = "Bob" },
            new() { Name = "Alice" }
        ];

        PagedResult<Person> result = new()
        {
            IsSuccess = true,
            Data = expectedData
        };

        // Act
        bool actual = result.TryGetValue(out IEnumerable<Person> value);

        // Assert
        actual.Should().BeTrue();
        value.Should().BeEquivalentTo(expectedData);
    }

    [Test]
    public void TryGetValue_WhenResultIsFailed_ShouldReturnFalseAndData()
    {
        // Arrange
        var expectedData = Enumerable.Empty<Person>();

        PagedResult<Person> result = new()
        {
            Data = expectedData
        };

        // Act
        bool actual = result.TryGetValue(out IEnumerable<Person> value);

        // Assert
        actual.Should().BeFalse();
        value.Should().BeEquivalentTo(expectedData);
    }
}
