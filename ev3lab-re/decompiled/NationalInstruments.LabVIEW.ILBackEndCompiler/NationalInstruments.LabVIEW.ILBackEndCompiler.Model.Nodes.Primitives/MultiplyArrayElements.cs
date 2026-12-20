using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class MultiplyArrayElements : Primitive
{
	public MultiplyArrayElements(Element parent, int id)
		: base(parent, id, "MultiplyArrayElements")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		IDataType terminalType = InputTerminals.ElementAt(0).TerminalType;
		IDataType elementType = terminalType.GetElementType();
		LocalBuilder local = generator.DeclareLocal(elementType.CompiledType);
		Label arg = generator.DefineLabel();
		generator.LoadConstantOnTheStack(1, elementType);
		generator.StoreLocal(local);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		generator.Emit(OpCodes.Brfalse, arg);
		int arrayRank = terminalType.GetArrayRank();
		LocalStackObject[] array = new LocalStackObject[arrayRank];
		for (int i = 0; i < arrayRank; i++)
		{
			array[i] = new LocalStackObject(BuiltinDataType.Int32);
			generator.EmitGetLength(InputTerminals.ElementAt(0), i, checkForNull: false);
			array[i].StoreFromStack(generator);
		}
		generator.EmitArrayLoopBegin(terminalType, out var loopBeginLabels, out var loopEndLabels, out var loopCounts);
		generator.EmitArrayLoadAndIndex(InputTerminals.ElementAt(0), loopCounts);
		generator.LoadLocal(local, isByReference: false);
		generator.Emit(OpCodes.Mul);
		generator.StoreLocal(local);
		generator.EmitArrayLoopEnd(terminalType, array, loopBeginLabels, loopEndLabels, loopCounts);
		generator.MarkLabel(arg);
		generator.LoadLocal(local, isByReference: false);
		OutputTerminals.ElementAt(0).OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
