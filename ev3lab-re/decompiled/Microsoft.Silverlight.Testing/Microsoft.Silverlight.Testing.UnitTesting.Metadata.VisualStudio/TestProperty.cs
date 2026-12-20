namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

public class TestProperty : ITestProperty
{
	public string Name { get; set; }

	public string Value { get; set; }

	public TestProperty()
	{
	}

	public TestProperty(string name, string value)
	{
		Name = name;
		Value = value;
	}
}
