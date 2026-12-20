using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.X3VI.Design.View.PluginWrapper;

public partial class PluginWrapperControl : UserControl, IToolChildWindowContent, IPartImportsSatisfiedNotification
{
	private ToolChildWindow _parentChildWindow;

	private string _uniqueID;

	private object _cancellationToken;





	[Import]
	public PluginManager PluginManager { get; set; }

	public ModalityState ModalityState => ModalityState.Modal;

	public PluginWrapperControl(string pluginUniqueID)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		_uniqueID = pluginUniqueID;
		InitializeComponent();
		((FrameworkElement)this).Loaded += PluginWrapperControl_Loaded;
	}

	private void PluginWrapperControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= PluginWrapperControl_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		toolChildWindow.Closed += (object sender, EventArgs e) =>
		{
			if (_cancellationToken != null)
			{
				PluginManager.CancelCreateInstancedPluginAsync(_cancellationToken);
			}
		};
	}

	public void OnImportsSatisfied()
	{
		_cancellationToken = new object();
		PluginManager.CreateInstancedPluginAsync(_uniqueID, ControlCreatedHandler, _cancellationToken);
	}

	private void ControlCreatedHandler(object sender, PluginComposedEventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		_cancellationToken = null;
		if (e.Error != null || e.Cancelled)
		{
			return;
		}
		Control control = (Control)e.InstancedPlugin;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)PluginGrid).Children).Clear();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)PluginGrid).Children).Add((UIElement)(object)control);
		_parentChildWindow.Title = e.UserVisibleName ?? string.Empty;
		((UIElement)_progressDialog).Visibility = (Visibility)1;
		if (control is IPluginChildWindowContent)
		{
			((IPluginChildWindowContent)control).CloseWindow += (object s, EventArgs args) =>
			{
				_parentChildWindow.Close();
			};
			_parentChildWindow.Closing += (object s, CancelEventArgs args) =>
			{
				((IPluginChildWindowContent)control).OnClosing(args);
			};
			((IPluginChildWindowContent)control).ShowCloseButton += (object s, ShowCloseButtonEventArgs args) =>
			{
				_parentChildWindow.HasCloseButton = args.ShowCloseButton;
			};
		}
		_parentChildWindow.ForceSizeChange();
	}

}
