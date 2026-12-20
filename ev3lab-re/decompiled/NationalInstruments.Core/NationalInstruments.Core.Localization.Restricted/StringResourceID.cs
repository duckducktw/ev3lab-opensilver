namespace NationalInstruments.Core.Localization.Restricted;

public class StringResourceID
{
	public string AssemblyName { get; set; }

	public string ResourcesClassName { get; set; }

	public string Key { get; set; }

	public StringResourceID()
	{
	}

	public StringResourceID(string assemblyName, string resourceClassName, string resourceKey)
	{
		AssemblyName = assemblyName;
		ResourcesClassName = resourceClassName;
		Key = resourceKey;
	}
}
