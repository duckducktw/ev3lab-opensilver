using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Split1DArray : Primitive
{
	public Split1DArray(Element parent, int id)
		: base(parent, id, "Split1DArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 2);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = OutputTerminals.First();
		Terminal terminal4 = OutputTerminals.ElementAt(1);
		bool isOutputWired = terminal3.IsOutputWired;
		bool isOutputWired2 = terminal4.IsOutputWired;
		if (AnyOutputWired())
		{
			Label arg = generator.DefineLabel();
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
			Label arg2 = generator.DefineLabel();
			Label arg3 = generator.DefineLabel();
			Label arg4 = generator.DefineLabel();
			LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
			generator.EmitGetLength(terminal, 0, checkForNull: false);
			localStackObject2.StoreFromStack(generator);
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Blt_S, arg2, terminal2.GetStackType());
			terminal2.LoadOnStack(generator);
			localStackObject2.LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Bgt_S, arg3, terminal2.GetStackType());
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Br_S, arg4);
			generator.MarkLabel(arg3);
			localStackObject2.LoadOnStack(generator);
			generator.Emit(OpCodes.Br_S, arg4);
			generator.MarkLabel(arg2);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.MarkLabel(arg4);
			localStackObject.StoreFromStack(generator);
			Type[] types = new Type[5]
			{
				typeof(Array),
				typeof(int),
				typeof(Array),
				typeof(int),
				typeof(int)
			};
			MethodInfo method = typeof(Array).GetMethod("Copy", types);
			if (isOutputWired)
			{
				terminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Newarr, terminal.TerminalType.GetElementType().CompiledType);
				terminal3.StoreFromStack(generator);
				terminal3.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				localStackObject.LoadOnStack(generator);
				generator.EmitCall(method);
			}
			if (isOutputWired2)
			{
				LocalStackObject localStackObject3 = new LocalStackObject(BuiltinDataType.Int32);
				localStackObject2.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Sub);
				localStackObject3.StoreFromStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				localStackObject3.LoadOnStack(generator);
				generator.Emit(OpCodes.Newarr, terminal.TerminalType.GetElementType().CompiledType);
				terminal4.StoreFromStack(generator);
				terminal4.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				localStackObject3.LoadOnStack(generator);
				generator.EmitCall(method);
			}
			Label arg5 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg5);
			generator.MarkLabel(arg);
			if (isOutputWired)
			{
				generator.Emit(OpCodes.Ldnull);
				terminal3.StoreFromStack(generator);
			}
			if (isOutputWired2)
			{
				generator.Emit(OpCodes.Ldnull);
				terminal4.StoreFromStack(generator);
			}
			generator.MarkLabel(arg5);
		}
		Compiled = true;
	}
}
