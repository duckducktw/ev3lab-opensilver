using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Reciprocal : Primitive
{
	public Reciprocal(Element parent, int id)
		: base(parent, id, "Reciprocal")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		generator.LoadConstantOnTheStack(1, InputTerminals.ElementAt(0).TerminalType);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		generator.EmitTypedOp(OpCodes.Div, InputTerminals.ElementAt(0).TerminalType);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
