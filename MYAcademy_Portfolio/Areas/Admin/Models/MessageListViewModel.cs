using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Models;

public class MessageListViewModel
{
    public List<Message> Messages { get; set; } = new();
    public string? Search { get; set; }
    public string SortOrder { get; set; } = "date_desc";
    public int UnreadCount { get; set; }
    public int TotalCount { get; set; }
}