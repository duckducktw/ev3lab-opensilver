namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public interface IMediaSimpleData
{
	bool CreatedByMediaControl { get; }

	bool UserEditable { get; set; }

	void SetToCreatedByMediaControl();
}
