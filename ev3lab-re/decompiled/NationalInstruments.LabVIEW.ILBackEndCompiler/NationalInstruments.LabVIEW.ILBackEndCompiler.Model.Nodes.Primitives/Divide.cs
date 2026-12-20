using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Divide : Primitive
{
	public Divide(Element parent, int id)
		: base(parent, id, "Divide")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() <= 1);
		LogicException.Assert(ReturnTerminal != null);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		InputTerminals.ElementAt(1).LoadOnStack(generator);
		generator.EmitTypedOp(OpCodes.Div, InputTerminals.ElementAt(0).TerminalType);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
