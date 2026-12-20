using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsDecimalDigit : Primitive
{
	public IsDecimalDigit(Element parent, int id)
		: base(parent, id, "IsDecimalDigit")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		if (ReturnTerminal.IsOutputWired)
		{
			Terminal terminal = InputTerminals.First();
			IDataType desiredType = BuiltinDataType.FromType(typeof(char));
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			if (terminal.TerminalType == BuiltinDataType.String)
			{
				MethodInfo method = typeof(string).GetMethod("IsNullOrEmpty");
				terminal.LoadOnStack(generator);
				generator.EmitCall(method);
				generator.Emit(OpCodes.Brtrue_S, arg);
				MethodInfo getMethod = typeof(string).GetProperty("Chars").GetGetMethod();
				terminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.EmitCall(getMethod);
			}
			else
			{
				terminal.LoadOnStack(generator);
				generator.ConvertStackValue(terminal.TerminalType, desiredType);
			}
			MethodInfo method2 = typeof(char).GetMethod("IsDigit", new Type[1] { typeof(char) });
			generator.EmitCall(method2);
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.MarkLabel(arg2);
			ReturnTerminal.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
