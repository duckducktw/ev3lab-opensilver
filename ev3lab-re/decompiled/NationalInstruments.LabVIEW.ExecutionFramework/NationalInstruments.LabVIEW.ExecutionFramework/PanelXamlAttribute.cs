using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[AttributeUsage(AttributeTargets.Method)]
public sealed class PanelXamlAttribute : Attribute
{
	public string Xaml { get; private set; }

	public bool IsResource { get; private set; }

	public PanelXamlAttribute(string xaml, bool isResource)
	{
		Xaml = xaml;
		IsResource = isResource;
	}
}
