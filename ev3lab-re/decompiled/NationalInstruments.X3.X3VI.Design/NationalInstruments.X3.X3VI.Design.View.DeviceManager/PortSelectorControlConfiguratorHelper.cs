using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.X3VI.Design.View.Block;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public class PortSelectorControlConfiguratorHelper : ConfiguratorHelper<BlockDefinition>
{
	private PortSelectorControl _portSelectorControl;

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public ModeSelectorModel ModeSelectorModel { get; set; }

	public PortSelectorControlConfiguratorHelper(PortSelectorControl portSelectorControl)
		: base((ICreatePopup<BlockDefinition>)portSelectorControl)
	{
		_portSelectorControl = portSelectorControl;
	}

	private ModeSelectorCategory GetModeSelectorCategory(string portID, bool isAutoIDConfigured)
	{
		string rootCategoryName = string.Empty;
		if (_portSelectorControl.ViewModel.PortConfigurator.GetPortClaim(portID) != null)
		{
			switch (PortClaimerModel.GetPorts(portID))
			{
			case "A":
			case "B":
			case "C":
			case "D":
				rootCategoryName = BlockVariant.HWPageManualOutput.ToString();
				break;
			default:
				rootCategoryName = BlockVariant.HWPageManualInput.ToString();
				break;
			}
		}
		ModeSelectorCategory modeSelectorCategory = ModeSelectorModel.ModeSelectorCategories.Where((ModeSelectorCategory t) => t.Name == rootCategoryName).FirstOrDefault();
		if (isAutoIDConfigured)
		{
			return modeSelectorCategory.Categories.Where((ModeSelectorCategory t) => t.Name == _portSelectorControl.ViewModel.NEWSelectedHardware.PolyGroupName).FirstOrDefault();
		}
		return modeSelectorCategory;
	}

	protected override PopupControlAndPlacementInfo<BlockDefinition> CreatePopupControlAndPlacementInfo(Point point)
	{
		ModeSelectorCategory modeSelectorCategory = GetModeSelectorCategory(_portSelectorControl.ViewModel.PortID, _portSelectorControl.ViewModel.IsAutoIDConfigured);
		if (modeSelectorCategory != null)
		{
			PopupControlAndPlacementInfo<BlockDefinition> popupControlAndPlacementInfo = new PopupControlAndPlacementInfo<BlockDefinition>();
			popupControlAndPlacementInfo.ThePopupControl = new PortSelectorPopupControl(_portSelectorControl, new ModePickerPopup(modeSelectorCategory, PopUpSide.Left, PopUpDirection.Up, hideArrows: true, _portSelectorControl.ViewModel.NEWSelectedHardware));
			Host.CompositionContainer.SatisfyImportsOnce(popupControlAndPlacementInfo.ThePopupControl);
			popupControlAndPlacementInfo.Placement = Placement.Custom;
			popupControlAndPlacementInfo.CustomTop = -32.0;
			popupControlAndPlacementInfo.CustomLeft = 63.0;
			return popupControlAndPlacementInfo;
		}
		return null;
	}
}
