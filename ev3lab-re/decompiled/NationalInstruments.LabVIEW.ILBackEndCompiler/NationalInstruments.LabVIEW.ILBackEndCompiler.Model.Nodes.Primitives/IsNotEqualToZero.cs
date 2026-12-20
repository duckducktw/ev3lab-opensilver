using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsNotEqualToZero : Primitive
{
	public IsNotEqualToZero(Element parent, int id)
		: base(parent, id, "IsNotEqualToZero")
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
		generator.Emit(OpCodes.Ceq);
		generator.Emit(OpCodes.Ldc_I4_0);
		generator.Emit(OpCodes.Ceq);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
