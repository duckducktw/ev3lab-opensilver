namespace NationalInstruments.GuidedHelpFramework.Model;

public class BigSmallRowsTemplateData : TemplateData
{
	public BigSmallRowsTemplateData()
	{
		UniqueID = "BigSmallRows";
	}

	public override void InitializeParts()
	{
		InitializeParts(2);
	}
}
