using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Compiler;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Compiler;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Globber", Justification = "TODO")]
public class GlobberTransform : IDFIRTransform
{
	private IAssignClumpsToGlobs ClumpAssigner { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Clumper", Justification = "TODO")]
	public ClumperTransform ClumperTransform { get; set; }

	public GlobberTransform(IAssignClumpsToGlobs clumpAssigner)
	{
		clumpAssigner.VerifyArgumentIsNotNull("clumpAssigner");
		ClumpAssigner = clumpAssigner;
	}

	public void Execute(VirtualInstrument dfirVI)
	{
		dfirVI.VerifyArgumentIsNotNull("dfirVI");
		ClumperTransform.VerifyArgumentIsNotNull("ClumperTransform");
		Globber globber = new Globber(ClumperTransform.Clumper);
		globber.Glob(ClumpAssigner);
		SparseAttributeToken<List<Glob>> orCreateNamedSparseAttributeToken = dfirVI.GetOrCreateNamedSparseAttributeToken<List<Glob>>("Globber:ListOfGlobs");
		dfirVI.SetAttribute(orCreateNamedSparseAttributeToken, globber.Globs);
	}
}
