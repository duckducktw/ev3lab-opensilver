using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ArraySize : Primitive
{
	public ArraySize(Element parent, int id)
		: base(parent, id, "ArraySize")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = OutputTerminals.ElementAt(0);
		if (terminal2.IsOutputWired)
		{
			IDataType terminalType = terminal.TerminalType;
			int arrayRank = terminalType.GetArrayRank();
			if (arrayRank == 1)
			{
				generator.EmitGetLength(terminal, 0, checkForNull: true);
				terminal2.StoreFromStack(generator);
			}
			else
			{
				generator.LoadConstantOnTheStack(arrayRank);
				generator.Emit(OpCodes.Newarr, typeof(int));
				terminal2.StoreFromStack(generator);
				Label arg = generator.DefineLabel();
				terminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Brfalse, arg);
				for (int i = 0; i < arrayRank; i++)
				{
					terminal2.LoadOnStack(generator);
					generator.LoadConstantOnTheStack(i);
					generator.EmitGetLength(terminal, i, checkForNull: false);
					generator.Emit(OpCodes.Stelem, typeof(int));
				}
				generator.MarkLabel(arg);
			}
		}
		Compiled = true;
	}
}
