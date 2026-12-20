using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ReshapeArray : Primitive
{
	public ReshapeArray(Element parent, int id)
		: base(parent, id, "ReshapeArray")
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.ILBackEndCompiler.ConstantStackObject", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.ILBackEndCompiler.ConstantStackObject", Justification = "TODO")]
	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		Terminal terminal = OutputTerminals.First();
		Terminal terminal2 = InputTerminals.First();
		int arrayRank = terminal.TerminalType.GetArrayRank();
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(InputTerminals.Count() == arrayRank + 1);
		if (terminal.IsOutputWired)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			Label arg3 = generator.DefineLabel();
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Brtrue_S, arg);
			generator.MarkLabel(arg2);
			generator.Emit(OpCodes.Ldnull);
			terminal.StoreFromStack(generator);
			generator.Emit(OpCodes.Br, arg3);
			generator.MarkLabel(arg);
			new ConstantStackObject(0);
			IStackObject[] array = new IStackObject[arrayRank];
			for (int i = 0; i < arrayRank; i++)
			{
				Terminal terminal3 = InputTerminals.ElementAt(i + 1);
				array[i] = new LocalStackObject(BuiltinDataType.Int32);
				terminal3.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.EmitTypedOp(OpCodes.Ble, arg2, BuiltinDataType.Int32);
				terminal3.LoadOnStack(generator);
				array[i].StoreFromStack(generator);
			}
			generator.EmitAllocateArray(terminal, array);
			MethodInfo method = typeof(Array).GetMethod("GetEnumerator");
			MethodInfo getMethod = typeof(IEnumerator).GetProperty("Current").GetGetMethod();
			MethodInfo method2 = typeof(IEnumerator).GetMethod("MoveNext");
			LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.FromType(typeof(IEnumerator)));
			terminal2.LoadOnStack(generator);
			generator.EmitCall(method);
			localStackObject.StoreFromStack(generator);
			generator.EmitArrayLoopBegin(terminal.TerminalType, out var loopBeginLabels, out var loopEndLabels, out var loopCounts);
			localStackObject.LoadOnStack(generator);
			generator.EmitCall(method2);
			generator.Emit(OpCodes.Brfalse, arg3);
			terminal.LoadOnStack(generator);
			for (int j = 0; j < arrayRank; j++)
			{
				loopCounts[j].LoadOnStack(generator);
			}
			localStackObject.LoadOnStack(generator);
			generator.EmitCall(getMethod);
			generator.ConvertStackValue(BuiltinDataType.Object, terminal.TerminalType.GetElementType());
			generator.EmitArrayStore(terminal.TerminalType);
			generator.EmitArrayLoopEnd(terminal.TerminalType, array, loopBeginLabels, loopEndLabels, loopCounts);
			generator.MarkLabel(arg3);
		}
		Compiled = true;
	}
}
