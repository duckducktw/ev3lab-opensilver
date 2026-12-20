using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class BuildArray : Primitive
{
	public BuildArray(Element parent, int id)
		: base(parent, id, "BuildArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() >= 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = OutputTerminals.ElementAt(0);
		IDataType terminalType = terminal.TerminalType;
		IDataType elementType = terminalType.GetElementType();
		LocalBuilder local = CalculateRankLengths(generator, terminalType);
		if (terminalType.GetArrayRank() == 1)
		{
			generator.LoadLocal(local, isByReference: false);
			generator.Emit(OpCodes.Newarr, terminalType.GetElementType().CompiledType);
		}
		else
		{
			ConstructorInfo arrayConstructor = generator.GetArrayConstructor(terminalType.CompiledType);
			for (int i = 0; i < terminalType.GetArrayRank(); i++)
			{
				generator.LoadLocal(local, isByReference: false);
				generator.LoadConstantOnTheStack(i);
				generator.Emit(OpCodes.Ldelem_I4);
			}
			generator.Emit(OpCodes.Newobj, arrayConstructor);
		}
		terminal.OutputWire.StoreFromStack(generator);
		LocalStackObject localStackObject = new LocalStackObject(typeof(int), generator);
		generator.Emit(OpCodes.Ldc_I4_0);
		localStackObject.StoreFromStack(generator);
		ConstantStackObject sourceOffset = new ConstantStackObject(0);
		foreach (Terminal inputTerminal in InputTerminals)
		{
			IDataType terminalType2 = inputTerminal.TerminalType;
			if (terminalType2.IsArray)
			{
				Label arg = generator.DefineLabel();
				inputTerminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Brfalse, arg);
				EmitArrayCopy(generator, inputTerminal, sourceOffset, terminal, localStackObject);
				localStackObject.LoadOnStack(generator);
				if (terminalType2.GetArrayRank() == terminalType.GetArrayRank())
				{
					generator.EmitGetLength(inputTerminal, 0, checkForNull: false);
				}
				else
				{
					generator.Emit(OpCodes.Ldc_I4_1);
				}
				generator.Emit(OpCodes.Add);
				localStackObject.StoreFromStack(generator);
				generator.MarkLabel(arg);
			}
			else
			{
				terminal.OutputWire.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				inputTerminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Stelem, elementType.CompiledType);
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Add);
				localStackObject.StoreFromStack(generator);
			}
		}
		Compiled = true;
	}

	private LocalBuilder CalculateRankLengths(ILGeneratorWrapper generator, IDataType arrayOutType)
	{
		LocalBuilder localBuilder;
		LocalBuilder localBuilder2;
		if (arrayOutType.GetArrayRank() > 1)
		{
			localBuilder = generator.DeclareLocal(typeof(int[]));
			localBuilder2 = generator.DeclareLocal(typeof(int));
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.StoreLocal(localBuilder2);
			generator.LoadConstantOnTheStack(arrayOutType.GetArrayRank());
			generator.Emit(OpCodes.Newarr, typeof(int));
			generator.StoreLocal(localBuilder);
		}
		else
		{
			localBuilder = generator.DeclareLocal(typeof(int));
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.StoreLocal(localBuilder);
			localBuilder2 = null;
		}
		int inputsWithLessRank = 0;
		foreach (Terminal inputTerminal in InputTerminals)
		{
			GetMaxArrayDimSize(generator, inputTerminal, localBuilder, localBuilder2, ref inputsWithLessRank, arrayOutType);
		}
		if (inputsWithLessRank > 0)
		{
			LoadOuterArrayLength(generator, localBuilder);
			generator.LoadConstantOnTheStack(inputsWithLessRank);
			generator.Emit(OpCodes.Add);
			StoreOuterArrayLength(generator, localBuilder);
		}
		return localBuilder;
	}

	internal static void GetMaxArrayDimSize(ILGeneratorWrapper generator, IStackObject arrayInput, LocalBuilder arrayLengths, LocalBuilder inputLengthLocal, ref int inputsWithLessRank, IDataType arrayOutType)
	{
		IDataType stackType = arrayInput.GetStackType();
		if (stackType.IsArray)
		{
			Label arg = generator.DefineLabel();
			arrayInput.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			bool flag = stackType.GetArrayRank() == arrayOutType.GetArrayRank();
			if (flag)
			{
				LoadOuterArrayLength(generator, arrayLengths);
				generator.EmitGetLength(arrayInput, 0, checkForNull: false);
				generator.Emit(OpCodes.Add);
				StoreOuterArrayLength(generator, arrayLengths);
			}
			else
			{
				inputsWithLessRank++;
			}
			for (int i = 1; i < arrayOutType.GetArrayRank(); i++)
			{
				Label arg2 = generator.DefineLabel();
				int dimension = i - 1;
				if (flag)
				{
					dimension = i;
				}
				generator.EmitGetLength(arrayInput, dimension, checkForNull: false);
				generator.StoreLocal(inputLengthLocal);
				generator.LoadLocal(inputLengthLocal, isByReference: false);
				generator.LoadLocal(arrayLengths, isByReference: false);
				generator.LoadConstantOnTheStack(i);
				generator.Emit(OpCodes.Ldelem_I4);
				generator.EmitTypedOp(OpCodes.Blt_S, arg2, BuiltinDataType.Int32);
				generator.LoadLocal(arrayLengths, isByReference: false);
				generator.LoadConstantOnTheStack(i);
				generator.LoadLocal(inputLengthLocal, isByReference: false);
				generator.Emit(OpCodes.Stelem_I4);
				generator.MarkLabel(arg2);
			}
			generator.MarkLabel(arg);
		}
		else
		{
			inputsWithLessRank++;
		}
	}

	private static void LoadOuterArrayLength(ILGeneratorWrapper generator, LocalBuilder localLength)
	{
		if (localLength.LocalType.IsArray)
		{
			generator.LoadLocal(localLength, isByReference: false);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.Emit(OpCodes.Ldelema, typeof(int));
			generator.Emit(OpCodes.Dup);
			generator.Emit(OpCodes.Ldobj, typeof(int));
		}
		else
		{
			generator.LoadLocal(localLength, isByReference: false);
		}
	}

	private static void StoreOuterArrayLength(ILGeneratorWrapper generator, LocalBuilder localLength)
	{
		if (localLength.LocalType.IsArray)
		{
			generator.Emit(OpCodes.Stobj, typeof(int));
		}
		else
		{
			generator.StoreLocal(localLength);
		}
	}

	internal static void EmitArrayCopy(ILGeneratorWrapper generator, IStackObject sourceArray, IStackObject sourceOffset, IStackObject destinationArray, IStackObject destinationOffset)
	{
		IDataType stackType = sourceArray.GetStackType();
		IDataType stackType2 = destinationArray.GetStackType();
		if (stackType2.GetArrayRank() == 1 && stackType2.GetArrayRank() == stackType.GetArrayRank())
		{
			MethodInfo method = typeof(Array).GetMethod("Copy", BindingFlags.Static | BindingFlags.Public, null, new Type[5]
			{
				typeof(Array),
				typeof(int),
				typeof(Array),
				typeof(int),
				typeof(int)
			}, null);
			sourceArray.LoadOnStack(generator);
			sourceOffset.LoadOnStack(generator);
			destinationArray.LoadOnStack(generator);
			destinationOffset.LoadOnStack(generator);
			generator.EmitArrayLength(sourceArray, default);
			generator.EmitCall(method);
			return;
		}
		MethodInfo method2 = destinationArray.GetStackType().CompiledType.GetMethod("Set", BindingFlags.Instance | BindingFlags.Public);
		MethodInfo method3 = sourceArray.GetStackType().CompiledType.GetMethod("Get", BindingFlags.Instance | BindingFlags.Public);
		int arrayRank = stackType.GetArrayRank();
		Label[] array = new Label[arrayRank];
		Label[] array2 = new Label[arrayRank];
		LocalBuilder[] array3 = new LocalBuilder[arrayRank];
		for (int i = 0; i < arrayRank; i++)
		{
			ref Label reference = ref array[i];
			reference = generator.DefineLabel();
			ref Label reference2 = ref array2[i];
			reference2 = generator.DefineLabel();
			array3[i] = generator.DeclareLocal(typeof(int));
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.StoreLocal(array3[i]);
			generator.Emit(OpCodes.Br, array[i]);
			generator.MarkLabel(array2[i]);
		}
		destinationArray.LoadOnStack(generator);
		destinationOffset.LoadOnStack(generator);
		for (int j = 0; j < arrayRank; j++)
		{
			generator.LoadLocal(array3[j], isByReference: false);
			if (j == 0 && arrayRank == stackType2.GetArrayRank())
			{
				generator.Emit(OpCodes.Add);
			}
		}
		sourceArray.LoadOnStack(generator);
		for (int k = 0; k < arrayRank; k++)
		{
			generator.LoadLocal(array3[k], isByReference: false);
		}
		generator.EmitCall(method3);
		generator.EmitCall(method2);
		for (int num = arrayRank - 1; num >= 0; num--)
		{
			generator.LoadLocal(array3[num], isByReference: false);
			generator.Emit(OpCodes.Ldc_I4_1);
			generator.Emit(OpCodes.Add);
			generator.StoreLocal(array3[num]);
			generator.MarkLabel(array[num]);
			generator.LoadLocal(array3[num], isByReference: false);
			generator.EmitGetLength(sourceArray, num, checkForNull: false);
			generator.EmitTypedOp(OpCodes.Blt, array2[num], BuiltinDataType.Int32);
		}
	}
}
