using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ArraySubset : Primitive
{
	public ArraySubset(Element parent, int id)
		: base(parent, id, "ArraySubset")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		Terminal terminal = InputTerminals.ElementAt(0);
		IDataType terminalType = terminal.TerminalType;
		int arrayRank = terminalType.GetArrayRank();
		LogicException.Assert(InputTerminals.Count() == 1 + 2 * arrayRank);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal2 = OutputTerminals.ElementAt(0);
		if (terminal2.IsOutputWired)
		{
			IStackObject stackObject = new ConstantStackObject(0);
			Label arg = generator.DefineLabel();
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			for (int i = 0; i < arrayRank; i++)
			{
				Terminal lengthTerminal = GetLengthTerminal(i);
				if (lengthTerminal.IsInputWired)
				{
					lengthTerminal.LoadOnStack(generator);
					generator.Emit(OpCodes.Ldc_I4_0);
					generator.EmitTypedOp(OpCodes.Ble, arg, lengthTerminal.GetStackType());
				}
			}
			IStackObject[] array = new IStackObject[arrayRank];
			for (int j = 0; j < arrayRank; j++)
			{
				Terminal indexTerminal = GetIndexTerminal(j);
				if (indexTerminal.InputWire == null)
				{
					array[j] = stackObject;
					continue;
				}
				indexTerminal.LoadOnStack(generator);
				generator.EmitGetLength(terminal, j, checkForNull: false);
				generator.EmitTypedOp(OpCodes.Bge, arg, indexTerminal.GetStackType());
				array[j] = new LocalStackObject(typeof(int), generator);
				indexTerminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				Label arg2 = generator.DefineLabel();
				generator.EmitTypedOp(OpCodes.Blt_S, arg2, indexTerminal.GetStackType());
				indexTerminal.LoadOnStack(generator);
				Label arg3 = generator.DefineLabel();
				generator.Emit(OpCodes.Br_S, arg3);
				generator.MarkLabel(arg2);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.MarkLabel(arg3);
				array[j].StoreFromStack(generator);
			}
			IStackObject stackObject2 = new LocalStackObject(typeof(int), generator);
			List<IStackObject> list = new List<IStackObject>(arrayRank);
			for (int k = 0; k < arrayRank; k++)
			{
				Terminal lengthTerminal2 = GetLengthTerminal(k);
				list.Add(new LocalStackObject(typeof(int), generator));
				if (lengthTerminal2.IsInputWired)
				{
					lengthTerminal2.LoadOnStack(generator);
					generator.EmitGetLength(terminal, k, checkForNull: false);
					array[k].LoadOnStack(generator);
					generator.Emit(OpCodes.Sub);
					stackObject2.StoreFromStack(generator);
					stackObject2.LoadOnStack(generator);
					Label arg4 = generator.DefineLabel();
					generator.EmitTypedOp(OpCodes.Blt_S, arg4, lengthTerminal2.GetStackType());
					stackObject2.LoadOnStack(generator);
					Label arg5 = generator.DefineLabel();
					generator.Emit(OpCodes.Br_S, arg5);
					generator.MarkLabel(arg4);
					lengthTerminal2.LoadOnStack(generator);
					generator.MarkLabel(arg5);
					list[k].StoreFromStack(generator);
					list[k].LoadOnStack(generator);
				}
				else
				{
					generator.EmitGetLength(terminal, k, checkForNull: false);
					array[k].LoadOnStack(generator);
					generator.Emit(OpCodes.Sub);
					list[k].StoreFromStack(generator);
					list[k].LoadOnStack(generator);
				}
			}
			if (terminalType.GetArrayRank() == 1)
			{
				generator.Emit(OpCodes.Newarr, terminalType.GetElementType().CompiledType);
			}
			else
			{
				ConstructorInfo arrayConstructor = generator.GetArrayConstructor(terminalType.CompiledType);
				generator.Emit(OpCodes.Newobj, arrayConstructor);
			}
			terminal2.StoreFromStack(generator);
			bool[] array2 = new bool[arrayRank];
			IStackObject[] array3 = new IStackObject[arrayRank];
			for (int l = 0; l < arrayRank; l++)
			{
				array2[l] = true;
				array3[l] = stackObject;
			}
			ArrayIndex.CopyArraySlice(generator, terminal, array, array2, null, terminal2, array3, array2, list);
			Label arg6 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg6);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldnull);
			terminal2.StoreFromStack(generator);
			generator.MarkLabel(arg6);
		}
		Compiled = true;
	}

	private Terminal GetIndexTerminal(int dimension)
	{
		return InputTerminals.ElementAt(1 + dimension * 2);
	}

	private Terminal GetLengthTerminal(int dimension)
	{
		return InputTerminals.ElementAt(1 + dimension * 2 + 1);
	}
}
