using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public partial class ZoomRibbonGroup : RibbonGroup
{





	public ZoomRibbonGroup()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		foreach (object item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)
		{
			if (item is RibbonButton ribbonButton)
			{
				switch (((FrameworkElement)ribbonButton).Name)
				{
				case "_autoFitButton":
					ribbonButton.Command = DocumentCommands.AutoFitZoom;
					break;
				case "_zoom100Button":
					ribbonButton.Command = DocumentCommands.Zoom100Percent;
					break;
				case "_zoomInButton":
					ribbonButton.Command = DocumentCommands.ZoomIn;
					break;
				case "_zoomOutButton":
					ribbonButton.Command = DocumentCommands.ZoomOut;
					break;
				}
			}
		}
	}

}
