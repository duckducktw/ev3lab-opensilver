using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "LowerCase", Justification = "TODO")]
public class ToLowerCase : Primitive
{
	public ToLowerCase(Element parent, int id)
		: base(parent, id, "ToLowerCase")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		if (ReturnTerminal.IsOutputWired)
		{
			MethodInfo method = typeof(string).GetMethod("ToLower", new Type[0]);
			InputTerminals.ElementAt(0).LoadOnStack(generator);
			generator.EmitCall(method);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
