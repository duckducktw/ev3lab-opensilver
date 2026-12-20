using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ExportMultiConfigurationAttribute : ExportAttribute, IConfigurationTypeInfo
{
	public const string SpecialFilter = "Special";

	public const string StructureFilter = "Structure";

	public string Identifier { get; set; }

	public string Filter { get; set; }

	public double CustomLeftOffset { get; set; }

	public double CustomTopOffset { get; set; }

	public PopupPositionAroundOrigin PopupPositionAroundOrigin { get; set; }

	public ExportMultiConfigurationAttribute()
		: base(typeof(IConfigurationType<Dictionary<string, string>>))
	{
	}
}
