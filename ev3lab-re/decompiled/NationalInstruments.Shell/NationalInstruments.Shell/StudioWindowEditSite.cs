using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandDock;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class StudioWindowEditSite : DocumentEditSite
{
	private readonly DocumentEditor _owningEditor;

	private DefaultHelpProvider _defaultHelpProvider;

	internal StudioWindow Owner { get; set; }

	public override ICompositionHost Host => Owner.Host;

	public override IUserInterface UserInterface => Host.CompositionContainer.GetExportedValue<IUserInterface>();

	public override DependencyObject DocumentEditor
	{
		get
		{
			if (_owningEditor != null)
			{
				return (DependencyObject)(object)_owningEditor;
			}
			return (DependencyObject)(object)Owner.ActiveEditor;
		}
	}

	public override DocumentEditControl EditControl => ((DocumentEditor)(object)DocumentEditor).ActiveItem.EditControl;

	public override IEnumerable<IDocumentEditControlInfo> ActiveEditors
	{
		get
		{
			if (Owner != null && Owner.ActiveEditor != null)
			{
				return Owner.ActiveEditor.EditorInfos;
			}
			return null;
		}
	}

	public override IProvideHelp HelpProvider
	{
		get
		{
			IProvideHelp exportedValueOrDefault = Host.CompositionContainer.GetExportedValueOrDefault<IProvideHelp>();
			if (exportedValueOrDefault == null)
			{
				if (_defaultHelpProvider == null)
				{
					_defaultHelpProvider = new DefaultHelpProvider();
				}
				return _defaultHelpProvider;
			}
			return exportedValueOrDefault;
		}
	}

	public override event EventHandler<EventArgs> PopupClosed;

	internal StudioWindowEditSite(DocumentEditor documentEditor, StudioWindow owner)
	{
		Owner = owner;
		_owningEditor = documentEditor;
	}

	public override void SwitchToEditor(Type editorType)
	{
		Owner.ActiveEditor?.SwitchToEditor(editorType);
	}

	public override void OpenPopup(UIElement popup, UIElement relativeTo, Placement preferredPlacement)
	{
		PopupOverlay popupOverlay = ShowPopup(popup, relativeTo, preferredPlacement);
		popupOverlay.PopupClosed += OverlayPopupClosed;
	}

	private void OverlayPopupClosed(object sender, EventArgs e)
	{
		if (PopupClosed != null)
		{
			PopupClosed(this, EventArgs.Empty);
		}
	}

	public override void ClosePopup()
	{
		Owner.ClosePopup();
	}

	public override PopupOverlay ShowPopup(UIElement popup, UIElement relativeTo, Placement preferredPlacement)
	{
		return Owner.ShowPopup(popup, relativeTo, preferredPlacement);
	}

	public override Control ShowToolWindow(Guid toolWindowID, bool activate)
	{
		return Owner.ShowToolWindow(toolWindowID, activate);
	}

	public override void RefreshToolWindowRibbonContextGroup()
	{
		Owner.UpdateToolWindowRibbonGroup();
	}

	public override void OverlayWindowContent(FrameworkElement overlay)
	{
		Owner.OverlayWindowContent(overlay);
	}

	public override void CloseWindowContentOverlay()
	{
		Owner.CloseWindowContentOverlay();
	}

	public override IDisposable SetBusy()
	{
		return Owner.SetBusy();
	}

	public override void ShowModalWindow(BaseWindow content)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)Owner);
		Grid val = (Grid)(object)((parent is Grid) ? parent : null);
		if (val != null)
		{
			Divelements.SandDock.Window window = new Divelements.SandDock.Window(content.Title, (UIElement)(object)content);
			if (!double.IsNaN(((FrameworkElement)content).Width) || !double.IsNaN(((FrameworkElement)content).Height))
			{
				window.ResizeMode = Divelements.SandDock.ResizeMode.NoResize;
			}
			else
			{
				window.ResizeMode = Divelements.SandDock.ResizeMode.CanResize;
			}
			((FrameworkElement)window).Height = content.InitialHeight;
			((FrameworkElement)window).Width = content.InitialWidth;
			((FrameworkElement)window).MaxHeight = Math.Max(((FrameworkElement)val).ActualHeight - 60.0, 100.0);
			((FrameworkElement)window).MaxWidth = Math.Max(((FrameworkElement)val).ActualWidth - 60.0, 100.0);
			window.InitialPosition = InitialWindowPosition.CenterCanvas;
			window.Closed += ModalWindowClosed;
			window.Closing += ModalWindowClosing;
			((FrameworkElement)window).SizeChanged += ModalWindowSizeChanged;
			Owner.OnModalWindowOpened();
			window.ShowModal();
		}
	}

	private void ModalWindowClosing(object sender, Divelements.SandDock.CancelEventArgs e)
	{
		Divelements.SandDock.Window window = (Divelements.SandDock.Window)sender;
		System.ComponentModel.CancelEventArgs e2 = new System.ComponentModel.CancelEventArgs();
		((BaseWindow)((ContentControl)window).Content).WindowClosing(e2);
		e.Cancel = e2.Cancel;
	}

	private void ModalWindowClosed(object sender, EventArgs e)
	{
		Divelements.SandDock.Window window = (Divelements.SandDock.Window)sender;
		((BaseWindow)((ContentControl)window).Content).Closed();
		((ContentControl)window).Content = null;
		window.Closing -= ModalWindowClosing;
		window.Closed -= ModalWindowClosed;
		Owner.TakeFocus();
		Owner.OnModalWindowClosed();
	}

	private void ModalWindowSizeChanged(object sender, SizeChangedEventArgs sizeChangedArgs)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (sender is Divelements.SandDock.Window window)
		{
			((FrameworkElement)window).Height = double.NaN;
			((FrameworkElement)window).Width = double.NaN;
			((FrameworkElement)window).SizeChanged -= ModalWindowSizeChanged;
		}
	}

	public override void CloseModalWindow(BaseWindow who)
	{
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)who);
		Divelements.SandDock.Window window = parent as Divelements.SandDock.Window;
		while (window == null && parent != null)
		{
			parent = VisualTreeWalker.GetParent(parent);
			window = parent as Divelements.SandDock.Window;
		}
		window?.Close();
	}
}
