using System;

namespace OnGaki_Server.Models;

public class HomeGroupSectionModel
{
    public string Title {get; set;} = null!;
    public string? Description {get; set;} //Перевод???
    public List<HomeSectionModel> Sections {get; set;} = new();
    public int Position {get; set;}
}

public class HomeSectionModel
{
    public Guid Id {get; set;}
    public string TypeSection {get; set;} = null!;
    public string Title {get; set;} = null!;
    public string? Description {get; set;} = null!; //Перевод???
    public int Position {get; set;}
}
