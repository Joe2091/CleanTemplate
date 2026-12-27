using CleanTemplate.Domain.Entities;
using CleanTemplate.Domain.Enums;

namespace CleanTemplate.UnitTests.Domain;

public class TodoItemTests
{
    [Fact]
    public void New_item_is_not_completed()
    {
        var item = new TodoItem("Title", "Description", TodoPriority.High);

        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal("Title", item.Title);
        Assert.Equal("Description", item.Description);
        Assert.Equal(TodoPriority.High, item.Priority);
        Assert.False(item.IsCompleted);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_title_is_rejected(string title)
    {
        Assert.Throws<ArgumentException>(() => new TodoItem(title, null, TodoPriority.Low));
    }

    [Fact]
    public void Title_over_the_maximum_length_is_rejected()
    {
        var title = new string('a', TodoItem.TitleMaxLength + 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => new TodoItem(title, null, TodoPriority.Low));
    }
}
