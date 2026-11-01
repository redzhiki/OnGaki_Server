using System;

namespace OnGaki_Server.Models;

public class SearchResultItem
{
    public Guid Id {get; set;}
    public string Kind {get; set;} = null!;
    public string Title {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public string? ImagePath {get; set;}
    public List<CreatorsItemModel> Creators {get; set;} = new();
}

public class CreatorsItemModel
{
    public Guid Id {get; set;}
    public string Kind {get; set;} = null!;
    public string Name {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public int Position {get; set;}
}
