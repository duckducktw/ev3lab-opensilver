using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler;

public class CompileCache : ICompileCache
{
	private VICompileSpec _topLevelCompileSpec;

	public CompileCache(VICompileSpec topLevelCompileSpec)
	{
		_topLevelCompileSpec = topLevelCompileSpec;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public VirtualInstrument GetSourceDFIRFor(string viName)
	{
		if (_topLevelCompileSpec.GetCompileSpec(viName) is VICompileSpec vICompileSpec)
		{
			return vICompileSpec.GetCopyOfSourceDFIR();
		}
		return null;
	}
}
