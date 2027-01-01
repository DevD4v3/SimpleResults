namespace SimpleResults.Tests.Core;

public class ListedResultOfTTests
{
    [Test]
    public void ListedResultOfT_ShouldCreateInstanceWithDefaultValues()
    {
        // Arrange
        var expectedMessage = ResponseMessages.Error;

        // Act
        var actual = new ListedResult<Person>();

        // Asserts
        actual.Data.Should().BeEmpty();
        actual.IsSuccess.Should().BeFalse();
        actual.IsFailed.Should().BeTrue();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.Failure);
    }

    [Test]
    public void ImplicitOperator_WhenConvertedFromResultType_ShouldReturnListedResultOfT()
    {
        // Arrange
        var expectedMessage = ResponseMessages.NotFound;

        // Act
        ListedResult<Person> actual = Result.NotFound();

        // Asserts
        actual.Data.Should().BeEmpty();
        actual.IsSuccess.Should().BeFalse();
        actual.IsFailed.Should().BeTrue();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.NotFound);
    }

    [Test]
    public void ImplicitOperator_WhenConvertedFromResultOfEnumerableType_ShouldReturnListedResultOfT()
    {
        // Arrange
        IEnumerable<Person> expectedData = new List<Person>();
        Result<IEnumerable<Person>> result = Result.Success(expectedData);
        var expectedMessage = ResponseMessages.Success;

        // Act
        ListedResult<Person> actual = result;

        // Asserts
        actual.Data.Should().BeEquivalentTo(expectedData);
        actual.IsSuccess.Should().BeTrue();
        actual.IsFailed.Should().BeFalse();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.Ok);
    }

    [Test]
    public void ImplicitOperator_WhenConvertedFromResultOfListType_ShouldReturnListedResultOfT()
    {
        // Arrange
        var expectedData = new List<Person>();
        var expectedMessage = ResponseMessages.Success;
        Result<List<Person>> result = Result.Success(expectedData);

        // Act
        ListedResult<Person> actual = result;

        // Asserts
        actual.Data.Should().BeEquivalentTo(expectedData);
        actual.IsSuccess.Should().BeTrue();
        actual.IsFailed.Should().BeFalse();
        actual.Message.Should().Be(expectedMessage);
        actual.Errors.Should().BeEmpty();
        actual.Status.Should().Be(ResultStatus.Ok);
    }

    [Test]
    public void ImplicitOperator_WhenConvertedFromResultOfArrayType_ShouldReturnListedResultOfT()
    {
        // Arrange
        var expectedData = new Person[]
        {
            new() { Name = "Test" }
        };
        var expectedMessage = ResponseMessages.Success;
        Result<Person[]> result = Result.Success(expectedData);

        // Act
        ListedResult<Person> actual = result;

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
        IEnumerable<Person> expectedData =
        [
            new() { Name = "Bob" },
            new() { Name = "Alice" }
        ];

        ListedResult<Person> result = Result.Success(expectedData);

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
        ListedResult<Person> result = Result.Failure();

        // Act
        bool actual = result.TryGetValue(out IEnumerable<Person> value);

        // Assert
        actual.Should().BeFalse();
        value.Should().BeEquivalentTo(expectedData);
    }
}
