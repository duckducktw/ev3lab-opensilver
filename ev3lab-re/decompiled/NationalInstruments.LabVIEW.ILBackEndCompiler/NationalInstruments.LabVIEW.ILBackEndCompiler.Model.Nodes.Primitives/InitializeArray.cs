using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class InitializeArray : Primitive
{
	public InitializeArray(Element parent, int id)
		: base(parent, id, "InitializeArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() >= 2);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = OutputTerminals.First();
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		if (terminal.IsOutputWired)
		{
			int arrayRank = terminal.TerminalType.GetArrayRank();
			if (arrayRank > 1 || InputTerminals.ElementAt(1).IsInputWired)
			{
				IStackObject stackObject = new ConstantStackObject(0);
				IStackObject[] array = new IStackObject[arrayRank];
				for (int i = 0; i < arrayRank; i++)
				{
					Terminal terminal2 = InputTerminals.ElementAt(i + 1);
					if (terminal2.IsInputWired)
					{
						array[i] = new LocalStackObject(BuiltinDataType.Int32);
						Label arg3 = generator.DefineLabel();
						Label arg4 = generator.DefineLabel();
						terminal2.LoadOnStack(generator);
						generator.Emit(OpCodes.Ldc_I4_0);
						if (arrayRank == 1)
						{
							generator.EmitTypedOp(OpCodes.Ble, arg, BuiltinDataType.Int32);
						}
						else
						{
							generator.EmitTypedOp(OpCodes.Blt_S, arg3, BuiltinDataType.Int32);
						}
						terminal2.LoadOnStack(generator);
						generator.Emit(OpCodes.Br_S, arg4);
						generator.MarkLabel(arg3);
						generator.Emit(OpCodes.Ldc_I4_0);
						generator.MarkLabel(arg4);
						array[i].StoreFromStack(generator);
					}
					else
					{
						array[i] = stackObject;
					}
				}
				generator.EmitAllocateArray(terminal, array);
				generator.EmitArrayLoopBegin(terminal.TerminalType, out var loopBeginLabels, out var loopEndLabels, out var loopCounts);
				Terminal terminal3 = InputTerminals.First();
				terminal.LoadOnStack(generator);
				for (int j = 0; j < arrayRank; j++)
				{
					loopCounts[j].LoadOnStack(generator);
				}
				terminal3.LoadOnStack(generator);
				generator.EmitArrayStore(terminal.TerminalType);
				generator.EmitArrayLoopEnd(terminal.TerminalType, array, loopBeginLabels, loopEndLabels, loopCounts);
				generator.Emit(OpCodes.Br_S, arg2);
			}
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldnull);
			terminal.StoreFromStack(generator);
			generator.MarkLabel(arg2);
		}
		Compiled = true;
	}
}
