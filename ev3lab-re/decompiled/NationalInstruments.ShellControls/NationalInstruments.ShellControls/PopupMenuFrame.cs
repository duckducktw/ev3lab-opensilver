using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.ShellControls;

public partial class PopupMenuFrame : Grid
{
	private IDisplayPopupWindow _rootPopup;



	public ItemCollection Items => _itemsRoot.Items;

	public bool IsOpen => _rootPopup != null;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<EventArgs> PopupFrameClosed;

	public PopupMenuFrame()
	{
		InitializeComponent();
	}

	public bool OpenPopup(UIElement relativeTo, Placement preferredPlacement)
	{
		if (UIHelpers.HasRootVisual)
		{
			_rootPopup = BaseWindow.GetDisplaysPopupWindow((DependencyObject)(object)UIHelpers.RootVisual);
		}
		if (_rootPopup != null)
		{
			_rootPopup.PopupClosed += HandleOverlayClosed;
			_rootPopup.OpenPopup((UIElement)(object)this, relativeTo, preferredPlacement);
		}
		return IsOpen;
	}

	private void HandleOverlayClosed(object sender, EventArgs e)
	{
		_rootPopup.PopupClosed -= HandleOverlayClosed;
		if (PopupFrameClosed != null)
		{
			PopupFrameClosed(this, EventArgs.Empty);
		}
		_rootPopup = null;
	}

	public bool ClosePopup()
	{
		if (_rootPopup != null)
		{
			_rootPopup.ClosePopup();
		}
		return IsOpen;
	}

}
