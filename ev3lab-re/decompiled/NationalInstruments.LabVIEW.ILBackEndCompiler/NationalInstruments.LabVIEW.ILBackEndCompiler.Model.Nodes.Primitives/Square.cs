using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Square : Primitive
{
	public Square(Element parent, int id)
		: base(parent, id, "Square")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		generator.Emit(OpCodes.Mul);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
