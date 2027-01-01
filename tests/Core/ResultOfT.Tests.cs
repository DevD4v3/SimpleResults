namespace SimpleResults.Tests.Core;

public class ResultOfTTests
{
    [Test]
    public void ResultOfT_ShouldCreateInstanceWithDefaultValues()
    {
        // Arrange
        var expectedMessage = ResponseMessages.Error;

        // Act
        var actual = new Result<Person>();

        // Asserts
        actual.Data.Should().BeNull();
        actual.IsSuccess.Should().BeFalse();
        actual.IsFailed.Should().BeTrue();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.Failure);
    }

    [Test]
    public void ImplicitOperator_WhenConvertedFromResultType_ShouldReturnResultOfT()
    {
        // Arrange
        var expectedMessage = ResponseMessages.NotFound;

        // Act
        Result<List<Person>> actual = Result.NotFound();

        // Asserts
        actual.Data.Should().BeNull();
        actual.IsSuccess.Should().BeFalse();
        actual.IsFailed.Should().BeTrue();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.NotFound);
    }

    [Test]
    public void ImplicitOperator_WhenConvertedFromValueOfT_ShouldReturnResultOfT()
    {
        // Arrange
        var expectedData = new List<Person>
        {
            new() { Name = "Bob" },
            new() { Name = "Alice" }
        };
        var expectedMessage = ResponseMessages.Success;

        // Act
        Result<List<Person>> actual = expectedData;

        // Asserts
        actual.Data.Should().BeEquivalentTo(expectedData);
        actual.IsSuccess.Should().BeTrue();
        actual.IsFailed.Should().BeFalse();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.Ok);
    }

    [Test]
    public void TryGetValue_WhenResultIsSuccessful_ShouldReturnTrueAndData()
    {
        // Arrange
        var expectedData = new Person { Name = "Bob" };
        Result<Person> result = Result.Success(expectedData);

        // Act
        bool actual = result.TryGetValue(out Person value);

        // Assert
        actual.Should().BeTrue();
        value.Should().BeSameAs(expectedData);
    }

    [Test]
    public void TryGetValue_WhenResultIsFailed_ShouldReturnFalseAndDefaultData()
    {
        // Arrange
        Result<Person> result = Result.NotFound();

        // Act
        bool actual = result.TryGetValue(out Person value);

        // Assert
        actual.Should().BeFalse();
        value.Should().BeNull();
    }
}
