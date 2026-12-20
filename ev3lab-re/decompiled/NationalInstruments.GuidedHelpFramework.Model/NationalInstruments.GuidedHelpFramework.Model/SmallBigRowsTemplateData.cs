namespace NationalInstruments.GuidedHelpFramework.Model;

public class SmallBigRowsTemplateData : TemplateData
{
	public SmallBigRowsTemplateData()
	{
		UniqueID = "SmallBigRows";
	}

	public override void InitializeParts()
	{
		InitializeParts(2);
	}
}
