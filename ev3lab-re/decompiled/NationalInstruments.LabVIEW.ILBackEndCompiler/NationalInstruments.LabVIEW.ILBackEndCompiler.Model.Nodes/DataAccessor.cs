using System.Linq;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class DataAccessor : Node
{
	public DataItem DataItem { get; set; }

	internal DataAccessor(Element parent, int id, string name, DataItem dataItem)
		: base(parent, id, name)
	{
		dataItem.VerifyArgumentIsNotNull("dataItem");
		DataItem = dataItem;
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		if (InputTerminals.Count() == 1)
		{
			Terminal terminal = InputTerminals.ElementAt(0);
			if (terminal.IsInputWired)
			{
				DataItem.Store(generator, terminal);
			}
		}
		if (ReturnTerminal != null && ReturnTerminal.IsOutputWired)
		{
			DataItem.Load(generator);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
