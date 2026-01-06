using SQLite;

namespace LunaCycle;

public class CycleLog
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Mood { get; set; } = string.Empty;
    public string Symptoms { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}