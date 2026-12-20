using System;
using System.Linq;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class GetDateOrTimeString : Primitive
{
	public GetDateOrTimeString(Element parent, int id)
		: base(parent, id, "GetDateOrTimeString")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 2);
		throw new NotImplementedException("not implemented");
	}
}
