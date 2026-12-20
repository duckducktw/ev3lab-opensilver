using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Not", Justification = "TODO")]
public class Not : Primitive
{
	public Not(Element parent, int id)
		: base(parent, id, "Not")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() <= 1);
		LogicException.Assert(ReturnTerminal != null);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		IDataType terminalType = InputTerminals.First().TerminalType;
		if (terminalType == BuiltinDataType.Boolean)
		{
			generator.LoadConstantOnTheStack(false);
			generator.Emit(OpCodes.Ceq);
		}
		else
		{
			generator.Emit(OpCodes.Not);
		}
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
