using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class CurveFitControlConfiguratorHelper : ConfiguratorHelper<string>
{
	private CurveFitControl _curveFitControl;

	public CurveFitControlConfiguratorHelper(CurveFitControl curveFitControl)
		: base((ICreatePopup<string>)curveFitControl)
	{
		_curveFitControl = curveFitControl;
	}

	protected override PopupControlAndPlacementInfo<string> CreatePopupControlAndPlacementInfo(Point point)
	{
		PopupControlAndPlacementInfo<string> popupControlAndPlacementInfo = new PopupControlAndPlacementInfo<string>();
		popupControlAndPlacementInfo.ThePopupControl = new CurveFitPopupControl(_curveFitControl);
		popupControlAndPlacementInfo.Placement = Placement.Custom;
		popupControlAndPlacementInfo.CustomTop = 16.0;
		popupControlAndPlacementInfo.CustomLeft = 1.0;
		return popupControlAndPlacementInfo;
	}
}
