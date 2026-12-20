using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ArrayMaxAndMin : Primitive
{
	public ArrayMaxAndMin(Element parent, int id)
		: base(parent, id, "ArrayMaxAndMin")
	{
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 4);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = OutputTerminals.ElementAt(3);
		Terminal terminal3 = OutputTerminals.ElementAt(2);
		Terminal terminal4 = OutputTerminals.ElementAt(1);
		Terminal terminal5 = OutputTerminals.ElementAt(0);
		if (AnyOutputWired())
		{
			IDataType terminalType = terminal.TerminalType;
			int arrayRank = terminalType.GetArrayRank();
			Label arg = generator.DefineLabel();
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			generator.EmitArrayLength(terminal, default);
			LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
			localStackObject.StoreFromStack(generator);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			IDataType elementType = terminal.TerminalType.GetElementType();
			IStackObject stackObject = new LocalStackObject(elementType);
			IStackObject stackObject2 = new LocalStackObject(elementType);
			MethodInfo method = typeof(double).GetMethod("IsNaN", BindingFlags.Static | BindingFlags.Public);
			MethodInfo method2 = typeof(float).GetMethod("IsNaN", BindingFlags.Static | BindingFlags.Public);
			IStackObject stackObject3;
			IStackObject stackObject4;
			if (arrayRank == 1)
			{
				stackObject3 = new LocalStackObject(BuiltinDataType.Int32);
				stackObject4 = new LocalStackObject(BuiltinDataType.Int32);
				LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
				if (elementType.IsFloatingPoint())
				{
					LocalStackObject localStackObject3 = new LocalStackObject(elementType);
					generator.EmitArrayLoopBegin(terminalType, out var loopBeginLabels, out var loopEndLabels, out var loopCounts);
					terminal.LoadOnStack(generator);
					loopCounts[0].LoadOnStack(generator);
					generator.EmitArrayIndex(terminalType);
					localStackObject3.StoreFromStack(generator);
					Label arg2 = generator.DefineLabel();
					localStackObject3.LoadOnStack(generator);
					generator.EmitCall((elementType == BuiltinDataType.Single) ? method2 : method);
					generator.Emit(OpCodes.Brfalse, arg2);
					IStackObject[] dimLengths = new IStackObject[1] { localStackObject };
					generator.EmitArrayLoopEnd(terminalType, dimLengths, loopBeginLabels, loopEndLabels, loopCounts);
					generator.Emit(OpCodes.Br, arg);
					generator.MarkLabel(arg2);
					localStackObject3.LoadOnStack(generator);
					stackObject.StoreFromStack(generator);
					localStackObject3.LoadOnStack(generator);
					stackObject2.StoreFromStack(generator);
					loopCounts[0].LoadOnStack(generator);
					stackObject3.StoreFromStack(generator);
					stackObject3.LoadOnStack(generator);
					stackObject4.StoreFromStack(generator);
					loopCounts[0].LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4_1);
					generator.Emit(OpCodes.Add);
					localStackObject2.StoreFromStack(generator);
				}
				else
				{
					terminal.LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4_0);
					generator.Emit(OpCodes.Ldelem, elementType.CompiledType);
					stackObject.StoreFromStack(generator);
					generator.Emit(OpCodes.Ldc_I4_0);
					stackObject3.StoreFromStack(generator);
					stackObject.LoadOnStack(generator);
					stackObject2.StoreFromStack(generator);
					generator.Emit(OpCodes.Ldc_I4_0);
					stackObject4.StoreFromStack(generator);
					generator.Emit(OpCodes.Ldc_I4_1);
					localStackObject2.StoreFromStack(generator);
				}
				Label arg3 = generator.DefineLabel();
				generator.Emit(OpCodes.Br_S, arg3);
				Label arg4 = generator.DefineLabel();
				generator.MarkLabel(arg4);
				LocalStackObject localStackObject4 = new LocalStackObject(elementType);
				Label label = generator.DefineLabel();
				Label label2 = generator.DefineLabel();
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldelem, elementType.CompiledType);
				localStackObject4.StoreFromStack(generator);
				if (elementType.IsFloatingPoint())
				{
					localStackObject4.LoadOnStack(generator);
					generator.EmitCall((elementType == BuiltinDataType.Single) ? method2 : method);
					generator.Emit(OpCodes.Brtrue, label2);
				}
				CompareAndStoreMin(generator, stackObject2, localStackObject4, elementType, label);
				localStackObject2.LoadOnStack(generator);
				stackObject4.StoreFromStack(generator);
				generator.Emit(OpCodes.Br_S, label2);
				generator.MarkLabel(label);
				CompareAndStoreMax(generator, stackObject, localStackObject4, elementType, label2);
				localStackObject2.LoadOnStack(generator);
				stackObject3.StoreFromStack(generator);
				generator.MarkLabel(label2);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Add);
				localStackObject2.StoreFromStack(generator);
				generator.MarkLabel(arg3);
				localStackObject2.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Blt_S, arg4, BuiltinDataType.Int32);
			}
			else
			{
				stackObject3 = new LocalStackObject(BuiltinDataType.Int32Array1D);
				stackObject4 = new LocalStackObject(BuiltinDataType.Int32Array1D);
				LocalStackObject[] array = new LocalStackObject[arrayRank];
				for (int i = 0; i < arrayRank; i++)
				{
					array[i] = new LocalStackObject(BuiltinDataType.Int32);
					generator.EmitGetLength(terminal, i, checkForNull: false);
					array[i].StoreFromStack(generator);
				}
				generator.LoadConstantOnTheStack(arrayRank);
				generator.Emit(OpCodes.Newarr, typeof(int));
				stackObject3.StoreFromStack(generator);
				generator.LoadConstantOnTheStack(arrayRank);
				generator.Emit(OpCodes.Newarr, typeof(int));
				stackObject4.StoreFromStack(generator);
				MethodInfo method3 = terminalType.CompiledType.GetMethod("Get", BindingFlags.Instance | BindingFlags.Public);
				LocalStackObject[] loopCounts2;
				if (elementType.IsFloatingPoint())
				{
					LocalStackObject localStackObject5 = new LocalStackObject(elementType);
					generator.EmitArrayLoopBegin(terminalType, out var loopBeginLabels2, out var loopEndLabels2, out loopCounts2);
					terminal.LoadOnStack(generator);
					for (int j = 0; j < arrayRank; j++)
					{
						loopCounts2[j].LoadOnStack(generator);
					}
					generator.EmitCall(method3);
					localStackObject5.StoreFromStack(generator);
					Label arg5 = generator.DefineLabel();
					localStackObject5.LoadOnStack(generator);
					generator.EmitCall((elementType == BuiltinDataType.Single) ? method2 : method);
					generator.Emit(OpCodes.Brfalse, arg5);
					generator.EmitArrayLoopEnd(terminalType, array, loopBeginLabels2, loopEndLabels2, loopCounts2);
					generator.Emit(OpCodes.Br, arg);
					generator.MarkLabel(arg5);
					localStackObject5.LoadOnStack(generator);
					stackObject.StoreFromStack(generator);
					localStackObject5.LoadOnStack(generator);
					stackObject2.StoreFromStack(generator);
					StoreIndices(generator, loopCounts2, stackObject3);
					StoreIndices(generator, loopCounts2, stackObject4);
				}
				else
				{
					loopCounts2 = new LocalStackObject[arrayRank];
					for (int k = 0; k < arrayRank; k++)
					{
						loopCounts2[k] = new LocalStackObject(BuiltinDataType.Int32);
						generator.Emit(OpCodes.Ldc_I4_0);
						loopCounts2[k].StoreFromStack(generator);
					}
					StoreIndices(generator, loopCounts2, stackObject3);
					StoreIndices(generator, loopCounts2, stackObject4);
					terminal.LoadOnStack(generator);
					for (int l = 0; l < arrayRank; l++)
					{
						loopCounts2[l].LoadOnStack(generator);
					}
					generator.EmitCall(method3);
					stackObject.StoreFromStack(generator);
					stackObject.LoadOnStack(generator);
					stackObject2.StoreFromStack(generator);
				}
				Label arg6 = generator.DefineLabel();
				generator.Emit(OpCodes.Br, arg6);
				Label[] array2 = new Label[arrayRank];
				Label[] array3 = new Label[arrayRank];
				for (int m = 0; m < arrayRank; m++)
				{
					ref Label reference = ref array2[m];
					reference = generator.DefineLabel();
					ref Label reference2 = ref array3[m];
					reference2 = generator.DefineLabel();
					generator.Emit(OpCodes.Ldc_I4_0);
					loopCounts2[m].StoreFromStack(generator);
					generator.Emit(OpCodes.Br, array2[m]);
					generator.MarkLabel(array3[m]);
				}
				IStackObject stackObject5 = new LocalStackObject(elementType);
				terminal.LoadOnStack(generator);
				for (int n = 0; n < arrayRank; n++)
				{
					loopCounts2[n].LoadOnStack(generator);
				}
				generator.EmitCall(method3);
				stackObject5.StoreFromStack(generator);
				Label label3 = generator.DefineLabel();
				Label label4 = generator.DefineLabel();
				if (elementType.IsFloatingPoint())
				{
					stackObject5.LoadOnStack(generator);
					generator.EmitCall((elementType == BuiltinDataType.Single) ? method2 : method);
					generator.Emit(OpCodes.Brtrue, label4);
				}
				CompareAndStoreMin(generator, stackObject2, stackObject5, elementType, label3);
				StoreIndices(generator, loopCounts2, stackObject4);
				generator.Emit(OpCodes.Br_S, label4);
				generator.MarkLabel(label3);
				CompareAndStoreMax(generator, stackObject, stackObject5, elementType, label4);
				StoreIndices(generator, loopCounts2, stackObject3);
				generator.MarkLabel(label4);
				generator.MarkLabel(arg6);
				for (int num = arrayRank - 1; num >= 0; num--)
				{
					loopCounts2[num].LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4_1);
					generator.Emit(OpCodes.Add);
					loopCounts2[num].StoreFromStack(generator);
					generator.MarkLabel(array2[num]);
					loopCounts2[num].LoadOnStack(generator);
					array[num].LoadOnStack(generator);
					generator.EmitTypedOp(OpCodes.Blt, array3[num], BuiltinDataType.Int32);
				}
			}
			if (terminal2.IsOutputWired)
			{
				stackObject.LoadOnStack(generator);
				terminal2.StoreFromStack(generator);
			}
			if (terminal3.IsOutputWired)
			{
				stackObject3.LoadOnStack(generator);
				terminal3.StoreFromStack(generator);
			}
			if (terminal4.IsOutputWired)
			{
				stackObject2.LoadOnStack(generator);
				terminal4.StoreFromStack(generator);
			}
			if (terminal5.IsOutputWired)
			{
				stackObject4.LoadOnStack(generator);
				terminal5.StoreFromStack(generator);
			}
			Label arg7 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg7);
			generator.MarkLabel(arg);
			if (terminal2.IsOutputWired)
			{
				generator.EmitLoadDefaultValue(elementType);
				terminal2.StoreFromStack(generator);
			}
			if (terminal4.IsOutputWired)
			{
				generator.EmitLoadDefaultValue(elementType);
				terminal4.StoreFromStack(generator);
			}
			if (arrayRank == 1)
			{
				if (terminal3.IsOutputWired)
				{
					generator.Emit(OpCodes.Ldc_I4_M1);
					terminal3.StoreFromStack(generator);
				}
				if (terminal5.IsOutputWired)
				{
					generator.Emit(OpCodes.Ldc_I4_M1);
					terminal5.StoreFromStack(generator);
				}
			}
			else
			{
				if (terminal3.IsOutputWired)
				{
					generator.LoadConstantOnTheStack(arrayRank);
					generator.Emit(OpCodes.Newarr, typeof(int));
					terminal3.StoreFromStack(generator);
					for (int num2 = 0; num2 < arrayRank; num2++)
					{
						terminal3.LoadOnStack(generator);
						generator.LoadConstantOnTheStack(num2);
						generator.Emit(OpCodes.Ldc_I4_M1);
						generator.Emit(OpCodes.Stelem_I4);
					}
				}
				if (terminal5.IsOutputWired)
				{
					generator.LoadConstantOnTheStack(arrayRank);
					generator.Emit(OpCodes.Newarr, typeof(int));
					terminal5.StoreFromStack(generator);
					for (int num3 = 0; num3 < arrayRank; num3++)
					{
						terminal5.LoadOnStack(generator);
						generator.LoadConstantOnTheStack(num3);
						generator.Emit(OpCodes.Ldc_I4_M1);
						generator.Emit(OpCodes.Stelem_I4);
					}
				}
			}
			generator.MarkLabel(arg7);
		}
		Compiled = true;
	}

	private static void CompareAndStoreMax(ILGeneratorWrapper generator, IStackObject maximum, IStackObject currentValue, IDataType elementType, Label skipMaxLabel)
	{
		if (elementType.IsPrimitive)
		{
			currentValue.LoadOnStack(generator);
			maximum.LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Ble_S, skipMaxLabel, elementType);
		}
		else
		{
			LocalStackObject localStackObject = generator.EmitCompare(currentValue, maximum);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Ble_S, skipMaxLabel, BuiltinDataType.Int32);
		}
		currentValue.LoadOnStack(generator);
		maximum.StoreFromStack(generator);
	}

	private static void CompareAndStoreMin(ILGeneratorWrapper generator, IStackObject minimum, IStackObject currentValue, IDataType elementType, Label skipMinLabel)
	{
		if (elementType.IsPrimitive)
		{
			currentValue.LoadOnStack(generator);
			minimum.LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Bge_S, skipMinLabel, elementType);
		}
		else
		{
			LocalStackObject localStackObject = generator.EmitCompare(currentValue, minimum);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Bge_S, skipMinLabel, BuiltinDataType.Int32);
		}
		currentValue.LoadOnStack(generator);
		minimum.StoreFromStack(generator);
	}

	private static void StoreIndices(ILGeneratorWrapper generator, IStackObject[] loopCounts, IStackObject indexArray)
	{
		for (int i = 0; i < loopCounts.Length; i++)
		{
			indexArray.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(i);
			loopCounts[i].LoadOnStack(generator);
			generator.Emit(OpCodes.Stelem_I4);
		}
	}
}
