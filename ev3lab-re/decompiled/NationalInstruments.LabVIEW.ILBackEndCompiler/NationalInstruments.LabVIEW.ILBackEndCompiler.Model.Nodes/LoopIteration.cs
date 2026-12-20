using System.Linq;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class LoopIteration : Node
{
	internal LoopIteration(Diagram diagram, int id)
		: base(diagram, id, "LoopIteration")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(OutputTerminals.Count() <= 1);
		Compiled = true;
	}
}
