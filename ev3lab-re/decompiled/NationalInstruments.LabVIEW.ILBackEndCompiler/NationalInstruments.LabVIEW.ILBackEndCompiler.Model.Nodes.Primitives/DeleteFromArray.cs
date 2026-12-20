using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class DeleteFromArray : Primitive
{
	public DeleteFromArray(Element parent, int id)
		: base(parent, id, "DeleteFromArray")
	{
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		Terminal terminal = InputTerminals.ElementAt(0);
		IDataType terminalType = terminal.TerminalType;
		int arrayRank = terminalType.GetArrayRank();
		LogicException.Assert(InputTerminals.Count() == 2 + terminalType.GetArrayRank());
		LogicException.Assert(OutputTerminals.Count() == 2);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = OutputTerminals.ElementAt(0);
		bool isOutputWired = terminal3.IsOutputWired;
		Terminal terminal4 = OutputTerminals.ElementAt(1);
		bool isOutputWired2 = terminal4.IsOutputWired;
		if (isOutputWired || isOutputWired2)
		{
			int num = 0;
			IStackObject stackObject = new LocalStackObject(BuiltinDataType.Int32);
			bool flag = false;
			IStackObject stackObject2 = new LocalStackObject(BuiltinDataType.Int32);
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			Label arg3 = generator.DefineLabel();
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			for (int i = 2; i < InputTerminals.Count(); i++)
			{
				if (InputTerminals.ElementAt(i).IsInputWired)
				{
					num = i - 2;
					InputTerminals.ElementAt(i).LoadOnStack(generator);
					stackObject.StoreFromStack(generator);
					flag = true;
					generator.EmitGetLength(terminal, num, checkForNull: false);
					stackObject2.StoreFromStack(generator);
					stackObject.LoadOnStack(generator);
					stackObject2.LoadOnStack(generator);
					generator.EmitTypedOp(OpCodes.Bge, arg3, stackObject2.GetStackType());
					break;
				}
			}
			IStackObject stackObject3;
			if (terminal2.IsInputWired)
			{
				stackObject3 = new LocalStackObject(terminal2.TerminalType);
				terminal2.LoadOnStack(generator);
				stackObject3.StoreFromStack(generator);
				if (flag)
				{
					Label arg4 = generator.DefineLabel();
					stackObject.LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4_0);
					generator.EmitTypedOp(OpCodes.Bge_S, arg4, stackObject.GetStackType());
					stackObject.LoadOnStack(generator);
					stackObject3.LoadOnStack(generator);
					generator.Emit(OpCodes.Add);
					stackObject3.StoreFromStack(generator);
					generator.Emit(OpCodes.Ldc_I4_0);
					stackObject.StoreFromStack(generator);
					generator.MarkLabel(arg4);
				}
				stackObject3.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.EmitTypedOp(OpCodes.Ble, arg3, stackObject3.GetStackType());
			}
			else
			{
				stackObject3 = new ConstantStackObject(1);
				if (flag)
				{
					stackObject.LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4_0);
					generator.EmitTypedOp(OpCodes.Blt, arg3, stackObject.GetStackType());
				}
			}
			if (!flag)
			{
				generator.EmitGetLength(terminal, num, checkForNull: false);
				generator.Emit(OpCodes.Dup);
				stackObject2.StoreFromStack(generator);
				stackObject3.LoadOnStack(generator);
				generator.Emit(OpCodes.Sub);
				stackObject.StoreFromStack(generator);
				stackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.Emit(OpCodes.Beq, arg3);
			}
			if (terminal2.IsInputWired)
			{
				Label arg5 = generator.DefineLabel();
				stackObject.LoadOnStack(generator);
				stackObject3.LoadOnStack(generator);
				generator.Emit(OpCodes.Add);
				stackObject2.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Ble_S, arg5, stackObject3.GetStackType());
				stackObject2.LoadOnStack(generator);
				stackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Sub);
				stackObject3.StoreFromStack(generator);
				generator.MarkLabel(arg5);
			}
			if (isOutputWired)
			{
				ConstantStackObject constantStackObject = new ConstantStackObject(0);
				for (int j = 0; j < arrayRank; j++)
				{
					generator.EmitGetLength(terminal, j, checkForNull: false);
					if (j == num)
					{
						stackObject3.LoadOnStack(generator);
						generator.Emit(OpCodes.Sub);
					}
				}
				if (terminal3.GetStackType().GetArrayRank() == 1)
				{
					generator.Emit(OpCodes.Newarr, terminal3.GetStackType().GetElementType().CompiledType);
				}
				else
				{
					ConstructorInfo arrayConstructor = generator.GetArrayConstructor(terminal3.GetStackType().CompiledType);
					generator.Emit(OpCodes.Newobj, arrayConstructor);
				}
				terminal3.StoreFromStack(generator);
				Label arg6 = default;
				IStackObject[] array = new IStackObject[arrayRank];
				bool[] array2 = new bool[arrayRank];
				List<IStackObject> list = new List<IStackObject>(arrayRank);
				IStackObject[] array3 = new IStackObject[arrayRank];
				bool[] array4 = new bool[arrayRank];
				if (flag)
				{
					arg6 = generator.DefineLabel();
					stackObject.LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4_0);
					generator.EmitTypedOp(OpCodes.Blt, arg6, stackObject.GetStackType());
				}
				for (int k = 0; k < arrayRank; k++)
				{
					array[k] = constantStackObject;
					array2[k] = true;
					array3[k] = constantStackObject;
					array4[k] = true;
					if (k == num)
					{
						list.Add(stackObject);
						continue;
					}
					LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
					generator.EmitGetLength(terminal, k, checkForNull: false);
					localStackObject.StoreFromStack(generator);
					list.Add(localStackObject);
				}
				ArrayIndex.CopyArraySlice(generator, terminal, array, array2, terminal3, array3, array4, list);
				if (flag)
				{
					List<IStackObject> list2 = new List<IStackObject>(arrayRank);
					Label arg7 = generator.DefineLabel();
					LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
					generator.MarkLabel(arg6);
					stackObject.LoadOnStack(generator);
					stackObject3.LoadOnStack(generator);
					generator.Emit(OpCodes.Add);
					localStackObject2.StoreFromStack(generator);
					localStackObject2.LoadOnStack(generator);
					stackObject2.LoadOnStack(generator);
					generator.EmitTypedOp(OpCodes.Bge, arg7, stackObject2.GetStackType());
					for (int l = 0; l < arrayRank; l++)
					{
						if (l == num)
						{
							array[l] = localStackObject2;
							array3[l] = stackObject;
							LocalStackObject localStackObject3 = new LocalStackObject(BuiltinDataType.Int32);
							stackObject2.LoadOnStack(generator);
							localStackObject2.LoadOnStack(generator);
							generator.Emit(OpCodes.Sub);
							localStackObject3.StoreFromStack(generator);
							list2.Add(localStackObject3);
						}
						else
						{
							array[l] = constantStackObject;
							array3[l] = constantStackObject;
							LocalStackObject localStackObject4 = new LocalStackObject(BuiltinDataType.Int32);
							generator.EmitGetLength(terminal, l, checkForNull: false);
							localStackObject4.StoreFromStack(generator);
							list2.Add(localStackObject4);
						}
						array2[l] = true;
						array4[l] = true;
					}
					ArrayIndex.CopyArraySlice(generator, terminal, array, array2, terminal3, array3, array4, list2);
					generator.MarkLabel(arg7);
				}
			}
			if (isOutputWired2)
			{
				IDataType stackType = terminal4.GetStackType();
				if (stackType.IsArray)
				{
					CopyDeletedArray(generator, terminal, terminal4, stackObject3, stackObject, num);
				}
				else
				{
					terminal.LoadOnStack(generator);
					stackObject.LoadOnStack(generator);
					generator.Emit(OpCodes.Ldelem, stackType.CompiledType);
					terminal4.StoreFromStack(generator);
				}
			}
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg3);
			if (isOutputWired)
			{
				generator.EmitArrayClone(terminal);
				terminal3.StoreFromStack(generator);
			}
			if (isOutputWired2)
			{
				generator.EmitLoadDefaultValue(terminal4.GetStackType());
				terminal4.StoreFromStack(generator);
			}
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			if (isOutputWired)
			{
				generator.Emit(OpCodes.Ldnull);
				terminal3.StoreFromStack(generator);
			}
			if (isOutputWired2)
			{
				generator.EmitLoadDefaultValue(terminal4.GetStackType());
				terminal4.StoreFromStack(generator);
			}
			generator.MarkLabel(arg2);
		}
		Compiled = true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void CopyDeletedArray(ILGeneratorWrapper generator, IStackObject arrayTerminal, IStackObject deletedPortion, IStackObject lengthTerminal, IStackObject deleteIndex, int deleteDim)
	{
		ConstantStackObject constantStackObject = new ConstantStackObject(0);
		IDataType stackType = arrayTerminal.GetStackType();
		int arrayRank = stackType.GetArrayRank();
		IDataType stackType2 = deletedPortion.GetStackType();
		int arrayRank2 = stackType2.GetArrayRank();
		Label arg = generator.DefineLabel();
		if (lengthTerminal is Terminal)
		{
			lengthTerminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
		}
		for (int i = 0; i < arrayRank; i++)
		{
			if (i != deleteDim)
			{
				generator.EmitGetLength(arrayTerminal, i, checkForNull: false);
			}
			else if (arrayRank2 == arrayRank)
			{
				lengthTerminal.LoadOnStack(generator);
			}
		}
		if (arrayRank2 == 1)
		{
			generator.Emit(OpCodes.Newarr, stackType2.GetElementType().CompiledType);
		}
		else
		{
			ConstructorInfo arrayConstructor = generator.GetArrayConstructor(stackType2.CompiledType);
			generator.Emit(OpCodes.Newobj, arrayConstructor);
		}
		deletedPortion.StoreFromStack(generator);
		IStackObject[] array = new IStackObject[arrayRank];
		bool[] array2 = new bool[arrayRank];
		List<IStackObject> list = new List<IStackObject>(arrayRank2);
		for (int j = 0; j < arrayRank; j++)
		{
			if (j == deleteDim)
			{
				array[j] = deleteIndex;
				array2[j] = arrayRank == stackType2.GetArrayRank();
				if (arrayRank2 == arrayRank)
				{
					list.Add(lengthTerminal);
				}
			}
			else
			{
				array[j] = constantStackObject;
				array2[j] = true;
				LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
				generator.EmitGetLength(arrayTerminal, j, checkForNull: false);
				localStackObject.StoreFromStack(generator);
				list.Add(localStackObject);
			}
		}
		IStackObject[] array3 = new IStackObject[arrayRank2];
		bool[] array4 = new bool[arrayRank2];
		for (int k = 0; k < arrayRank2; k++)
		{
			array3[k] = constantStackObject;
			array4[k] = true;
		}
		ArrayIndex.CopyArraySlice(generator, arrayTerminal, array, array2, deletedPortion, array3, array4, list);
		if (lengthTerminal is Terminal)
		{
			Label arg2 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldnull);
			deletedPortion.StoreFromStack(generator);
			generator.MarkLabel(arg2);
		}
	}
}
