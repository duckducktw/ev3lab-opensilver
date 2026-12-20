using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class ListBoxConfigRibbonGroup : RibbonGroup
{
	private PropertyIdentifierDataModel _viewModel;



	public ListBoxConfigRibbonGroup()
	{
		InitializeComponent();
	}

	public void Initialize(IEnumerable<XamlElement> models)
	{
		_viewModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_selectedIndexBox, models, new PropertyIdentifier("SelectedIndex"));
	}

}
