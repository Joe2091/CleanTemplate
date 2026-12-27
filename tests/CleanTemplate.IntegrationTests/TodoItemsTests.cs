using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CleanTemplate.IntegrationTests;

public class TodoItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Url = "/api/todo-items";

    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Created_item_can_be_read_back()
    {
        var response = await _client.PostAsJsonAsync(Url, new { title = "Title", priority = "High" }, Token);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var item = await _client.GetFromJsonAsync<JsonElement>(response.Headers.Location, Token);

        Assert.Equal("Title", item.GetProperty("title").GetString());
        Assert.Equal("High", item.GetProperty("priority").GetString());
        Assert.False(item.GetProperty("isCompleted").GetBoolean());

        var createdAt = item.GetProperty("createdAtUtc").GetDateTime();
        Assert.Equal(DateTimeKind.Utc, createdAt.Kind);
        Assert.Equal(DateTime.UtcNow, createdAt, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Update_changes_the_item()
    {
        var location = await CreateAsync("Before");

        var response = await _client.PutAsJsonAsync(
            location,
            new { title = "After", priority = "Low", isCompleted = true },
            Token);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var item = await _client.GetFromJsonAsync<JsonElement>(location, Token);
        Assert.Equal("After", item.GetProperty("title").GetString());
        Assert.True(item.GetProperty("isCompleted").GetBoolean());
    }

    [Fact]
    public async Task Deleted_item_is_gone()
    {
        var location = await CreateAsync("Title");

        var deleted = await _client.DeleteAsync(location, Token);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);

        var response = await _client.GetAsync(location, Token);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("TodoItem.NotFound", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task List_is_paged_with_the_newest_first()
    {
        await CreateAsync("Older");
        await CreateAsync("Newer");

        var page = await _client.GetFromJsonAsync<JsonElement>($"{Url}?page=1&pageSize=1", Token);

        var item = Assert.Single(page.GetProperty("items").EnumerateArray());
        Assert.Equal("Newer", item.GetProperty("title").GetString());
        Assert.True(page.GetProperty("totalCount").GetInt32() >= 2);
    }

    [Theory]
    [InlineData("""{ "priority": "Low" }""")]
    [InlineData("""{ "title": "  " }""")]
    [InlineData("""{ "title": "Title", "priority": "Urgent" }""")]
    [InlineData("""{ "title": "Title", "priority": 1 }""")]
    public async Task Invalid_item_is_rejected(string json)
    {
        using var content = new StringContent(json, mediaType: new("application/json"));

        var response = await _client.PostAsync(Url, content, Token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("pageSize=101")]
    public async Task Invalid_page_is_rejected(string query)
    {
        var response = await _client.GetAsync($"{Url}?{query}", Token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<Uri> CreateAsync(string title)
    {
        var response = await _client.PostAsJsonAsync(Url, new { title }, Token);
        response.EnsureSuccessStatusCode();

        return response.Headers.Location!;
    }
}
