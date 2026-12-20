namespace NationalInstruments.GuidedHelpFramework.Model;

public class HalfRowsTemplateData : TemplateData
{
	public HalfRowsTemplateData()
	{
		UniqueID = "HalfRows";
	}

	public override void InitializeParts()
	{
		InitializeParts(2);
	}
}
