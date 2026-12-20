using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class WiringMetadataAttribute : ExportAttribute
{
	public int ComponentOrder { get; private set; }

	public string ExportType { get; private set; }

	public WiringMetadataAttribute(string exportType, int componentOrder)
		: base(typeof(IWiringMetadata))
	{
		ExportType = exportType;
		ComponentOrder = componentOrder;
	}
}
