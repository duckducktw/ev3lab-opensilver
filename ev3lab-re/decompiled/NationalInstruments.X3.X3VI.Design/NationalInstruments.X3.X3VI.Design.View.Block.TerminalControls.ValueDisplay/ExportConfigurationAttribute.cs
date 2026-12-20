using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
public class ExportConfigurationAttribute : ExportAttribute, IConfigurationTypeInfo
{
	public const string SpecialFilter = "Special";

	public const string StructureFilter = "Structure";

	public string Identifier { get; set; }

	public string Filter { get; set; }

	public double CustomLeftOffset { get; set; }

	public double CustomTopOffset { get; set; }

	public PopupPositionAroundOrigin PopupPositionAroundOrigin { get; set; }

	public ExportConfigurationAttribute()
		: base(typeof(IConfigurationType<string>))
	{
	}
}
