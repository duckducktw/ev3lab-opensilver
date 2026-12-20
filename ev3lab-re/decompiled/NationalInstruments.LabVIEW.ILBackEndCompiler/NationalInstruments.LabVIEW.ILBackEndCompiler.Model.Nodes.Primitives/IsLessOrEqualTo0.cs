using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsLessOrEqualTo0 : Primitive
{
	public IsLessOrEqualTo0(Element parent, int id)
		: base(parent, id, "IsLessOrEqualTo0")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() <= 1);
		LogicException.Assert(ReturnTerminal != null);
		IDataType terminalType = InputTerminals.ElementAt(0).TerminalType;
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		generator.EnforceRangeIfFloatingPoint(terminalType);
		generator.LoadConstantOnTheStack(0, terminalType);
		generator.EmitTypedOp(terminalType.IsFloatingPoint() ? OpCodes.Cgt_Un : OpCodes.Cgt, terminalType);
		generator.Emit(OpCodes.Ldc_I4_0);
		generator.Emit(OpCodes.Ceq);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
