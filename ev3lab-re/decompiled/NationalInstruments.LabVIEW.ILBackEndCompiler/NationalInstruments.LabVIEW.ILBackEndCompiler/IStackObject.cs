using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

public interface IStackObject
{
	void LoadOnStack(ILGeneratorWrapper generator);

	void LoadReferenceOnStack(ILGeneratorWrapper generator);

	void StoreFromStack(ILGeneratorWrapper generator);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IDataType GetStackType();
}
