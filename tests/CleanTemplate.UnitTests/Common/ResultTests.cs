using CleanTemplate.Application.Common;

namespace CleanTemplate.UnitTests.Common;

public class ResultTests
{
    private static readonly Error _error = Error.Conflict("Test.Conflict", "Something is in the way.");

    [Fact]
    public void Value_converts_to_a_successful_result()
    {
        Result<int> result = 42;

        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Error_converts_to_a_failed_result()
    {
        Result<int> result = _error;

        Assert.False(result.IsSuccess);
        Assert.Equal(_error, result.Error);
    }

    [Fact]
    public void Reading_the_value_of_a_failed_result_throws()
    {
        Result<int> result = _error;

        Assert.Throws<InvalidOperationException>(() => result.Value);
    }
}
