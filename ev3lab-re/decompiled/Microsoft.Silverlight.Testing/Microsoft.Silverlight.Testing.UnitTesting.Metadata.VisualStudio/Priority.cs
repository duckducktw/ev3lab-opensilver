using System.Globalization;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

public class Priority : IPriority
{
	public int Value { get; private set; }

	public Priority(int priority)
	{
		Value = priority;
	}

	public override string ToString()
	{
		return Value.ToString(CultureInfo.InvariantCulture);
	}
}
