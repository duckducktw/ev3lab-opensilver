using System.Collections.Generic;
using System.Windows;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class AllTerminalsConfiguratorHelper : ConfiguratorHelper<Dictionary<string, string>>
{
	private ICreateTerminalPopup<Dictionary<string, string>> CanBeConfigured => (ICreateTerminalPopup<Dictionary<string, string>>)_canBeConfigured;

	public AllTerminalsConfiguratorHelper(ICreateTerminalPopup<Dictionary<string, string>> canBeConfigured)
		: base((ICreatePopup<Dictionary<string, string>>)canBeConfigured)
	{
	}

	protected override PopupControlAndPlacementInfo<Dictionary<string, string>> CreatePopupControlAndPlacementInfo(Point point)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		MultipleTerminalPopupControlFactory exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)_canBeConfigured.ClickableUIElement).Host.GetExportedValue<MultipleTerminalPopupControlFactory>();
		return exportedValue.CreatePopupControlAndPlacementInfo(CanBeConfigured, X3Type.X3Unknown, point);
	}
}
