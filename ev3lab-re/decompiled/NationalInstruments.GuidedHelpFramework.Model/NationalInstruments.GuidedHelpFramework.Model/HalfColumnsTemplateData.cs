namespace NationalInstruments.GuidedHelpFramework.Model;

public class HalfColumnsTemplateData : TemplateData
{
	public HalfColumnsTemplateData()
	{
		UniqueID = "HalfColumns";
	}

	public override void InitializeParts()
	{
		InitializeParts(2);
	}
}
