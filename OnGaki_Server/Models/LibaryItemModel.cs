using System;

namespace OnGaki_Server.Models;

public class LibraryItemModel
{
    public string ItemType { get; set; } = null!;
    public Guid ItemId { get; set; }

    public string Title { get; set; } = null!;
    public DateTime AddedAt { get; set; }

    public string? ImageUrl {get; set;}

    public bool IsPinned { get; set; }
    public int? Position { get; set; }
    public DateTime? LastOpenedAt { get; set; }
}
