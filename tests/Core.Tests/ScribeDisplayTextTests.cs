namespace Scribe.Core.Tests;

public class ScribeDisplayTextTests
{
    [Fact]
    public void Task_IsItsText() =>
        Assert.Equal("Plant flax", ScribeDisplayText.Compose(ScribeBlockKind.Task, "Plant flax", null, 0, 0));

    [Fact]
    public void Tracker_IsItsCounterAndItemName() =>
        Assert.Equal("12 / 40 Flax", ScribeDisplayText.Compose(ScribeBlockKind.Tracker, "", "Flax", 12, 40));

    [Fact]
    public void Tracker_WithoutAName_IsTheCounterAlone() =>
        Assert.Equal("0 / 5", ScribeDisplayText.Compose(ScribeBlockKind.Tracker, "", null, 0, 5));

    [Fact]
    public void Link_IsItsNameElseItsText()
    {
        Assert.Equal("Flax page", ScribeDisplayText.Compose(ScribeBlockKind.Link, "", "Flax page", 0, 0));
        Assert.Equal("note", ScribeDisplayText.Compose(ScribeBlockKind.Link, "note", null, 0, 0));
    }
}
