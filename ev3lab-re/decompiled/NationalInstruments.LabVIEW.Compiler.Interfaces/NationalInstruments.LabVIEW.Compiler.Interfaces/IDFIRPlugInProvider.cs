using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
public interface IDFIRPlugInProvider
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IDecomposeImplementation GetDecomposeImplementation();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	ITypePropagationImplementation GetTypePropagationImplementation();
}
