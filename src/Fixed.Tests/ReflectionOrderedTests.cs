namespace JK.Fixed.Tests;

public class ReflectionOrderedTests : OrderedTestBase
{
    public override IEnumerable<OrderedSampleObject> Deserialize(IEnumerable<string> lines)
        => FixedSerializer.Deserialize<OrderedSampleObject>(lines);

    public override IEnumerable<string> Serialize(IEnumerable<OrderedSampleObject> items)
        => FixedSerializer.Serialize(items);
}
