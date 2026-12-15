using System.IO;
using System.Linq;

using DvergrHeadlamp.Headlamps;

using Newtonsoft.Json.Linq;

using Xunit;

using Level = DvergrHeadlamp.Headlamps.HeadlampBrightness.Level;

namespace DvergrHeadlamp.Tests;

public class HeadlampTests
{
    [Fact]
    public void EveryColourIsItsOwnItemWithItsOwnIngredient()
    {
        Assert.Equal(HeadlampColour.All.Count, HeadlampColour.All.Select(colour => colour.Prefab).Distinct().Count());
        Assert.Equal(HeadlampColour.All.Count, HeadlampColour.All.Select(colour => colour.Ingredient).Distinct().Count());
        Assert.Equal([HeadlampColour.Neutral], HeadlampColour.All.Where(colour => colour.IsNeutral));
        Assert.All(HeadlampColour.All, colour => Assert.Same(colour, HeadlampColour.Of(colour.Prefab)));
    }

    [Fact]
    public void OtherItemsAreNotHeadlamps()
    {
        Assert.Null(HeadlampColour.Of("HelmetDverger"));
        Assert.Null(HeadlampColour.Of((string)null));
        Assert.Null(HeadlampColour.Of((ItemDrop.ItemData)null));
        Assert.Null(HeadlampColour.Of(new ItemDrop.ItemData()));
    }

    [Fact]
    public void TheKeyGoesThroughEveryLevelAndBackToDim()
    {
        Assert.Equal(Level.Normal, HeadlampBrightness.Next(Level.Dim));
        Assert.Equal(Level.Bright, HeadlampBrightness.Next(Level.Normal));
        Assert.Equal(Level.Off, HeadlampBrightness.Next(Level.Bright));
        Assert.Equal(Level.Dim, HeadlampBrightness.Next(Level.Off));
    }

    [Fact]
    public void BrighterLevelsGiveMoreLight()
    {
        Assert.Equal(0f, HeadlampBrightness.Factor(Level.Off));
        Assert.Equal(1f, HeadlampBrightness.Factor(Level.Normal));
        Assert.InRange(HeadlampBrightness.Factor(Level.Dim), 0.1f, 0.9f);
        Assert.True(HeadlampBrightness.Factor(Level.Bright) > 1f);
    }

    [Fact]
    public void EveryColourAndLevelHasEnglishText()
    {
        using StreamReader reader = new(typeof(HeadlampColour).Assembly.GetManifestResourceStream("DvergrHeadlamp.Translations.English.json"));
        JObject english = JObject.Parse(reader.ReadToEnd());

        Assert.All(HeadlampColour.All, colour => Assert.Contains(colour.Token.TrimStart('$'), english));
        Assert.All(System.Enum.GetNames<Level>(), level => Assert.Contains("dvergrheadlamp_level_" + level.ToLowerInvariant(), english));
    }
}
