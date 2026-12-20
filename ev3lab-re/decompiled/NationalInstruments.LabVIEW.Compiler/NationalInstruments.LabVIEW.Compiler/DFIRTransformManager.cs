using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.SemanticAnalysis;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
public class DFIRTransformManager
{
	private readonly ICompileTarget _compileTarget;

	private readonly ICompileCache _compileCache;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DOT", Justification = "TODO")]
	public bool GenerateIntermediateDOTFiles { get; set; }

	public DFIRTransformManager(ICompileTarget compileTarget, ICompileCache compileCache)
	{
		compileTarget.VerifyArgumentIsNotNull("compileTarget");
		_compileTarget = compileTarget;
		_compileCache = compileCache;
		GenerateIntermediateDOTFiles = false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dfir", Justification = "TODO")]
	public void ApplyTransforms(VirtualInstrument dfirVI)
	{
		dfirVI.VerifyArgumentIsNotNull("dfirVI");
		SparseAttributeToken<bool> modifiedNodesToken = dfirVI.CreateSparseAttributeToken<bool>("DFIRTransformSemanticAnalysisNodeMarkingToken");
		foreach (IDFIRTransform item in _compileTarget.GetDFIRTransformSchedule(_compileCache))
		{
			item.Execute(dfirVI);
			SemanticAnalyzer semanticAnalyzer = new SemanticAnalyzer(dfirVI, _compileTarget);
			SemanticUserMessageCollection semanticUserMessageCollection = semanticAnalyzer.PropagateTypesAfterTransforms(modifiedNodesToken);
			if (semanticUserMessageCollection.AnyErrorInThisNodeOrItsChildren)
			{
				throw new SemanticAnalysisException(dfirVI, dfirVI, semanticAnalyzer.ListAllNodeUserMessages(includeWarnings: false), "A DFIR transform (" + item.ToString() + ") has introduced errors in the DFIR VI " + dfirVI.Name + ".");
			}
		}
	}
}
