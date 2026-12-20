namespace NationalInstruments.GuidedHelpFramework.Model;

public class SmallBigSmallRowsTemplateData : TemplateData
{
	public SmallBigSmallRowsTemplateData()
	{
		UniqueID = "SmallBigSmallRows";
	}

	public override void InitializeParts()
	{
		InitializeParts(3);
	}
}
