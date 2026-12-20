using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public interface IAnalyzerTarget
{
	string ConvertToValidCompiledName(string name);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IEnumerable<string> GetReservedPropertyNames();

	void TargetCheckNode(Node node, InternalTypePropagationVisitor typePropagationVisitor);

	bool IsRecursionSupported();

	CopyCompareResult CompareTypesForCopy(IDataType sourceType, IDataType destinationType);
}
