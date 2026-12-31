using JK.Fixed.Configuration;

namespace JK.Fixed.Tests;

[FixedSerializable]
public class OrderedSampleObject
{
    [FixedColumn(3, Order = 3, PaddingCharacter = '_')]
    public string First { get; set; }

    [FixedColumn(3, Order = 1, PaddingCharacter = '_')]
    public string Second { get; set; }

    [FixedColumn(3, Order = 2, PaddingCharacter = '_')]
    public string Third { get; set; }
}
