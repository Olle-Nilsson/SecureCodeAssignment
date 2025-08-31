namespace todo.api.Entities;

public class TodoItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Value { get; set; } = "";
}
