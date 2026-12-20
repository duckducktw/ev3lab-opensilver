using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class ParameterDataItem : DataItem
{
	internal string UnmangledName { get; set; }

	internal Parameter Parameter { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "unmangled", Justification = "TODO")]
	public ParameterDataItem(VirtualInstrument parent, string unmangledName, string compiledName, IDataType dataItemType, object defaultValue, int bufferSize, bool isLatched, bool isPassByReference, bool isOutputOnly)
		: base(parent, compiledName, dataItemType, defaultValue, bufferSize, isLatched)
	{
		Parameter = new Parameter(parent.MainGlob, compiledName, null, dataItemType, isPassByReference, isOutputOnly);
		Parameter.DataItem = this;
		UnmangledName = unmangledName;
	}
}
