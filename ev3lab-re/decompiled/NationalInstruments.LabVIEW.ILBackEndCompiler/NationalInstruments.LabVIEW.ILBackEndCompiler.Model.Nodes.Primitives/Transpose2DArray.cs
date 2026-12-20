using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Transpose2DArray : Primitive
{
	public Transpose2DArray(Element parent, int id)
		: base(parent, id, "Transpose2DArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = OutputTerminals.First();
		LocalStackObject[] array = new LocalStackObject[2]
		{
			new LocalStackObject(BuiltinDataType.Int32),
			new LocalStackObject(BuiltinDataType.Int32)
		};
		generator.EmitGetLength(terminal, 1, checkForNull: true);
		array[0].StoreFromStack(generator);
		array[0].LoadOnStack(generator);
		generator.EmitGetLength(terminal, 0, checkForNull: true);
		array[1].StoreFromStack(generator);
		array[1].LoadOnStack(generator);
		generator.EmitAllocateArray(terminal2, array);
		array[0].LoadOnStack(generator);
		array[1].LoadOnStack(generator);
		array[0].StoreFromStack(generator);
		array[1].StoreFromStack(generator);
		generator.EmitArrayLoopBegin(terminal.TerminalType, out var loopBeginLabels, out var loopEndLabels, out var loopCounts);
		terminal2.LoadOnStack(generator);
		loopCounts[1].LoadOnStack(generator);
		loopCounts[0].LoadOnStack(generator);
		generator.EmitArrayLoadAndIndex(terminal, loopCounts);
		generator.EmitArrayStore(terminal2.TerminalType);
		generator.EmitArrayLoopEnd(terminal.TerminalType, array, loopBeginLabels, loopEndLabels, loopCounts);
		Compiled = true;
	}
}
