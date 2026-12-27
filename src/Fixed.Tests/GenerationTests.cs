using System.CodeDom.Compiler;
using System.Reflection;

namespace JK.Fixed.Tests;

public class GenerationTests : TestBase
{
    [Fact]
    public void Should_Mark_Serializer_As_Generated_Code()
    {
        var marker = typeof(SampleObjectFixedSerializer).GetCustomAttribute<GeneratedCodeAttribute>();

        Assert.NotNull(marker);
        Assert.Equal("JK.Fixed.Generation.FixedSerializerGenerator", marker.Tool);
        Assert.Equal(typeof(Configuration.FixedSerializableAttribute).Assembly.GetName().Version.ToString(), marker.Version);
    }

    public override IEnumerable<SampleObject> Deserialize(IEnumerable<string> lines)
        => SampleObjectFixedSerializer.Deserialize(lines);

    public override IEnumerable<string> Serialize(IEnumerable<SampleObject> items)
        => SampleObjectFixedSerializer.Serialize(items);
}
