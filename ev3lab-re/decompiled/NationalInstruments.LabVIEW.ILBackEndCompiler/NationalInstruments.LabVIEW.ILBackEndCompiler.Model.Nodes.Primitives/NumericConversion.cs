using System.Linq;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class NumericConversion : Primitive
{
	public NumericConversion(Element parent, int id)
		: base(parent, id, "Sign")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = InputTerminals.ElementAt(0);
		terminal.LoadOnStack(generator);
		if (terminal.TerminalType != ReturnTerminal.TerminalType)
		{
			generator.ConvertStackValue(terminal.TerminalType, ReturnTerminal.TerminalType);
		}
		else
		{
			generator.EnforceRangeIfFloatingPoint(terminal.TerminalType);
		}
		ReturnTerminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
