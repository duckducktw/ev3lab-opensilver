namespace NationalInstruments.GuidedHelpFramework.Model;

public class OneThirdTwoThirdColumnsTemplateData : TemplateData
{
	public OneThirdTwoThirdColumnsTemplateData()
	{
		UniqueID = "OneThirdTwoThirdColumns";
	}

	public override void InitializeParts()
	{
		InitializeParts(2);
	}
}
