namespace NationalInstruments.GuidedHelpFramework.Model;

public class HalfWithRightSplitTemplateData : TemplateData
{
	public HalfWithRightSplitTemplateData()
	{
		UniqueID = "HalfWithRightSplit";
	}

	public override void InitializeParts()
	{
		InitializeParts(3);
	}
}
