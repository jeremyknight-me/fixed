using JK.Fixed.Configuration;

namespace JK.Fixed.Tests;

public class ColumnOrderTests
{
    [Fact]
    public void Should_Write_Columns_By_Order()
    {
        OrderedRecord[] items = [new() { Section = "A", Code = "12", Area = "XYZ", End = "!" }];

        Assert.Equal("A12XYZ!", Assert.Single(FixedSerializer.Serialize(items)));
        Assert.Equal("A12XYZ!", Assert.Single(OrderedRecordFixedSerializer.Serialize(items)));
    }

    [Fact]
    public void Should_Read_Columns_By_Order()
    {
        string[] lines = ["A12XYZ!"];

        AssertColumns(Assert.Single(FixedSerializer.Deserialize<OrderedRecord>(lines)));
        AssertColumns(Assert.Single(OrderedRecordFixedSerializer.Deserialize(lines)));
    }

    private static void AssertColumns(OrderedRecord item)
    {
        Assert.Equal("A", item.Section);
        Assert.Equal("12", item.Code);
        Assert.Equal("XYZ", item.Area);
        Assert.Equal("!", item.End);
    }
}

[FixedSerializable]
public class OrderedRecord
{
    [FixedColumn(1, Order = 20)]
    public string End { get; set; }

    [FixedColumn(2, Order = 10)]
    public string Code { get; set; }

    [FixedColumn(1)]
    public string Section { get; set; }

    [FixedColumn(3, Order = 10)]
    public string Area { get; set; }
}
