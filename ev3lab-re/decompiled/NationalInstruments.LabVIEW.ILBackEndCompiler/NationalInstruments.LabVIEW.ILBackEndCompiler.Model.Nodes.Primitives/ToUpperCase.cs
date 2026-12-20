using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "UpperCase", Justification = "TODO")]
public class ToUpperCase : Primitive
{
	public ToUpperCase(Element parent, int id)
		: base(parent, id, "ToUpperCase")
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
			MethodInfo method = typeof(string).GetMethod("ToUpper", new Type[0]);
			InputTerminals.ElementAt(0).LoadOnStack(generator);
			generator.EmitCall(method);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
