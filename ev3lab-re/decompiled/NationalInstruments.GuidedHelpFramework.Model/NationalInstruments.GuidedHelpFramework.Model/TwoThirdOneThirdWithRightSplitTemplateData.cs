namespace NationalInstruments.GuidedHelpFramework.Model;

public class TwoThirdOneThirdWithRightSplitTemplateData : TemplateData
{
	public TwoThirdOneThirdWithRightSplitTemplateData()
	{
		UniqueID = "TwoThirdOneThirdWithRightSplit";
	}

	public override void InitializeParts()
	{
		InitializeParts(3);
	}
}
