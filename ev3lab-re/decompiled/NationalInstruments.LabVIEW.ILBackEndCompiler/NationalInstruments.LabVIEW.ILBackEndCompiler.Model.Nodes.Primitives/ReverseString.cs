using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ReverseString : Primitive
{
	public ReverseString(Element parent, int id)
		: base(parent, id, "ReverseString")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = OutputTerminals.First();
		if (terminal2.IsOutputWired)
		{
			terminal.LoadOnStack(generator);
			Label arg = generator.DefineLabel();
			generator.Emit(OpCodes.Brfalse_S, arg);
			MethodInfo getMethod = typeof(string).GetProperty("Length").GetGetMethod();
			LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
			terminal.LoadOnStack(generator);
			generator.EmitCall(getMethod);
			localStackObject.StoreFromStack(generator);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_1);
			Label arg2 = generator.DefineLabel();
			generator.EmitTypedOp(OpCodes.Ble_S, arg2, BuiltinDataType.Int32);
			ConstructorInfo constructor = typeof(StringBuilder).GetConstructor(new Type[1] { typeof(int) });
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Newobj, constructor);
			LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.FromType(typeof(StringBuilder)));
			localStackObject2.StoreFromStack(generator);
			localStackObject2.LoadOnStack(generator);
			Label arg3 = generator.DefineLabel();
			generator.MarkLabel(arg3);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_1);
			generator.Emit(OpCodes.Sub);
			localStackObject.StoreFromStack(generator);
			terminal.LoadOnStack(generator);
			localStackObject.LoadOnStack(generator);
			MethodInfo getMethod2 = typeof(string).GetProperty("Chars").GetGetMethod();
			generator.EmitCall(getMethod2);
			MethodInfo method = typeof(StringBuilder).GetMethod("Append", new Type[1] { typeof(char) });
			generator.EmitCall(method);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Bgt_S, arg3, BuiltinDataType.Int32);
			MethodInfo method2 = typeof(StringBuilder).GetMethod("ToString", new Type[0]);
			generator.EmitCall(method2);
			Label arg4 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg4);
			generator.MarkLabel(arg);
			generator.LoadConstantOnTheStack(string.Empty);
			generator.Emit(OpCodes.Br_S, arg4);
			generator.MarkLabel(arg2);
			terminal.LoadOnStack(generator);
			generator.MarkLabel(arg4);
			terminal2.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
