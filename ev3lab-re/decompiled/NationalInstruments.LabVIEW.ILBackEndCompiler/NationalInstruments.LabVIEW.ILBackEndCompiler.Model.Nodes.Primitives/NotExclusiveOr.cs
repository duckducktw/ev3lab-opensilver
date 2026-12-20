using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class NotExclusiveOr : Primitive
{
	public NotExclusiveOr(Element parent, int id)
		: base(parent, id, "NotExclusiveOr")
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
		generator.Emit(OpCodes.Xor);
		if (InputTerminals.First().TerminalType == BuiltinDataType.Boolean)
		{
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.Emit(OpCodes.Ceq);
		}
		else
		{
			generator.Emit(OpCodes.Not);
		}
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
