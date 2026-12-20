using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class QuotientAndRemainder : Primitive
{
	public QuotientAndRemainder(Element parent, int id)
		: base(parent, id, "QuotientAndRemainder")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 2);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = OutputTerminals.ElementAt(0);
		Terminal terminal4 = OutputTerminals.ElementAt(1);
		IDataType terminalType = terminal.TerminalType;
		Label arg = generator.DefineLabel();
		bool flag = terminal3.IsOutputWired || terminalType.IsSignedInteger();
		if (flag)
		{
			terminal.LoadOnStack(generator);
			terminal2.LoadOnStack(generator);
		}
		if (terminalType.IsInteger())
		{
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
		}
		terminal.LoadOnStack(generator);
		terminal2.LoadOnStack(generator);
		generator.EmitTypedOp(OpCodes.Div, terminalType);
		if (terminalType.IsInteger())
		{
			Label arg2 = generator.DefineLabel();
			generator.Emit(OpCodes.Br, arg2);
			generator.MarkLabel(arg);
			terminal2.LoadOnStack(generator);
			generator.MarkLabel(arg2);
		}
		if (terminalType.IsFloatingPoint())
		{
			MethodInfo method = typeof(System.Math).GetMethod("Floor", new Type[1] { typeof(double) });
			generator.ConvertStackValue(terminalType, BuiltinDataType.Double);
			generator.EmitCall(method);
			generator.ConvertStackValue(BuiltinDataType.Double, terminalType);
		}
		if (terminal4.IsOutputWired)
		{
			generator.Emit(OpCodes.Dup);
			terminal4.StoreFromStack(generator);
		}
		if (flag)
		{
			generator.Emit(OpCodes.Mul);
			generator.Emit(OpCodes.Sub);
			terminal3.StoreFromStack(generator);
		}
		if (terminalType.IsSignedInteger())
		{
			Label arg3 = generator.DefineLabel();
			terminal3.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.Emit(OpCodes.Beq, arg3);
			terminal3.LoadOnStack(generator);
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Xor);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Bge, arg3, terminalType);
			terminal3.LoadOnStack(generator);
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Add);
			terminal3.StoreFromStack(generator);
			if (terminal4.IsOutputWired)
			{
				terminal4.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Sub);
				terminal4.StoreFromStack(generator);
			}
			generator.MarkLabel(arg3);
		}
		Compiled = true;
	}
}
