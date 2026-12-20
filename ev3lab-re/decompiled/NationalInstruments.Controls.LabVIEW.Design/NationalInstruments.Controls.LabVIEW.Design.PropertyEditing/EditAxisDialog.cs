using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class EditAxisDialog : BaseWindow
{
	private static readonly PropertyIdentifier _labelPropertyIdentifier = new PropertyIdentifier("Label");




	public bool DialogOK { get; set; }

	public EditAxisDialog(XamlElement axisModel)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		InitializeComponent();
		if (axisModel == null)
		{
			((FrameworkElement)this).Loaded += CancelButtonClick;
			return;
		}
		_axisOptions.SetAxis(axisModel);
		Title = axisModel.GetValueProperty(_labelPropertyIdentifier).ToString();
		((FrameworkElement)this).Width = 375.0;
		((FrameworkElement)this).Height = 300.0;
	}

	private void OKButtonClick(object sender, RoutedEventArgs e)
	{
		DialogOK = true;
		Close();
	}

	private void CancelButtonClick(object sender, RoutedEventArgs e)
	{
		DialogOK = false;
		Close();
	}

}
