using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ArrayIndex : Primitive
{
	public int NumberOfChunks { get; private set; }

	public ArrayIndex(Element parent, int id, int numberOfChunks)
		: base(parent, id, "ArrayIndex")
	{
		NumberOfChunks = numberOfChunks;
		LogicException.Assert(NumberOfChunks >= 1);
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		Terminal array = InputTerminals.ElementAt(0);
		CompileIndexArray(generator, array, InputTerminals.Skip(1), OutputTerminals, NumberOfChunks);
		Compiled = true;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal static void CompileIndexArray(ILGeneratorWrapper generator, IStackObject array, IEnumerable<Terminal> chunkInputTerminals, IEnumerable<Terminal> chunkOutputTerminals, int numberOfChunks)
	{
		IDataType stackType = array.GetStackType();
		int arrayRank = stackType.GetArrayRank();
		LogicException.Assert(chunkInputTerminals.Count() == arrayRank * numberOfChunks);
		LogicException.Assert(chunkOutputTerminals.Count() == numberOfChunks);
		int num = -1;
		int num2 = 0;
		IEnumerable<Terminal> enumerable = null;
		IStackObject[] array2 = new IStackObject[arrayRank];
		bool[] array3 = new bool[arrayRank];
		List<IStackObject> list = new List<IStackObject>(arrayRank);
		IStackObject[] array4 = null;
		bool[] array5 = null;
		ConstantStackObject constantStackObject = new ConstantStackObject(0);
		IStackObject[] array6 = new IStackObject[arrayRank];
		Label arg = generator.DefineLabel();
		Label label = generator.DefineLabel();
		array.LoadOnStack(generator);
		generator.Emit(OpCodes.Brfalse, arg);
		for (int i = 0; i < numberOfChunks; i++)
		{
			Terminal terminal = chunkOutputTerminals.ElementAt(i);
			IEnumerable<Terminal> inputsForChunk = GetInputsForChunk(i, arrayRank, chunkInputTerminals);
			bool flag = true;
			bool flag2 = i == numberOfChunks - 1;
			Label arg2 = (flag2 ? label : generator.DefineLabel());
			int num3 = 0;
			foreach (Terminal item in inputsForChunk)
			{
				if (item.IsInputWired)
				{
					num = i;
					num2 = num3;
					enumerable = inputsForChunk;
					flag = false;
				}
				num3++;
			}
			Label label2 = generator.DefineLabel();
			if (!terminal.GetStackType().IsArray)
			{
				int num4 = 0;
				foreach (Terminal item2 in inputsForChunk)
				{
					if (item2.IsInputWired)
					{
						array6[num4] = item2;
					}
					else
					{
						LogicException.Assert(flag, "In order to index a single element, all inputs must be wired.");
						if (num4 == num2)
						{
							if (num == -1)
							{
								array6[num4] = new ConstantStackObject(i);
							}
							else
							{
								array6[num4] = new LocalStackObject(BuiltinDataType.Int32);
								enumerable.ElementAt(num4).LoadOnStack(generator);
								generator.LoadConstantOnTheStack(i - num);
								generator.Emit(OpCodes.Add);
								array6[num4].StoreFromStack(generator);
							}
						}
						else
						{
							LogicException.Assert(enumerable?.ElementAt(num4).IsInputWired ?? false, "In order to index a single element, all inputs must be wired.");
							array6[num4] = enumerable.ElementAt(num4);
						}
					}
					EmitVerifyIndex(generator, array6[num4], array, num4, label2);
					num4++;
				}
				array.LoadOnStack(generator);
				IStackObject[] array7 = array6;
				foreach (IStackObject stackObject in array7)
				{
					stackObject.LoadOnStack(generator);
				}
				generator.EmitArrayIndex(stackType);
				terminal.OutputWire.StoreFromStack(generator);
			}
			else
			{
				ConstructOutputArray(generator, array, enumerable, terminal);
				list.Clear();
				int num5 = 0;
				foreach (Terminal item3 in inputsForChunk)
				{
					if (item3.IsInputWired)
					{
						array2[num5] = item3;
						array3[num5] = false;
					}
					else if (!flag)
					{
						array2[num5] = constantStackObject;
						IStackObject stackObject2 = new LocalStackObject(typeof(int), generator);
						generator.EmitGetLength(array, num5, checkForNull: false);
						stackObject2.StoreFromStack(generator);
						list.Add(stackObject2);
						array3[num5] = true;
					}
					else
					{
						IStackObject stackObject3 = array2[num5];
						if (num5 == num2)
						{
							if (num == -1)
							{
								array2[num5] = new ConstantStackObject(i);
							}
							else
							{
								stackObject3.LoadOnStack(generator);
								if (stackObject3 is Terminal)
								{
									array2[num5] = new LocalStackObject(typeof(int), generator);
									stackObject3 = array2[num5];
								}
								generator.Emit(OpCodes.Ldc_I4_1);
								generator.Emit(OpCodes.Add);
								stackObject3.StoreFromStack(generator);
							}
						}
						else if (enumerable == null || enumerable.ElementAt(num5).InputWire == null)
						{
							array2[num5] = constantStackObject;
							IStackObject stackObject4 = new LocalStackObject(typeof(int), generator);
							generator.EmitGetLength(array, num5, checkForNull: false);
							stackObject4.StoreFromStack(generator);
							list.Add(stackObject4);
							array3[num5] = true;
						}
					}
					if (!array3[num5])
					{
						EmitVerifyIndex(generator, array2[num5], array, num5, label2);
					}
					num5++;
				}
				if (!flag || i == 0)
				{
					int arrayRank2 = terminal.GetStackType().GetArrayRank();
					array4 = new IStackObject[arrayRank2];
					array5 = new bool[arrayRank2];
					for (int k = 0; k < arrayRank2; k++)
					{
						array4[k] = constantStackObject;
						array5[k] = true;
					}
				}
				CopyArraySlice(generator, array, array2, array3, list, terminal, array4, array5, null);
			}
			generator.Emit(OpCodes.Br, arg2);
			generator.MarkLabel(label2);
			generator.EmitLoadDefaultValue(terminal.TerminalType);
			terminal.OutputWire.StoreFromStack(generator);
			if (!flag2)
			{
				generator.MarkLabel(arg2);
			}
		}
		generator.Emit(OpCodes.Br, label);
		generator.MarkLabel(arg);
		for (int l = 0; l < numberOfChunks; l++)
		{
			Terminal terminal2 = chunkOutputTerminals.ElementAt(l);
			generator.EmitLoadDefaultValue(terminal2.TerminalType);
			terminal2.OutputWire.StoreFromStack(generator);
		}
		generator.MarkLabel(label);
	}

	private static void EmitVerifyIndex(ILGeneratorWrapper generator, IStackObject indexTemp, IStackObject array, int dimension, Label outOfBoundsLabel)
	{
		indexTemp.LoadOnStack(generator);
		generator.EmitGetLength(array, dimension, checkForNull: false);
		generator.EmitTypedOp(OpCodes.Bge, outOfBoundsLabel, BuiltinDataType.Int32);
		indexTemp.LoadOnStack(generator);
		generator.LoadConstantOnTheStack(0);
		generator.EmitTypedOp(OpCodes.Blt, outOfBoundsLabel, BuiltinDataType.Int32);
	}

	private static IEnumerable<Terminal> GetInputsForChunk(int chunk, int chunkSize, IEnumerable<Terminal> chunkInputTerminals)
	{
		return chunkInputTerminals.Skip(chunk * chunkSize).Take(chunkSize);
	}

	private static void ConstructOutputArray(ILGeneratorWrapper generator, IStackObject arrayTerminal, IEnumerable<Terminal> chunkInputs, Terminal outputArray)
	{
		IDataType stackType = outputArray.GetStackType();
		if (chunkInputs == null)
		{
			for (int i = 1; i < arrayTerminal.GetStackType().GetArrayRank(); i++)
			{
				generator.EmitGetLength(arrayTerminal, i, checkForNull: false);
			}
		}
		else
		{
			int num = 0;
			foreach (Terminal chunkInput in chunkInputs)
			{
				if (chunkInput.InputWire == null)
				{
					generator.EmitGetLength(arrayTerminal, num, checkForNull: false);
				}
				num++;
			}
		}
		if (stackType.GetArrayRank() == 1)
		{
			generator.Emit(OpCodes.Newarr, stackType.GetElementType().CompiledType);
		}
		else
		{
			ConstructorInfo arrayConstructor = generator.GetArrayConstructor(stackType.CompiledType);
			generator.Emit(OpCodes.Newobj, arrayConstructor);
		}
		outputArray.StoreFromStack(generator);
	}

	internal static void CopyArraySlice(ILGeneratorWrapper generator, IStackObject sourceArray, IStackObject[] sourceStartValues, bool[] sourceIndicesToIncrement, IList<IStackObject> sourceEndValues, IStackObject destinationArray, IStackObject[] destinationStartValues, bool[] destinationIndicesToIncrement, IList<IStackObject> destinationEndValues)
	{
		sourceIndicesToIncrement.Verify(sourceIndicesToIncrement.Count((bool i) => i) == destinationIndicesToIncrement.Count((bool i) => i), ExceptionGenerator.Argument, "sourceIndicesToIncrement");
		int num = sourceIndicesToIncrement.Count((bool i) => i);
		IDataType stackType = sourceArray.GetStackType();
		IDataType stackType2 = destinationArray.GetStackType();
		MethodInfo method = stackType.CompiledType.GetMethod("Get", BindingFlags.Instance | BindingFlags.Public);
		MethodInfo method2 = stackType2.CompiledType.GetMethod("Set", BindingFlags.Instance | BindingFlags.Public);
		Label[] array = new Label[num];
		Label[] array2 = new Label[num];
		bool flag = sourceEndValues != null;
		IList<IStackObject> list = (flag ? sourceEndValues : destinationEndValues);
		IStackObject[] array3 = new IStackObject[sourceStartValues.Length];
		IStackObject[] array4 = new IStackObject[destinationStartValues.Length];
		IStackObject[] array5 = new IStackObject[num];
		IStackObject[] array6 = new IStackObject[num];
		int num2 = 0;
		int num3 = 0;
		for (; num2 < sourceStartValues.Length; num2++)
		{
			if (sourceIndicesToIncrement[num2])
			{
				array3[num2] = new LocalStackObject(typeof(int), generator);
				array5[num3] = array3[num2];
				num3++;
			}
			else
			{
				array3[num2] = sourceStartValues[num2];
			}
		}
		int num4 = 0;
		int num5 = 0;
		for (; num4 < destinationStartValues.Length; num4++)
		{
			if (destinationIndicesToIncrement[num4])
			{
				array4[num4] = new LocalStackObject(typeof(int), generator);
				array6[num5] = array4[num4];
				num5++;
			}
			else
			{
				array4[num4] = destinationStartValues[num4];
			}
		}
		int startIndex = 0;
		int startIndex2 = 0;
		for (int num6 = 0; num6 < num; num6++)
		{
			ref Label reference = ref array2[num6];
			reference = generator.DefineLabel();
			ref Label reference2 = ref array[num6];
			reference2 = generator.DefineLabel();
			startIndex = sourceIndicesToIncrement.FindIndex(startIndex, (bool increment) => increment);
			sourceStartValues[startIndex].LoadOnStack(generator);
			array5[num6].StoreFromStack(generator);
			startIndex++;
			startIndex2 = destinationIndicesToIncrement.FindIndex(startIndex2, (bool increment) => increment);
			destinationStartValues[startIndex2].LoadOnStack(generator);
			array6[num6].StoreFromStack(generator);
			startIndex2++;
			generator.Emit(OpCodes.Br, array2[num6]);
			generator.MarkLabel(array[num6]);
		}
		destinationArray.LoadOnStack(generator);
		IStackObject[] array7 = array4;
		foreach (IStackObject stackObject in array7)
		{
			stackObject.LoadOnStack(generator);
		}
		sourceArray.LoadOnStack(generator);
		IStackObject[] array8 = array3;
		foreach (IStackObject stackObject2 in array8)
		{
			stackObject2.LoadOnStack(generator);
		}
		generator.EmitCall(method);
		generator.EmitCall(method2);
		for (int num9 = num - 1; num9 >= 0; num9--)
		{
			array5[num9].LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_1);
			generator.Emit(OpCodes.Add);
			array5[num9].StoreFromStack(generator);
			array6[num9].LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_1);
			generator.Emit(OpCodes.Add);
			array6[num9].StoreFromStack(generator);
			generator.MarkLabel(array2[num9]);
			if (flag)
			{
				array5[num9].LoadOnStack(generator);
			}
			else
			{
				array6[num9].LoadOnStack(generator);
			}
			list[num9].LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Blt, array[num9], list[num9].GetStackType());
		}
	}

	internal static void CopyArraySlice(ILGeneratorWrapper generator, IStackObject sourceArray, IStackObject[] sourceStartValues, bool[] sourceIndicesToIncrement, IStackObject destinationArray, IStackObject[] destinationStartValues, bool[] destinationIndicesToIncrement, IList<IStackObject> loopIterationLengths)
	{
		List<IStackObject> list = new List<IStackObject>(loopIterationLengths.Count);
		int i = 0;
		int num = 0;
		for (; i < sourceStartValues.Length; i++)
		{
			if (sourceIndicesToIncrement[i])
			{
				IStackObject stackObject = new LocalStackObject(typeof(int), generator);
				list.Add(stackObject);
				sourceStartValues[i].LoadOnStack(generator);
				loopIterationLengths[num].LoadOnStack(generator);
				generator.Emit(OpCodes.Add);
				stackObject.StoreFromStack(generator);
				num++;
			}
		}
		CopyArraySlice(generator, sourceArray, sourceStartValues, sourceIndicesToIncrement, list, destinationArray, destinationStartValues, destinationIndicesToIncrement, null);
	}
}
