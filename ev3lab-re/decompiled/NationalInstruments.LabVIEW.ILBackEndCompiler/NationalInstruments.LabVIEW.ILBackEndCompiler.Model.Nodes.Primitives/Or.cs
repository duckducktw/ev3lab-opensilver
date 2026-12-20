using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Or", Justification = "TODO")]
public class Or : Primitive
{
	public Or(Element parent, int id)
		: base(parent, id, "Or")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() <= 1);
		LogicException.Assert(ReturnTerminal != null);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		InputTerminals.ElementAt(1).LoadOnStack(generator);
		generator.Emit(OpCodes.Or);
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
