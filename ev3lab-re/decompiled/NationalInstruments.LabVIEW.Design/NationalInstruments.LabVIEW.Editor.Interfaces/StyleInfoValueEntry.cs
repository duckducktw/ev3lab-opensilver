using System;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public class StyleInfoValueEntry
{
	public PropertyIdentifier Id { get; set; }

	public string Name { get; set; }

	public Type ValueType { get; set; }

	public StyleInfoValueEntry(PropertyIdentifier id, string name, Type type)
	{
		Name = name;
		Id = id;
		ValueType = type;
	}
}
