using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class RadioButtonConfigRibbonGroup : RibbonGroup
{
	private PropertyIdentifierDataModel _groupNameModel;

	private PropertyIdentifierDataModel _contentModel;




	public RadioButtonConfigRibbonGroup()
	{
		InitializeComponent();
	}

	public void Initialize(IEnumerable<XamlElement> models)
	{
		_groupNameModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_groupName, models, new PropertyIdentifier("GroupName"));
		_contentModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_contentTextBox, models, new PropertyIdentifier("Content"));
	}

}
