namespace JK.Fixed.Tests;

public class GenerationOrderedTests : OrderedTestBase
{
    public override IEnumerable<OrderedSampleObject> Deserialize(IEnumerable<string> lines)
        => OrderedSampleObjectFixedSerializer.Deserialize(lines);

    public override IEnumerable<string> Serialize(IEnumerable<OrderedSampleObject> items)
        => OrderedSampleObjectFixedSerializer.Serialize(items);
}
