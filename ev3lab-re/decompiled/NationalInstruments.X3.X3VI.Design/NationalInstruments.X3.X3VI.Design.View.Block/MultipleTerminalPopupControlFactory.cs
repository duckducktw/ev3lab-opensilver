using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

[Export]
public class MultipleTerminalPopupControlFactory : PopupControlFactory<Dictionary<string, string>>
{
	protected override void SetCustomTopLeft(PopupControlAndPlacementInfo<Dictionary<string, string>> popupControlAndPlacementInfo)
	{
		popupControlAndPlacementInfo.CustomLeft = 30.0;
		popupControlAndPlacementInfo.CustomTop = 30.0;
	}

	protected override void CreateEnumSelectorIfPossible(Point point, ICreateTerminalPopup<Dictionary<string, string>> creator, PopupControlAndPlacementInfo<Dictionary<string, string>> popupControlAndPlacementInfo, X3Type x3Type, string definitionPath)
	{
	}
}
