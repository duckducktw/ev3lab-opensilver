namespace NationalInstruments.GuidedHelpFramework.Model;

public class TwoThirdOneThirdColumnsTemplateData : TemplateData
{
	public TwoThirdOneThirdColumnsTemplateData()
	{
		UniqueID = "TwoThirdOneThirdColumns";
	}

	public override void InitializeParts()
	{
		InitializeParts(2);
	}
}
