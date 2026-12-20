using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public sealed class SimplePlainDataTableControlType : SimpleControlType<SimplePlainDataTableControl>, ISimpleControlButtonSelectorsType
{
	public SimplePlainDataTableControlType()
	{
		Name = "Plain Data Table";
		SelectorImagePath = "Resources/simple-control-data-table.png";
	}
}
