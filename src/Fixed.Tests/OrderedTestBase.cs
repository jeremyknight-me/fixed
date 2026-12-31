namespace JK.Fixed.Tests;

public abstract class OrderedTestBase : SerializationTests<OrderedSampleObject>
{
    [Fact]
    public void Should_Read_Fixed_Text_Using_Column_Order()
    {
        IEnumerable<OrderedSampleObject> items = Deserialize(["B__C__A__"]);

        Assert.Collection(items,
            item =>
            {
                Assert.Equal("A", item.First);
                Assert.Equal("B", item.Second);
                Assert.Equal("C", item.Third);
            });
    }

    [Fact]
    public void Should_Write_Fixed_Text_Using_Column_Order()
    {
        IEnumerable<string> lines = Serialize([
            new OrderedSampleObject
            {
                First = "A",
                Second = "B",
                Third = "C"
            }
        ]);

        Assert.Collection(lines,
            line => Assert.Equal("B__C__A__", line));
    }
}
