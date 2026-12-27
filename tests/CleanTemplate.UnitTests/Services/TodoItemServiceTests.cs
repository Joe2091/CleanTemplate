using CleanTemplate.Application.Common;
using CleanTemplate.Application.DTOs;
using CleanTemplate.Application.Interfaces;
using CleanTemplate.Application.Services;
using CleanTemplate.Domain.Entities;
using CleanTemplate.Domain.Enums;
using NSubstitute;

namespace CleanTemplate.UnitTests.Services;

public class TodoItemServiceTests
{
    private readonly IRepository<TodoItem> _repository = Substitute.For<IRepository<TodoItem>>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TodoItemService _service;

    public TodoItemServiceTests()
    {
        _service = new TodoItemService(_repository, _unitOfWork);
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Create_saves_the_item()
    {
        var created = await _service.CreateAsync(new CreateTodoItemRequest("Title"), Token);

        _repository.Received(1).Add(Arg.Is<TodoItem>(item => item.Id == created.Id && item.Title == "Title"));
        await _unitOfWork.Received(1).SaveChangesAsync(Token);
    }

    [Fact]
    public async Task Update_changes_and_saves_the_item()
    {
        var item = new TodoItem("Before", "Description", TodoPriority.Low);
        _repository.GetByIdAsync(item.Id, Token).Returns(item);

        var result = await _service.UpdateAsync(
            item.Id,
            new UpdateTodoItemRequest("After", null, TodoPriority.High, true),
            Token);

        Assert.True(result.IsSuccess);
        Assert.Equal("After", item.Title);
        Assert.Null(item.Description);
        Assert.Equal(TodoPriority.High, item.Priority);
        Assert.True(item.IsCompleted);
        await _unitOfWork.Received(1).SaveChangesAsync(Token);
    }

    [Fact]
    public async Task Update_of_a_missing_item_fails_without_saving()
    {
        var result = await _service.UpdateAsync(
            Guid.NewGuid(),
            new UpdateTodoItemRequest("Title", null, TodoPriority.Low, false),
            Token);

        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_of_a_missing_item_fails_without_saving()
    {
        var result = await _service.DeleteAsync(Guid.NewGuid(), Token);

        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
