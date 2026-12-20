namespace NationalInstruments.GuidedHelpFramework.Model;

public class OneThirdTwoThirdWithRightSplitTemplateData : TemplateData
{
	public OneThirdTwoThirdWithRightSplitTemplateData()
	{
		UniqueID = "OneThirdTwoThirdWithRightSplit";
	}

	public override void InitializeParts()
	{
		InitializeParts(3);
	}
}
