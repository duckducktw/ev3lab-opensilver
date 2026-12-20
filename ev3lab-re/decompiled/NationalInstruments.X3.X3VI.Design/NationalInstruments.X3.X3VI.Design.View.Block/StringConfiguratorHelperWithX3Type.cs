using System;
using System.Windows;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class StringConfiguratorHelperWithX3Type : ConfiguratorHelper<string>
{
	private IProvideX3TypeAtClick _provideX3TypeAtClick;

	private ICreateTerminalPopup<string> CanBeConfigured => (ICreateTerminalPopup<string>)_canBeConfigured;

	public StringConfiguratorHelperWithX3Type(ICreateTerminalPopup<string> canBeConfigured, IProvideX3TypeAtClick provideX3TypeAtClick)
		: base((ICreatePopup<string>)canBeConfigured)
	{
		if (provideX3TypeAtClick == null)
		{
			throw new ArgumentNullException("provideX3TypeAtClick");
		}
		_provideX3TypeAtClick = provideX3TypeAtClick;
	}

	protected override PopupControlAndPlacementInfo<string> CreatePopupControlAndPlacementInfo(Point point)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SingleTerminalPopupControlFactory exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)_canBeConfigured.ClickableUIElement).Host.GetExportedValue<SingleTerminalPopupControlFactory>();
		return exportedValue.CreatePopupControlAndPlacementInfo(CanBeConfigured, _provideX3TypeAtClick.GetX3TypeAtClick(), point);
	}
}
