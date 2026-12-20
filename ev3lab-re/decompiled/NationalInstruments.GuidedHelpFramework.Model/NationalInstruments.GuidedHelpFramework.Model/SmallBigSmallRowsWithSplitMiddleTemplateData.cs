namespace NationalInstruments.GuidedHelpFramework.Model;

public class SmallBigSmallRowsWithSplitMiddleTemplateData : TemplateData
{
	public SmallBigSmallRowsWithSplitMiddleTemplateData()
	{
		UniqueID = "SmallBigSmallRowsWithSplitMiddle";
	}

	public override void InitializeParts()
	{
		InitializeParts(4);
	}
}
