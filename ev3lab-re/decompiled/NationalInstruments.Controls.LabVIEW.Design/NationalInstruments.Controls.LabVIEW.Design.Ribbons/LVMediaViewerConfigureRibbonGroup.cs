using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class LVMediaViewerConfigureRibbonGroup : RibbonGroup
{
	private static readonly PropertyIdentifier _sourceIdentifier = new PropertyIdentifier("MediaSource");




	public LVMediaViewerConfigureRibbonGroup(IEnumerable<LVMediaViewer> mediaViewers)
	{
		InitializeComponent();
		IEnumerable<XamlElement> models = mediaViewers.Select((LVMediaViewer av) => (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)av));
		((FrameworkElement)_popup).DataContext = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_popup, models, _sourceIdentifier);
	}

	public void InitializeFromElements(IEnumerable<LVMediaViewer> mediaViewers)
	{
		IEnumerable<XamlElement> models = mediaViewers.Select((LVMediaViewer av) => (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)av));
		((FrameworkElement)_popup).DataContext = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_popup, models, _sourceIdentifier);
	}

	private void OnUriEditorLoaded(object sender, RoutedEventArgs e)
	{
		UIElement rootVisual = Application.Current.RootVisual;
		FrameworkElement val = (FrameworkElement)(object)((rootVisual is FrameworkElement) ? rootVisual : null);
		if (val != null)
		{
			Control val2 = (Control)((sender is Control) ? sender : null);
			((FrameworkElement)val2).Width = val.ActualWidth / 2.0;
		}
	}

}
