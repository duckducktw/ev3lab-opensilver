using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Add : Primitive
{
	public Add(Element parent, int id)
		: base(parent, id, "Add")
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
		generator.Emit(OpCodes.Add);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
