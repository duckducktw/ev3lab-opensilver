using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class LogicalShift : Primitive
{
	public LogicalShift(Element parent, int id)
		: base(parent, id, "LogicalShift")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = OutputTerminals.First();
		if (terminal3.IsOutputWired)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			terminal2.LoadOnStack(generator);
			terminal.LoadOnStack(generator);
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Int32);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Blt_S, arg, BuiltinDataType.Int32);
			generator.Emit(OpCodes.Shl);
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Neg);
			generator.Emit(OpCodes.Shr_Un);
			generator.MarkLabel(arg2);
			terminal3.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
