using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsHexDigit : Primitive
{
	public IsHexDigit(Element parent, int id)
		: base(parent, id, "IsHexDigit")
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
			IDataType dataType = BuiltinDataType.FromType(typeof(char));
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			Label arg3 = generator.DefineLabel();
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
				generator.ConvertStackValue(terminal.TerminalType, dataType);
			}
			LocalStackObject localStackObject = new LocalStackObject(dataType);
			localStackObject.StoreFromStack(generator);
			localStackObject.LoadOnStack(generator);
			generator.LoadConstantOnTheStack('0');
			generator.EmitTypedOp(OpCodes.Blt_S, arg, dataType);
			localStackObject.LoadOnStack(generator);
			generator.LoadConstantOnTheStack('9');
			generator.EmitTypedOp(OpCodes.Ble_S, arg2, dataType);
			localStackObject.LoadOnStack(generator);
			generator.LoadConstantOnTheStack('A');
			generator.EmitTypedOp(OpCodes.Blt_S, arg, dataType);
			localStackObject.LoadOnStack(generator);
			generator.LoadConstantOnTheStack('F');
			generator.EmitTypedOp(OpCodes.Ble_S, arg2, dataType);
			localStackObject.LoadOnStack(generator);
			generator.LoadConstantOnTheStack('a');
			generator.EmitTypedOp(OpCodes.Blt_S, arg, dataType);
			localStackObject.LoadOnStack(generator);
			generator.LoadConstantOnTheStack('f');
			generator.EmitTypedOp(OpCodes.Ble_S, arg2, dataType);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.Emit(OpCodes.Br_S, arg3);
			generator.MarkLabel(arg2);
			generator.Emit(OpCodes.Ldc_I4_1);
			generator.MarkLabel(arg3);
			ReturnTerminal.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
