using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class AxisEditorControlConfiguratorHelper : ConfiguratorHelper<MiniAxisControlInfo>
{
	private AxisEditorControl _axisEditorControl;

	public AxisEditorControlConfiguratorHelper(AxisEditorControl axisEditorControl)
		: base((ICreatePopup<MiniAxisControlInfo>)axisEditorControl)
	{
		_axisEditorControl = axisEditorControl;
	}

	protected override PopupControlAndPlacementInfo<MiniAxisControlInfo> CreatePopupControlAndPlacementInfo(Point point)
	{
		PopupControlAndPlacementInfo<MiniAxisControlInfo> popupControlAndPlacementInfo = new PopupControlAndPlacementInfo<MiniAxisControlInfo>();
		popupControlAndPlacementInfo.ThePopupControl = new AxisEditorPopupControl(_axisEditorControl);
		popupControlAndPlacementInfo.Placement = Placement.Custom;
		popupControlAndPlacementInfo.CustomTop = -146.0;
		popupControlAndPlacementInfo.CustomLeft = -51.0;
		return popupControlAndPlacementInfo;
	}
}
