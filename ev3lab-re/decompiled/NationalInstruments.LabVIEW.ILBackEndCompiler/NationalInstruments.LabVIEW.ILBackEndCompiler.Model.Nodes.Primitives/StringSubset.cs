using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class StringSubset : Primitive
{
	public StringSubset(Element parent, int id)
		: base(parent, id, "StringSubset")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = OutputTerminals.First();
		if (terminal.IsOutputWired)
		{
			Terminal terminal2 = InputTerminals.ElementAt(0);
			Terminal terminal3 = InputTerminals.ElementAt(1);
			Terminal terminal4 = InputTerminals.ElementAt(2);
			Label arg = generator.DefineLabel();
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			if (terminal4.IsInputWired)
			{
				terminal4.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.EmitTypedOp(OpCodes.Ble, arg, terminal4.GetStackType());
			}
			IStackObject stackObject = terminal3;
			IStackObject stackObject2 = new LocalStackObject(BuiltinDataType.Int32);
			MethodInfo getMethod = typeof(string).GetProperty("Length").GetGetMethod();
			terminal2.LoadOnStack(generator);
			generator.EmitCall(getMethod);
			stackObject2.StoreFromStack(generator);
			if (!terminal3.IsInputWired)
			{
				stackObject = new ConstantStackObject(0);
			}
			else
			{
				terminal3.LoadOnStack(generator);
				stackObject2.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Bge, arg, stackObject.GetStackType());
				stackObject = new LocalStackObject(BuiltinDataType.Int32);
				terminal3.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				Label arg2 = generator.DefineLabel();
				generator.EmitTypedOp(OpCodes.Blt, arg2, terminal3.GetStackType());
				terminal3.LoadOnStack(generator);
				Label arg3 = generator.DefineLabel();
				generator.Emit(OpCodes.Br_S, arg3);
				generator.MarkLabel(arg2);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.MarkLabel(arg3);
				stackObject.StoreFromStack(generator);
			}
			IStackObject stackObject3 = new LocalStackObject(BuiltinDataType.Int32);
			if (terminal4.IsInputWired)
			{
				IStackObject stackObject4 = new LocalStackObject(BuiltinDataType.Int32);
				stackObject2.LoadOnStack(generator);
				stackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Sub);
				stackObject4.StoreFromStack(generator);
				terminal4.LoadOnStack(generator);
				stackObject4.LoadOnStack(generator);
				Label arg4 = generator.DefineLabel();
				generator.EmitTypedOp(OpCodes.Blt_S, arg4, terminal4.GetStackType());
				stackObject4.LoadOnStack(generator);
				Label arg5 = generator.DefineLabel();
				generator.Emit(OpCodes.Br_S, arg5);
				generator.MarkLabel(arg4);
				terminal4.LoadOnStack(generator);
				generator.MarkLabel(arg5);
				stackObject3.StoreFromStack(generator);
			}
			terminal2.LoadOnStack(generator);
			stackObject.LoadOnStack(generator);
			Type[] types;
			if (terminal4.IsInputWired)
			{
				types = new Type[2]
				{
					typeof(int),
					typeof(int)
				};
				stackObject3.LoadOnStack(generator);
			}
			else
			{
				types = new Type[1] { typeof(int) };
			}
			MethodInfo method = typeof(string).GetMethod("Substring", types);
			generator.EmitCall(method);
			terminal.StoreFromStack(generator);
			Label arg6 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg6);
			generator.MarkLabel(arg);
			generator.LoadConstantOnTheStack(string.Empty);
			terminal.StoreFromStack(generator);
			generator.MarkLabel(arg6);
		}
		Compiled = true;
	}
}
