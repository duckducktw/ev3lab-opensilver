using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

[Export]
public class SingleTerminalPopupControlFactory : PopupControlFactory<string>
{
	protected override void SetCustomTopLeft(PopupControlAndPlacementInfo<string> popupControlAndPlacementInfo)
	{
		popupControlAndPlacementInfo.CustomLeft = -2.0;
		popupControlAndPlacementInfo.CustomTop = 3.0;
	}

	protected override void CreateEnumSelectorIfPossible(Point point, ICreateTerminalPopup<string> creator, PopupControlAndPlacementInfo<string> popupControlAndPlacementInfo, X3Type x3Type, string definitionPath)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		ValueDisplayDefinition definition = ValueDisplayDefinitionParser.ParseConfigurationDefinition(definitionPath);
		bool isArray = x3Type == X3Type.X3BooleanArray || x3Type == X3Type.X3NumericArray;
		TerminalEnumSelector terminalEnumSelector = new TerminalEnumSelector(definition, Host, isArray);
		terminalEnumSelector.SetInfoForPopup(point, creator);
		popupControlAndPlacementInfo.ThePopupControl = terminalEnumSelector;
		if (creator.BlockTerminalViewModel.Special)
		{
			terminalEnumSelector.HideHeader();
			popupControlAndPlacementInfo.CustomLeft += 0.0;
			popupControlAndPlacementInfo.CustomTop += -1.0;
			popupControlAndPlacementInfo.PopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight;
		}
		else
		{
			popupControlAndPlacementInfo.CustomLeft += 14.0;
			popupControlAndPlacementInfo.CustomTop += -3.0;
			popupControlAndPlacementInfo.PopupPositionAroundOrigin = PopupPositionAroundOrigin.BottomCenter;
		}
	}
}
