using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Compiler;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Compiler;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Clumper", Justification = "TODO")]
public class ClumperTransform : IDFIRTransform
{
	private ISetNodeClumpStart ClumpAssigner { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Clumper", Justification = "TODO")]
	public Clumper Clumper { get; internal set; }

	public ClumperTransform(ISetNodeClumpStart clumpAssigner)
	{
		clumpAssigner.VerifyArgumentIsNotNull("setNodeClumpStart");
		ClumpAssigner = clumpAssigner;
		Clumper = new Clumper();
	}

	public void Execute(VirtualInstrument dfirVI)
	{
		dfirVI.VerifyArgumentIsNotNull("dfirVI");
		Clumper.Clump(dfirVI, ClumpAssigner);
		SparseAttributeToken<List<Clump>> orCreateNamedSparseAttributeToken = dfirVI.GetOrCreateNamedSparseAttributeToken<List<Clump>>("Clumper:DiagramClumps");
		dfirVI.SetAttribute(orCreateNamedSparseAttributeToken, Clumper.DiagramClumps);
		Clumper.SetClumpsToExecutionOrder();
	}
}
