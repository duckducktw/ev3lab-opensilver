using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ReplaceArraySubset : Primitive
{
	private int ChunkSize { get; set; }

	public int NumberOfChunks { get; private set; }

	private int NumberOfDimensions { get; set; }

	public ReplaceArraySubset(Element parent, int id, int numberOfChunks)
		: base(parent, id, "ReplaceArraySubset")
	{
		NumberOfChunks = numberOfChunks;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		Terminal terminal = InputTerminals.ElementAt(0);
		IDataType terminalType = terminal.TerminalType;
		Terminal terminal2 = OutputTerminals.ElementAt(0);
		IDataType terminalType2 = terminal2.TerminalType;
		LogicException.Assert(InputTerminals.Count() == 1 + (terminalType.GetArrayRank() + 1) * NumberOfChunks);
		LogicException.Assert(OutputTerminals.Count() == 1);
		if (terminal2.IsOutputWired)
		{
			NumberOfDimensions = terminalType.GetArrayRank();
			ChunkSize = NumberOfDimensions + 1;
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			generator.EmitArrayClone(terminal);
			terminal2.StoreFromStack(generator);
			int num = -1;
			int num2 = -1;
			MethodInfo method = terminalType2.CompiledType.GetMethod("Set", BindingFlags.Instance | BindingFlags.Public);
			IStackObject[] array = new IStackObject[NumberOfDimensions];
			ConstantStackObject constantStackObject = new ConstantStackObject(0);
			IStackObject[] array2 = null;
			bool[] array3 = null;
			IStackObject[] array4 = new IStackObject[NumberOfDimensions];
			bool[] array5 = new bool[NumberOfDimensions];
			List<IStackObject> list = new List<IStackObject>(NumberOfDimensions);
			for (int i = 0; i < NumberOfChunks; i++)
			{
				generator.BeginExceptionBlock();
				bool flag = IsDefaultChunk(i);
				if (!flag)
				{
					num = i;
				}
				Terminal elementTerminal = GetElementTerminal(i);
				IDataType terminalType3 = elementTerminal.TerminalType;
				if (!terminalType3.IsArray)
				{
					terminal2.LoadOnStack(generator);
					if (flag)
					{
						for (int j = 0; j < NumberOfDimensions; j++)
						{
							if (i == 0)
							{
								generator.Emit(OpCodes.Ldc_I4_0);
								num2 = 0;
							}
							else if (j == num2)
							{
								if (num == -1)
								{
									generator.LoadConstantOnTheStack(i);
									continue;
								}
								GetIndexTerminal(num, j).LoadOnStack(generator);
								generator.LoadConstantOnTheStack(i - num);
								generator.Emit(OpCodes.Add);
							}
							else if (num == -1)
							{
								generator.Emit(OpCodes.Ldc_I4_0);
							}
							else
							{
								GetIndexTerminal(num, j).LoadOnStack(generator);
							}
						}
					}
					else
					{
						for (int k = 0; k < NumberOfDimensions; k++)
						{
							GetIndexTerminal(i, k).LoadOnStack(generator);
						}
						num2 = NumberOfDimensions - 1;
					}
					elementTerminal.LoadOnStack(generator);
					if (terminalType.GetArrayRank() == 1)
					{
						generator.Emit(OpCodes.Stelem, terminalType3.CompiledType);
					}
					else
					{
						generator.EmitCall(method);
					}
				}
				else
				{
					Label arg3 = generator.DefineLabel();
					if (flag)
					{
						if (i == 0)
						{
							array4[0] = constantStackObject;
							array5[0] = false;
							num2 = 0;
							elementTerminal.LoadOnStack(generator);
							generator.Emit(OpCodes.Brfalse, arg3);
							int num3 = 1;
							int num4 = 0;
							while (num3 < NumberOfDimensions)
							{
								IStackObject stackObject = new LocalStackObject(typeof(int), generator);
								IStackObject stackObject2 = new LocalStackObject(typeof(int), generator);
								generator.EmitGetLength(elementTerminal, num4, checkForNull: false);
								stackObject2.StoreFromStack(generator);
								if (array[num3] == null)
								{
									array[num3] = new LocalStackObject(typeof(int), generator);
									generator.EmitGetLength(terminal, num3, checkForNull: false);
									array[num3].StoreFromStack(generator);
								}
								StoreMinimumDimLength(generator, stackObject2, array[num3], stackObject);
								array4[num3] = constantStackObject;
								list.Add(stackObject);
								array5[num3] = true;
								num3++;
								num4++;
							}
						}
						else if (num == -1)
						{
							array4[0] = new ConstantStackObject(i);
							elementTerminal.LoadOnStack(generator);
							generator.Emit(OpCodes.Brfalse, arg3);
							int num5 = 1;
							int num6 = 0;
							while (num5 < NumberOfDimensions)
							{
								IStackObject dimLength = list[num6];
								IStackObject stackObject3 = new LocalStackObject(typeof(int), generator);
								generator.EmitGetLength(elementTerminal, num6, checkForNull: false);
								stackObject3.StoreFromStack(generator);
								if (array[num5] == null)
								{
									array[num5] = new LocalStackObject(typeof(int), generator);
									generator.EmitGetLength(terminal, num5, checkForNull: false);
									array[num5].StoreFromStack(generator);
								}
								StoreMinimumDimLength(generator, stackObject3, array[num5], dimLength);
								num5++;
								num6++;
							}
						}
						else
						{
							IStackObject stackObject4 = array4[num2];
							stackObject4.LoadOnStack(generator);
							if (stackObject4 is Terminal)
							{
								array4[num2] = new LocalStackObject(typeof(int), generator);
								stackObject4 = array4[num2];
							}
							generator.Emit(OpCodes.Ldc_I4_1);
							generator.Emit(OpCodes.Add);
							stackObject4.StoreFromStack(generator);
							if (terminalType3.GetArrayRank() == NumberOfDimensions)
							{
								list[num2].LoadOnStack(generator);
								generator.Emit(OpCodes.Ldc_I4_1);
								generator.Emit(OpCodes.Sub);
								list[num2].StoreFromStack(generator);
							}
							elementTerminal.LoadOnStack(generator);
							generator.Emit(OpCodes.Brfalse, arg3);
							int l = 0;
							int num7 = 0;
							for (; l < NumberOfDimensions; l++)
							{
								if (GetIndexTerminal(num, l).InputWire == null)
								{
									IStackObject dimLength2 = list[num7];
									IStackObject stackObject5 = new LocalStackObject(typeof(int), generator);
									generator.EmitGetLength(elementTerminal, num7, checkForNull: false);
									stackObject5.StoreFromStack(generator);
									if (array[l] == null)
									{
										array[l] = new LocalStackObject(typeof(int), generator);
										generator.EmitGetLength(terminal, l, checkForNull: false);
										array[l].StoreFromStack(generator);
									}
									IStackObject second = array[l];
									StoreMinimumDimLength(generator, stackObject5, second, dimLength2);
									num7++;
								}
							}
						}
					}
					else if (terminalType3.GetArrayRank() == NumberOfDimensions)
					{
						list.Clear();
						elementTerminal.LoadOnStack(generator);
						generator.Emit(OpCodes.Brfalse, arg3);
						for (int m = 0; m < NumberOfDimensions; m++)
						{
							Terminal indexTerminal = GetIndexTerminal(i, m);
							LogicException.Assert(indexTerminal.IsInputWired);
							array4[m] = indexTerminal;
							array5[m] = true;
							IStackObject stackObject6 = new LocalStackObject(typeof(int), generator);
							list.Add(stackObject6);
							IStackObject stackObject7 = new LocalStackObject(typeof(int), generator);
							generator.EmitGetLength(elementTerminal, m, checkForNull: false);
							stackObject7.StoreFromStack(generator);
							if (array[m] == null)
							{
								array[m] = new LocalStackObject(typeof(int), generator);
								generator.EmitGetLength(terminal, m, checkForNull: false);
								array[m].StoreFromStack(generator);
							}
							IStackObject stackObject8 = new LocalStackObject(typeof(int), generator);
							array[m].LoadOnStack(generator);
							indexTerminal.LoadOnStack(generator);
							generator.Emit(OpCodes.Sub);
							stackObject8.StoreFromStack(generator);
							StoreMinimumDimLength(generator, stackObject7, stackObject8, stackObject6);
						}
						num2 = NumberOfDimensions - 1;
					}
					else
					{
						list.Clear();
						elementTerminal.LoadOnStack(generator);
						generator.Emit(OpCodes.Brfalse, arg3);
						int n = 0;
						int num8 = 0;
						for (; n < NumberOfDimensions; n++)
						{
							Terminal indexTerminal2 = GetIndexTerminal(i, n);
							if (indexTerminal2.IsInputWired)
							{
								num2 = n;
								array4[n] = indexTerminal2;
								array5[n] = false;
								continue;
							}
							IStackObject stackObject9 = new LocalStackObject(typeof(int), generator);
							IStackObject stackObject10 = new LocalStackObject(typeof(int), generator);
							generator.EmitGetLength(elementTerminal, num8, checkForNull: false);
							stackObject10.StoreFromStack(generator);
							if (array[n] == null)
							{
								array[n] = new LocalStackObject(typeof(int), generator);
								generator.EmitGetLength(terminal, n, checkForNull: false);
								array[n].StoreFromStack(generator);
							}
							StoreMinimumDimLength(generator, stackObject10, array[n], stackObject9);
							num8++;
							array4[n] = constantStackObject;
							list.Add(stackObject9);
							array5[n] = true;
						}
					}
					if (!flag || i == 0)
					{
						array2 = new IStackObject[list.Count];
						array3 = new bool[list.Count];
						for (int num9 = 0; num9 < list.Count; num9++)
						{
							array2[num9] = constantStackObject;
							array3[num9] = true;
						}
					}
					ArrayIndex.CopyArraySlice(generator, elementTerminal, array2, array3, terminal2, array4, array5, list);
					generator.MarkLabel(arg3);
				}
				generator.BeginCatchBlock(typeof(IndexOutOfRangeException));
				generator.Emit(OpCodes.Pop);
				generator.EndExceptionBlock();
			}
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldnull);
			terminal2.StoreFromStack(generator);
			generator.MarkLabel(arg2);
		}
		Compiled = true;
	}

	private bool IsDefaultChunk(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		for (int i = 0; i < NumberOfDimensions; i++)
		{
			if (GetIndexTerminal(chunk, i).IsInputWired)
			{
				return false;
			}
		}
		return true;
	}

	private Terminal GetIndexTerminal(int chunk, int dimension)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		dimension.Verify(dimension >= 0 && dimension < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "dimension");
		return InputTerminals.ElementAt(1 + chunk * ChunkSize + dimension);
	}

	private Terminal GetElementTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		return InputTerminals.ElementAt(1 + chunk * ChunkSize + NumberOfDimensions);
	}

	internal static void StoreMinimumDimLength(ILGeneratorWrapper generator, IStackObject first, IStackObject second, IStackObject dimLength)
	{
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		first.LoadOnStack(generator);
		second.LoadOnStack(generator);
		generator.EmitTypedOp(OpCodes.Blt_S, arg, first.GetStackType());
		second.LoadOnStack(generator);
		generator.Emit(OpCodes.Br_S, arg2);
		generator.MarkLabel(arg);
		first.LoadOnStack(generator);
		generator.MarkLabel(arg2);
		dimLength.StoreFromStack(generator);
	}
}
