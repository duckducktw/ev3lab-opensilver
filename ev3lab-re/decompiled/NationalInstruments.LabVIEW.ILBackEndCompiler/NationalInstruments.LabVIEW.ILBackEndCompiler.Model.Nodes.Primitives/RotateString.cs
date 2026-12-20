using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class RotateString : Primitive
{
	public RotateString(Element parent, int id)
		: base(parent, id, "RotateString")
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
			terminal.LoadOnStack(generator);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_1);
			Label arg2 = generator.DefineLabel();
			generator.EmitTypedOp(OpCodes.Ble_S, arg2, BuiltinDataType.Int32);
			generator.Emit(OpCodes.Ldc_I4_1);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_1);
			generator.Emit(OpCodes.Sub);
			localStackObject.LoadOnStack(generator);
			ConstructorInfo constructor = typeof(StringBuilder).GetConstructor(new Type[4]
			{
				typeof(string),
				typeof(int),
				typeof(int),
				typeof(int)
			});
			generator.Emit(OpCodes.Newobj, constructor);
			LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.FromType(typeof(StringBuilder)));
			localStackObject2.StoreFromStack(generator);
			localStackObject2.LoadOnStack(generator);
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			MethodInfo getMethod2 = typeof(string).GetProperty("Chars").GetGetMethod();
			generator.EmitCall(getMethod2);
			MethodInfo method = typeof(StringBuilder).GetMethod("Append", new Type[1] { typeof(char) });
			generator.EmitCall(method);
			MethodInfo method2 = typeof(StringBuilder).GetMethod("ToString", new Type[0]);
			generator.EmitCall(method2);
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.LoadConstantOnTheStack(string.Empty);
			generator.MarkLabel(arg2);
			terminal2.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
