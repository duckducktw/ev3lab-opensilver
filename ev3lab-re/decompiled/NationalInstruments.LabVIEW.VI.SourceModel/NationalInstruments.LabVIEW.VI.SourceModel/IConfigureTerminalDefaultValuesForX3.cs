namespace NationalInstruments.LabVIEW.VI.SourceModel;

public interface IConfigureTerminalDefaultValuesForX3
{
	void SetDefaultsForUnconfiguredTerminals(ConfigurableMethodCall configurableMethodCall);

	void FixPastedBlocksWithFileNames(ConfigurableMethodCall configurableMethodCall);
}
