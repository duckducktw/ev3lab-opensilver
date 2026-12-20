using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Sign : Primitive
{
	public Sign(Element parent, int id)
		: base(parent, id, "Sign")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = InputTerminals.ElementAt(0);
		IDataType terminalType = terminal.TerminalType;
		if (terminalType.IsUnsignedInteger())
		{
			terminal.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(0, terminalType);
			generator.EmitTypedOp(OpCodes.Cgt_Un, terminalType);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		else
		{
			Label arg = default;
			MethodInfo method = typeof(System.Math).GetMethod("Sign", new Type[1] { terminalType.CompiledType });
			if (terminalType.IsFloatingPoint())
			{
				MethodInfo method2 = terminalType.CompiledType.GetMethod("IsNaN");
				Label arg2 = generator.DefineLabel();
				arg = generator.DefineLabel();
				terminal.LoadOnStack(generator);
				generator.EmitCall(method2);
				generator.Emit(OpCodes.Brfalse, arg2);
				terminal.LoadOnStack(generator);
				ReturnTerminal.OutputWire.StoreFromStack(generator);
				generator.Emit(OpCodes.Br, arg);
				generator.MarkLabel(arg2);
			}
			terminal.LoadOnStack(generator);
			generator.EmitCall(method);
			generator.ConvertStackValue(BuiltinDataType.Int32, terminalType);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
			if (terminalType.IsFloatingPoint())
			{
				generator.MarkLabel(arg);
			}
		}
		Compiled = true;
	}
}
