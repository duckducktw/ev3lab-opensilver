namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public interface IHasErrorTerminals
{
	Terminal ErrorInputTerminal { get; }

	Terminal ErrorOutputTerminal { get; }
}
