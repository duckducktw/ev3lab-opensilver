using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsOctalDigit : Primitive
{
	public IsOctalDigit(Element parent, int id)
		: base(parent, id, "IsOctalDigit")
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
			generator.LoadConstantOnTheStack('7');
			generator.EmitTypedOp(OpCodes.Bgt_S, arg, dataType);
			generator.Emit(OpCodes.Ldc_I4_1);
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.MarkLabel(arg2);
			ReturnTerminal.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
