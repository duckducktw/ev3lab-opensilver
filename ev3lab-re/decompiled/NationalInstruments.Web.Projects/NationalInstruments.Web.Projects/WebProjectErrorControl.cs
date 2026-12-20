using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.Web.Projects;

public partial class WebProjectErrorControl : UserControl
{
	public static readonly DependencyProperty ViewDetailsProperty = DependencyProperty.Register("ViewDetails", typeof(bool), typeof(WebProjectErrorControl), new PropertyMetadata((object)false));



	public bool ViewDetails
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ViewDetailsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ViewDetailsProperty, (object)value);
		}
	}

	public WebProjectErrorControl()
	{
		InitializeComponent();
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
	}

	private void OnViewDetails(object sender, RoutedEventArgs e)
	{
		ViewDetails = !ViewDetails;
	}

	[DebuggerNonUserCode]
	static WebProjectErrorControl()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
	}
}
