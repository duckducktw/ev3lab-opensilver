using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ExportValueDisplayAttribute : ExportAttribute, IValueDisplayTypeInfo
{
	public const string StructureFilter = "Structure";

	public const string SpecialFilter = "Special";

	public string Identifier { get; set; }

	public string Filter { get; set; }

	public ExportValueDisplayAttribute()
		: base(typeof(IValueDisplayType))
	{
	}
}
