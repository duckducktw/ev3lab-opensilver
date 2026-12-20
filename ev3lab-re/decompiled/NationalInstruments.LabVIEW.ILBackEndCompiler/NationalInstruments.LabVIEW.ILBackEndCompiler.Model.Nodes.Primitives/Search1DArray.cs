using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Search1DArray : Primitive
{
	public Search1DArray(Element parent, int id)
		: base(parent, id, "Search1DArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = OutputTerminals.First();
		if (terminal.IsOutputWired)
		{
			Terminal terminal2 = InputTerminals.First();
			Terminal terminal3 = InputTerminals.ElementAt(1);
			Terminal terminal4 = InputTerminals.ElementAt(2);
			bool isInputWired = terminal4.IsInputWired;
			Label arg = generator.DefineLabel();
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
			if (isInputWired)
			{
				Label arg2 = generator.DefineLabel();
				Label arg3 = generator.DefineLabel();
				terminal4.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.EmitTypedOp(OpCodes.Blt_S, arg2, terminal4.TerminalType);
				terminal4.LoadOnStack(generator);
				generator.EmitGetLength(terminal2, 0, checkForNull: false);
				generator.EmitTypedOp(OpCodes.Bge, arg, terminal4.TerminalType);
				terminal4.LoadOnStack(generator);
				generator.Emit(OpCodes.Br_S, arg3);
				generator.MarkLabel(arg2);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.MarkLabel(arg3);
				localStackObject.StoreFromStack(generator);
			}
			int numArguments = (isInputWired ? 3 : 2);
			MethodInfo methodInfo = typeof(Array).GetMethods(BindingFlags.Static | BindingFlags.Public).First((MethodInfo m) => m.Name == "IndexOf" && m.GetParameters().Count() == numArguments && m.IsGenericMethodDefinition);
			methodInfo = methodInfo.MakeGenericMethod(terminal3.TerminalType.CompiledType);
			terminal2.LoadOnStack(generator);
			terminal3.LoadOnStack(generator);
			if (isInputWired)
			{
				localStackObject.LoadOnStack(generator);
			}
			generator.EmitCall(methodInfo);
			terminal.StoreFromStack(generator);
			Label arg4 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg4);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldc_I4_M1);
			terminal.StoreFromStack(generator);
			generator.MarkLabel(arg4);
		}
		Compiled = true;
	}
}
