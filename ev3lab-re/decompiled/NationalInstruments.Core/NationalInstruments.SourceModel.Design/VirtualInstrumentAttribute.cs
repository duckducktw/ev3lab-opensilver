using System;

namespace NationalInstruments.SourceModel.Design;

[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
public sealed class VirtualInstrumentAttribute : Attribute
{
	public string Name { get; private set; }

	public string IconResource { get; set; }

	public int ConnectorPaneColumns { get; set; }

	public int ConnectorPaneRows { get; set; }

	public VirtualInstrumentAttribute(string name)
	{
		Name = name;
	}
}
