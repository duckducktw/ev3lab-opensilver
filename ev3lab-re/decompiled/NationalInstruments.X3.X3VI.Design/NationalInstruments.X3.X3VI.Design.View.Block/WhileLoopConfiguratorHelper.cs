using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class WhileLoopConfiguratorHelper : ConfiguratorHelper<string>
{
	public WhileLoopConfiguratorHelper(ICreatePopup<string> _canBeConfigured)
		: base(_canBeConfigured)
	{
	}

	protected override PopupControlAndPlacementInfo<string> CreatePopupControlAndPlacementInfo(Point point)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		PopupControlAndPlacementInfo<string> popupControlAndPlacementInfo = new PopupControlAndPlacementInfo<string>();
		popupControlAndPlacementInfo.Placement = Placement.Custom;
		TerminalTextBox terminalTextBox = (TerminalTextBox)(popupControlAndPlacementInfo.ThePopupControl = new TerminalTextBox());
		terminalTextBox.SetInfoForTerminalPopupCore(point, _canBeConfigured);
		return popupControlAndPlacementInfo;
	}
}
