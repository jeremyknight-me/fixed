namespace JK.Fixed.Tests;

public class GenerationTests : TestBase
{
    public override IEnumerable<SampleObject> Deserialize(IEnumerable<string> lines)
        => SampleObjectFixedSerializer.Deserialize(lines);

    public override IEnumerable<string> Serialize(IEnumerable<SampleObject> items)
        => SampleObjectFixedSerializer.Serialize(items);

    [Fact]
    public void GeneratedSerializer_HasGeneratedCodeMarker()
    {
        var attribute = typeof(SampleObjectFixedSerializer)
            .GetCustomAttributes(typeof(System.CodeDom.Compiler.GeneratedCodeAttribute), false)
            .Cast<System.CodeDom.Compiler.GeneratedCodeAttribute>()
            .Single();

        Assert.Equal("JK.Fixed", attribute.Tool);
            Assert.False(string.IsNullOrEmpty(attribute.Version));
    }
}
