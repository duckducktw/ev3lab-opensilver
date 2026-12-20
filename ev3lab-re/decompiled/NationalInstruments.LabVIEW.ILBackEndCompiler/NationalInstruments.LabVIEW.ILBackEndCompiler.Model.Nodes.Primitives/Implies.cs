using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Implies : Primitive
{
	public Implies(Element parent, int id)
		: base(parent, id, "Implies")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() <= 1);
		LogicException.Assert(ReturnTerminal != null);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		if (InputTerminals.First().TerminalType == BuiltinDataType.Boolean)
		{
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.Emit(OpCodes.Ceq);
		}
		else
		{
			generator.Emit(OpCodes.Not);
		}
		InputTerminals.ElementAt(1).LoadOnStack(generator);
		generator.Emit(OpCodes.Or);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
