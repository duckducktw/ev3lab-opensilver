using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.ViewModel;
using NationalInstruments.X3.X3VI.Design.ViewModel.DeviceManager;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public partial class PortViewChildWindow : UserControl, IToolChildWindowContent
{
	private ToolChildWindow _parentChildWindow;












	public MEFPerformanceCache MEFPerformanceCache { get; set; }

	public DeviceViewModel DeviceViewModel { get; set; }

	public MultiProjectSupport MultiProjectSupport { get; set; }

	public CurrentProjectSupport CurrentProjectSupport { get; set; }

	public ModalityState ModalityState => ModalityState.Modal;

	private void InitializeFromMEFPerformanceCache(MEFPerformanceCache mefPerformanceCache)
	{
		MEFPerformanceCache = mefPerformanceCache;
		DeviceViewModel = MEFPerformanceCache.DeviceViewModel;
		MultiProjectSupport = MEFPerformanceCache.MultiProjectSupport;
		CurrentProjectSupport = MEFPerformanceCache.CurrentProjectSupport;
	}

	public void SetupContent(ToolChildWindow childWindow)
	{
		_parentChildWindow = childWindow;
		_parentChildWindow.Title = NationalInstruments.X3.Localization.DeviceManager.TooltipPortView;
	}

	public PortViewChildWindow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += PortViewChildWindow_Loaded;
	}

	private void PortViewChildWindow_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= PortViewChildWindow_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			MEFPerformanceCache exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.GetExportedValue<MEFPerformanceCache>();
			InitializeFromMEFPerformanceCache(exportedValue);
			((FrameworkElement)this).DataContext = DeviceViewModel;
			PortAControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "1.A", MEFPerformanceCache);
			PortBControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "1.B", MEFPerformanceCache);
			PortCControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "1.C", MEFPerformanceCache);
			PortDControl.ViewModel = new PortSelectorViewModel(PortDirection.Output, "1.D", MEFPerformanceCache);
			Port1Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "1.1", MEFPerformanceCache);
			Port2Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "1.2", MEFPerformanceCache);
			Port3Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "1.3", MEFPerformanceCache);
			Port4Control.ViewModel = new PortSelectorViewModel(PortDirection.Input, "1.4", MEFPerformanceCache);
			PortAControl.RefreshView();
			PortBControl.RefreshView();
			PortCControl.RefreshView();
			PortDControl.RefreshView();
			Port1Control.RefreshView();
			Port2Control.RefreshView();
			Port3Control.RefreshView();
			Port4Control.RefreshView();
		}
	}

}
