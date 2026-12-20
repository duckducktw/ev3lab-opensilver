using System.Linq;
using System.Reflection;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsEmptyStringOrPath : Primitive
{
	public IsEmptyStringOrPath(Element parent, int id)
		: base(parent, id, "IsEmptyStringOrPath")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = OutputTerminals.First();
		if (terminal2.IsOutputWired)
		{
			MethodInfo method = typeof(string).GetMethod("IsNullOrEmpty");
			terminal.LoadOnStack(generator);
			generator.EmitCall(method);
			terminal2.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
