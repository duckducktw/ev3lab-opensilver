using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class InsertIntoArray : Primitive
{
	public InsertIntoArray(Element parent, int id)
		: base(parent, id, "InsertIntoArray")
	{
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() >= 3);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = OutputTerminals.First();
		if (terminal.IsOutputWired)
		{
			Terminal terminal2 = InputTerminals.ElementAt(0);
			int arrayRank = terminal2.TerminalType.GetArrayRank();
			IStackObject stackObject = null;
			int num = -1;
			for (int i = 0; i < arrayRank; i++)
			{
				if (InputTerminals.ElementAt(1 + i).IsInputWired)
				{
					stackObject = InputTerminals.ElementAt(1 + i);
					num = i;
					break;
				}
			}
			Terminal[] array = new Terminal[InputTerminals.Count() - arrayRank - 1];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = InputTerminals.ElementAt(1 + arrayRank + j);
			}
			Label label = generator.DefineLabel();
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg2);
			generator.EmitArrayLength(terminal2, default);
			generator.Emit(OpCodes.Brtrue, arg);
			generator.MarkLabel(arg2);
			if (array[0].TerminalType.IsArray)
			{
				generator.EmitArrayLength(array[0], label);
				generator.Emit(OpCodes.Brfalse, label);
			}
			generator.MarkLabel(arg);
			Label arg3 = generator.DefineLabel();
			if (num == -1)
			{
				num = 0;
				stackObject = new LocalStackObject(BuiltinDataType.Int32);
				generator.EmitGetLength(terminal2, 0, checkForNull: true);
				stackObject.StoreFromStack(generator);
				generator.Emit(OpCodes.Br, arg3);
			}
			stackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Blt, label, BuiltinDataType.Int32);
			stackObject.LoadOnStack(generator);
			generator.EmitGetLength(terminal2, num, checkForNull: true);
			generator.EmitTypedOp(OpCodes.Bgt, label, BuiltinDataType.Int32);
			generator.MarkLabel(arg3);
			IStackObject[] array2 = new IStackObject[arrayRank];
			for (int k = 0; k < arrayRank; k++)
			{
				array2[k] = new LocalStackObject(BuiltinDataType.Int32);
			}
			Label arg4 = generator.DefineLabel();
			Label label2 = generator.DefineLabel();
			generator.EmitArrayLength(terminal2, label2);
			generator.Emit(OpCodes.Brfalse, label2);
			for (int l = 0; l < arrayRank; l++)
			{
				if (l == num)
				{
					IStackObject stackObject2 = array2[l];
					generator.EmitGetLength(terminal2, l, checkForNull: false);
					stackObject2.StoreFromStack(generator);
					Terminal[] array3 = array;
					foreach (Terminal terminal3 in array3)
					{
						if (terminal3.TerminalType.IsArray && terminal3.TerminalType.GetArrayRank() == arrayRank)
						{
							stackObject2.LoadOnStack(generator);
							generator.EmitGetLength(terminal3, l, checkForNull: true);
							generator.Emit(OpCodes.Add);
							stackObject2.StoreFromStack(generator);
						}
						else
						{
							stackObject2.LoadOnStack(generator);
							generator.Emit(OpCodes.Ldc_I4_1);
							generator.Emit(OpCodes.Add);
							stackObject2.StoreFromStack(generator);
						}
					}
				}
				else
				{
					generator.EmitGetLength(terminal2, l, checkForNull: false);
					array2[l].StoreFromStack(generator);
				}
			}
			generator.Emit(OpCodes.Br, arg4);
			generator.MarkLabel(label2);
			int n = 0;
			int num2 = 0;
			for (; n < arrayRank; n++)
			{
				if (n == num)
				{
					IStackObject stackObject3 = array2[n];
					if (array[0].TerminalType.IsArray && array[0].TerminalType.GetArrayRank() == arrayRank)
					{
						generator.EmitGetLength(array[0], n, checkForNull: false);
					}
					else
					{
						generator.Emit(OpCodes.Ldc_I4_1);
					}
					stackObject3.StoreFromStack(generator);
					foreach (Terminal item in array.Skip(1))
					{
						if (item.TerminalType.IsArray && item.TerminalType.GetArrayRank() == arrayRank)
						{
							stackObject3.LoadOnStack(generator);
							generator.EmitGetLength(item, n, checkForNull: true);
							generator.Emit(OpCodes.Add);
							stackObject3.StoreFromStack(generator);
						}
						else
						{
							stackObject3.LoadOnStack(generator);
							generator.Emit(OpCodes.Ldc_I4_1);
							generator.Emit(OpCodes.Add);
							stackObject3.StoreFromStack(generator);
						}
					}
				}
				else
				{
					if (array[0].TerminalType.IsArray && array[0].TerminalType.GetArrayRank() == arrayRank)
					{
						generator.EmitGetLength(array[0], n, checkForNull: false);
					}
					else
					{
						generator.EmitGetLength(array[0], num2, checkForNull: false);
						num2++;
					}
					array2[n].StoreFromStack(generator);
				}
			}
			generator.MarkLabel(arg4);
			generator.EmitAllocateArray(terminal, array2);
			IStackObject stackObject4 = new ConstantStackObject(0);
			IStackObject[] array4 = new IStackObject[arrayRank];
			bool[] array5 = new bool[arrayRank];
			IStackObject[] array6 = new IStackObject[arrayRank];
			bool[] array7 = new bool[arrayRank];
			IStackObject[] array8 = new IStackObject[arrayRank];
			for (int num3 = 0; num3 < arrayRank; num3++)
			{
				array4[num3] = stackObject4;
				array5[num3] = true;
				array6[num3] = stackObject4;
				array7[num3] = true;
				array8[num3] = new LocalStackObject(BuiltinDataType.Int32);
			}
			Label label3 = generator.DefineLabel();
			generator.EmitArrayLength(terminal2, label3);
			generator.Emit(OpCodes.Brfalse, label3);
			for (int num4 = 0; num4 < arrayRank; num4++)
			{
				if (num4 == num)
				{
					stackObject.LoadOnStack(generator);
					array8[num4].StoreFromStack(generator);
				}
				else
				{
					generator.EmitGetLength(terminal2, num4, checkForNull: false);
					array8[num4].StoreFromStack(generator);
				}
			}
			ArrayIndex.CopyArraySlice(generator, terminal2, array4, array5, terminal, array6, array7, array8);
			generator.MarkLabel(label3);
			IStackObject stackObject5 = new LocalStackObject(BuiltinDataType.Int32);
			stackObject.LoadOnStack(generator);
			stackObject5.StoreFromStack(generator);
			array6[num] = stackObject5;
			Terminal[] array9 = array;
			foreach (Terminal terminal4 in array9)
			{
				if (terminal4.TerminalType.IsArray)
				{
					Label label4 = generator.DefineLabel();
					generator.EmitArrayLength(terminal4, label4);
					generator.Emit(OpCodes.Brfalse, label4);
					IStackObject stackObject6 = new LocalStackObject(BuiltinDataType.Int32);
					IStackObject stackObject7 = new LocalStackObject(BuiltinDataType.Int32);
					if (terminal4.TerminalType.GetArrayRank() == arrayRank)
					{
						array7[num] = true;
						for (int num6 = 0; num6 < arrayRank; num6++)
						{
							if (num6 == num)
							{
								generator.EmitGetLength(terminal4, num6, checkForNull: false);
								array8[num6].StoreFromStack(generator);
								continue;
							}
							generator.EmitGetLength(terminal, num6, checkForNull: false);
							stackObject6.StoreFromStack(generator);
							generator.EmitGetLength(terminal4, num6, checkForNull: false);
							stackObject7.StoreFromStack(generator);
							ReplaceArraySubset.StoreMinimumDimLength(generator, stackObject6, stackObject7, array8[num6]);
						}
						ArrayIndex.CopyArraySlice(generator, terminal4, array4, array5, terminal, array6, array7, array8);
						stackObject5.LoadOnStack(generator);
						array8[num].LoadOnStack(generator);
						generator.Emit(OpCodes.Add);
						stackObject5.StoreFromStack(generator);
					}
					else
					{
						IStackObject[] sourceStartValues = array4.Take(arrayRank - 1).ToArray();
						bool[] sourceIndicesToIncrement = array5.Take(arrayRank - 1).ToArray();
						IStackObject[] loopIterationLengths = array8.Take(arrayRank - 1).ToArray();
						array7[num] = false;
						int num7 = 0;
						int num8 = 0;
						for (; num7 < arrayRank; num7++)
						{
							if (num7 != num)
							{
								generator.EmitGetLength(terminal, num7, checkForNull: false);
								stackObject6.StoreFromStack(generator);
								generator.EmitGetLength(terminal4, num8, checkForNull: false);
								stackObject7.StoreFromStack(generator);
								ReplaceArraySubset.StoreMinimumDimLength(generator, stackObject6, stackObject7, array8[num8]);
								num8++;
							}
						}
						ArrayIndex.CopyArraySlice(generator, terminal4, sourceStartValues, sourceIndicesToIncrement, terminal, array6, array7, loopIterationLengths);
						stackObject5.LoadOnStack(generator);
						generator.Emit(OpCodes.Ldc_I4_1);
						generator.Emit(OpCodes.Add);
						stackObject5.StoreFromStack(generator);
					}
					generator.MarkLabel(label4);
				}
				else
				{
					terminal.LoadOnStack(generator);
					stackObject5.LoadOnStack(generator);
					terminal4.LoadOnStack(generator);
					generator.Emit(OpCodes.Stelem, terminal4.TerminalType.CompiledType);
					stackObject5.LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4_1);
					generator.Emit(OpCodes.Add);
					stackObject5.StoreFromStack(generator);
				}
			}
			Label label5 = generator.DefineLabel();
			generator.EmitArrayLength(terminal2, label5);
			generator.Emit(OpCodes.Brfalse, label5);
			array4[num] = stackObject;
			array7[num] = true;
			for (int num9 = 0; num9 < arrayRank; num9++)
			{
				if (num9 == num)
				{
					generator.EmitGetLength(terminal2, num9, checkForNull: false);
					stackObject.LoadOnStack(generator);
					generator.Emit(OpCodes.Sub);
					array8[num9].StoreFromStack(generator);
				}
				else
				{
					generator.EmitGetLength(terminal2, num9, checkForNull: false);
					array8[num9].StoreFromStack(generator);
				}
			}
			ArrayIndex.CopyArraySlice(generator, terminal2, array4, array5, terminal, array6, array7, array8);
			generator.Emit(OpCodes.Br, label5);
			generator.MarkLabel(label);
			terminal2.LoadOnStack(generator);
			terminal.StoreFromStack(generator);
			generator.MarkLabel(label5);
		}
		Compiled = true;
	}
}
