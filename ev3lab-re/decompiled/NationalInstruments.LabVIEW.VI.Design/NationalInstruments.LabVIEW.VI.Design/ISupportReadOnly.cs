namespace NationalInstruments.LabVIEW.VI.Design;

public interface ISupportReadOnly
{
	bool CanUpdateIsReadOnly { get; }

	bool IsReadOnly { get; set; }
}
