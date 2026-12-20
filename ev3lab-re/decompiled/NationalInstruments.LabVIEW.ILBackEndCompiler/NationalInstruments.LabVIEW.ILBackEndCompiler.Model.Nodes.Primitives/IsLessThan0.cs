using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsLessThan0 : Primitive
{
	public IsLessThan0(Element parent, int id)
		: base(parent, id, "IsLessThan0")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() <= 1);
		LogicException.Assert(ReturnTerminal != null);
		if (Terminals[0].TerminalType.IsUnsignedInteger())
		{
			generator.Emit(OpCodes.Ldc_I4_0);
		}
		else
		{
			IDataType terminalType = InputTerminals.ElementAt(0).TerminalType;
			InputTerminals.ElementAt(0).LoadOnStack(generator);
			generator.EnforceRangeIfFloatingPoint(terminalType);
			generator.LoadConstantOnTheStack(0, terminalType);
			generator.EmitTypedOp(OpCodes.Clt, terminalType);
		}
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
