using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler;

public static class VICompileTargetHelper
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	public static List<VirtualInstrument> GetDFIRForCompileSpecs(IList<VICompileSpec> allCompileSpecs, ICompileTarget compileTarget)
	{
		List<VirtualInstrument> list = new List<VirtualInstrument>(allCompileSpecs.Count);
		foreach (VICompileSpec allCompileSpec in allCompileSpecs)
		{
			list.Add(allCompileSpec.DFIRVI);
		}
		ApplyTransforms(allCompileSpecs[0], list, compileTarget);
		return list;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dfir", Justification = "TODO")]
	public static void ApplyTransforms(VICompileSpec topLevelVI, IList<VirtualInstrument> dfirVIs, ICompileTarget compileTarget)
	{
		DFIRTransformManager dFIRTransformManager = new DFIRTransformManager(compileTarget, new CompileCache(topLevelVI));
		foreach (VirtualInstrument dfirVI in dfirVIs)
		{
			dFIRTransformManager.ApplyTransforms(dfirVI);
		}
	}
}
