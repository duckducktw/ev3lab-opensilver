namespace NationalInstruments.SourceModel.Modeling;

public interface IWiringMetadata
{
	string ExportType { get; }

	int ComponentOrder { get; }
}
