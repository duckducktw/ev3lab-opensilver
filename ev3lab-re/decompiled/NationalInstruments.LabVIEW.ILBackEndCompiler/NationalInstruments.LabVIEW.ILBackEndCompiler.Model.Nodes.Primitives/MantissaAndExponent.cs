using System.Linq;
using System.Reflection;
using NationalInstruments.LabVIEW.Math;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class MantissaAndExponent : Primitive
{
	public MantissaAndExponent(Element parent, int id)
		: base(parent, id, "MantissaAndExponent")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 2);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = OutputTerminals.ElementAt(1);
		Terminal terminal3 = OutputTerminals.ElementAt(0);
		IDataType terminalType = terminal.TerminalType;
		string name = ((terminalType == BuiltinDataType.Double) ? "FromDouble" : "FromSingle");
		MethodInfo method = typeof(MantissaExponent).GetMethod(name);
		terminal.LoadOnStack(generator);
		terminal3.OutputWire.LoadValueOrReference(generator, isByReference: true);
		generator.EmitCall(method);
		terminal2.StoreFromStack(generator);
		Compiled = true;
	}
}
