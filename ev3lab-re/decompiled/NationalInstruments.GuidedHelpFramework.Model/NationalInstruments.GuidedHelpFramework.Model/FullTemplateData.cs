namespace NationalInstruments.GuidedHelpFramework.Model;

public class FullTemplateData : TemplateData
{
	public FullTemplateData()
	{
		UniqueID = "Full";
	}

	public override void InitializeParts()
	{
		InitializeParts(1);
	}
}
