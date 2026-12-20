using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.DataLogExperiment.DataServices;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class PlotStyleEditorControlConfiguratorHelper : ConfiguratorHelper<DatalogPlotStyle>
{
	private PlotStyleEditorControl _plotStyleEditorControl;

	public PlotStyleEditorControlConfiguratorHelper(PlotStyleEditorControl plotStyleEditorControl)
		: base((ICreatePopup<DatalogPlotStyle>)plotStyleEditorControl)
	{
		_plotStyleEditorControl = plotStyleEditorControl;
	}

	protected override PopupControlAndPlacementInfo<DatalogPlotStyle> CreatePopupControlAndPlacementInfo(Point point)
	{
		PopupControlAndPlacementInfo<DatalogPlotStyle> popupControlAndPlacementInfo = new PopupControlAndPlacementInfo<DatalogPlotStyle>();
		popupControlAndPlacementInfo.ThePopupControl = new PlotStyleEditorPopupControl(_plotStyleEditorControl);
		popupControlAndPlacementInfo.Placement = Placement.Custom;
		popupControlAndPlacementInfo.CustomTop = -250.0;
		popupControlAndPlacementInfo.CustomLeft = -73.0;
		return popupControlAndPlacementInfo;
	}
}
