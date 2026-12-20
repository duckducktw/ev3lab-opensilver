using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Negate : Primitive
{
	public Negate(Element parent, int id)
		: base(parent, id, "Negate")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		generator.Emit(OpCodes.Neg);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
