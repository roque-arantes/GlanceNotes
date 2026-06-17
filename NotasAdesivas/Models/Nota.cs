namespace NotasAdesivas.Models;

public class Nota
{
    public int Id { get; init; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public string ColorHex { get; set; } = "#edc453";
}