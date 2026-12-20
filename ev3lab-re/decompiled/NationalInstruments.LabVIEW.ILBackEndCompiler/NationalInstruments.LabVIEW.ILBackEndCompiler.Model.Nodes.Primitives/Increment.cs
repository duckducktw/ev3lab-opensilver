using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Increment : Primitive
{
	public Increment(Element parent, int id)
		: base(parent, id, "Increment")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() <= 1);
		LogicException.Assert(ReturnTerminal != null);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		IDataType terminalType = InputTerminals.ElementAt(0).TerminalType;
		generator.LoadConstantOnTheStack(1, terminalType);
		generator.Emit(OpCodes.Add);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
