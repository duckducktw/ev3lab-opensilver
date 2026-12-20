using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Select", Justification = "TODO")]
public class Select : Primitive
{
	public Select(Element parent, int id)
		: base(parent, id, "Select")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		InputTerminals.ElementAt(1).LoadOnStack(generator);
		generator.Emit(OpCodes.Brtrue_S, arg);
		InputTerminals.ElementAt(2).LoadOnStack(generator);
		generator.Emit(OpCodes.Br_S, arg2);
		generator.MarkLabel(arg);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		generator.MarkLabel(arg2);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
