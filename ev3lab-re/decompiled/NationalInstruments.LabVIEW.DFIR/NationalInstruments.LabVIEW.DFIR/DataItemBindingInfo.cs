using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "Equality operator behavior is not different for this type.")]
public struct DataItemBindingInfo
{
	public IDataType PropertyType { get; set; }

	public IPropertyTypeModerator Moderator { get; set; }

	public string PropertyName { get; set; }

	public QualifiedName ControlName { get; set; }

	public bool IsReadOnly { get; set; }
}
