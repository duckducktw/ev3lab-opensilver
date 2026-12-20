using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class AbsoluteValue : Primitive
{
	public AbsoluteValue(Element parent, int id)
		: base(parent, id, "AbsoluteValue")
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
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		else if (terminalType.IsSignedInteger())
		{
			Label arg = generator.DefineLabel();
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Dup);
			generator.LoadConstantOnTheStack(0, terminalType);
			generator.EmitTypedOp(OpCodes.Bge, arg, terminalType);
			generator.Emit(OpCodes.Neg);
			generator.MarkLabel(arg);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		else
		{
			MethodInfo method = typeof(System.Math).GetMethod("Abs", new Type[1] { terminalType.CompiledType });
			terminal.LoadOnStack(generator);
			generator.EmitCall(method);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
