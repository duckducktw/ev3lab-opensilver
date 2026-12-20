using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ScaleByPowerOf2 : Primitive
{
	public ScaleByPowerOf2(Element parent, int id)
		: base(parent, id, "ScaleByPowerOf2")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		IDataType terminalType = terminal2.TerminalType;
		if (terminalType == BuiltinDataType.Single || terminalType == BuiltinDataType.Double)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			LocalBuilder arg3 = generator.DeclareLocal(terminal.TerminalType.CompiledType);
			LocalBuilder arg4 = generator.DeclareLocal(terminalType.CompiledType);
			generator.LoadConstantOnTheStack(0, terminal.GetStackType());
			generator.Emit(OpCodes.Stloc, arg3);
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Stloc, arg4);
			if (!terminal.TerminalType.IsUnsignedInteger())
			{
				Label arg5 = generator.DefineLabel();
				terminal.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(0, terminal.GetStackType());
				generator.EmitTypedOp(OpCodes.Bge, arg2, terminal.GetStackType());
				generator.MarkLabel(arg5);
				generator.Emit(OpCodes.Ldloc, arg3);
				terminal.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Ble, arg, terminal.GetStackType());
				generator.Emit(OpCodes.Ldloc, arg4);
				generator.Emit(OpCodes.Ldc_R8, 2.0);
				generator.EmitTypedOp(OpCodes.Div, BuiltinDataType.Double);
				generator.Emit(OpCodes.Stloc, arg4);
				generator.Emit(OpCodes.Ldloc, arg3);
				generator.LoadConstantOnTheStack(1, terminal.GetStackType());
				generator.Emit(OpCodes.Sub);
				generator.Emit(OpCodes.Stloc, arg3);
				generator.Emit(OpCodes.Br, arg5);
			}
			generator.MarkLabel(arg2);
			generator.Emit(OpCodes.Ldloc, arg3);
			terminal.LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Bge, arg, terminal.GetStackType());
			generator.Emit(OpCodes.Ldloc, arg4);
			generator.Emit(OpCodes.Ldc_R8, 2.0);
			generator.Emit(OpCodes.Mul);
			generator.Emit(OpCodes.Stloc, arg4);
			generator.Emit(OpCodes.Ldloc, arg3);
			generator.LoadConstantOnTheStack(1, terminal.GetStackType());
			generator.Emit(OpCodes.Add);
			generator.Emit(OpCodes.Stloc, arg3);
			generator.Emit(OpCodes.Br, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldloc, arg4);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		else
		{
			Label arg6 = generator.DefineLabel();
			Label arg7 = generator.DefineLabel();
			int num = terminalType.SizeOfNumericType() * 8;
			if (!terminal.TerminalType.IsUnsignedInteger())
			{
				Label arg8 = generator.DefineLabel();
				Label arg9 = generator.DefineLabel();
				terminal.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(0, terminal.GetStackType());
				generator.EmitTypedOp(OpCodes.Bge, arg8, terminal.GetStackType());
				terminal.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(-num, terminal.GetStackType());
				generator.EmitTypedOp(OpCodes.Ble, arg9, terminal.GetStackType());
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Int32);
				generator.Emit(OpCodes.Neg);
				generator.EmitTypedOp(OpCodes.Shr, terminalType);
				ReturnTerminal.OutputWire.StoreFromStack(generator);
				generator.Emit(OpCodes.Br, arg6);
				generator.MarkLabel(arg9);
				if (terminalType.IsUnsignedInteger())
				{
					generator.LoadConstantOnTheStack(0, terminalType);
				}
				else
				{
					terminal2.LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4, num - 1);
					generator.EmitTypedOp(OpCodes.Shr, terminalType);
				}
				ReturnTerminal.OutputWire.StoreFromStack(generator);
				generator.Emit(OpCodes.Br, arg6);
				generator.MarkLabel(arg8);
			}
			terminal.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(num, terminal.GetStackType());
			generator.EmitTypedOp(OpCodes.Bge, arg7, terminal.GetStackType());
			terminal2.LoadOnStack(generator);
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Int32);
			generator.Emit(OpCodes.Shl);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
			generator.Emit(OpCodes.Br, arg6);
			generator.MarkLabel(arg7);
			generator.LoadConstantOnTheStack(0, terminalType);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
			generator.MarkLabel(arg6);
		}
		Compiled = true;
	}
}
