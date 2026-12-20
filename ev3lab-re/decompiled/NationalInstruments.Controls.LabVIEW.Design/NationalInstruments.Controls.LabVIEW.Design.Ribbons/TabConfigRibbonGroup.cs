using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Restricted;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class TabConfigRibbonGroup : RibbonGroup
{
	private PropertyIdentifierDataModel _viewModel;



	public TabConfigRibbonGroup()
	{
		InitializeComponent();
		InitializeComboBox();
	}

	public void Initialize(IEnumerable<XamlElement> models)
	{
		_viewModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_tabStripPlacementCombo, models, new PropertyIdentifier("TabStripPlacement"));
	}

	public void InitializeComboBox()
	{
		if (((ItemsControl)_tabStripPlacementCombo).ItemsSource == null)
		{
			Dock[] values = EnumUtility.GetValues<Dock>();
			((ItemsControl)_tabStripPlacementCombo).ItemsSource = values;
		}
	}

}
