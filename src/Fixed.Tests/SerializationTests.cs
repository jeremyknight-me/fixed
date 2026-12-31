namespace JK.Fixed.Tests;

public abstract class SerializationTests<T>
{
    public abstract IEnumerable<string> Serialize(IEnumerable<T> items);
    public abstract IEnumerable<T> Deserialize(IEnumerable<string> lines);
}
