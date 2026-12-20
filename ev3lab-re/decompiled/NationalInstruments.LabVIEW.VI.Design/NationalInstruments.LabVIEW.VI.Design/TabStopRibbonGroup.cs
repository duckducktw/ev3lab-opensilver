using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public sealed partial class TabStopRibbonGroup : RibbonGroup
{
	private static readonly PropertyIdentifier _isTabStopIdentifier = new PropertyIdentifier("IsTabStop");

	private static readonly PropertyIdentifier _tabIndexIdentifier = new PropertyIdentifier("TabIndex");

	private PropertyIdentifierDataModel _isTabStopDataModel;

	private PropertyIdentifierDataModel _tabIndexDataModel;




	public TabStopRibbonGroup()
	{
		InitializeComponent();
	}

	public void Initialize(IList<FrameworkElement> selectedElements)
	{
		IList<XamlElement> models = selectedElements.GetModelsForVisuals().OfType<XamlElement>().ToArray();
		_isTabStopDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_isTabStopCheckBox, models, _isTabStopIdentifier);
		_tabIndexDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_tabIndexTextBox, models, _tabIndexIdentifier);
	}

}
