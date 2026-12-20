using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class LVImageConfigureRibbonGroup : RibbonGroup
{
	private static readonly PropertyIdentifier _sourceIdentifier = new PropertyIdentifier("Source");

	private static readonly PropertyIdentifier _stretchIdentifier = new PropertyIdentifier("Stretch");

	private PropertyIdentifierDataModel _sourceDataModel;

	private PropertyIdentifierDataModel _stretchDataModel;





	public LVImageConfigureRibbonGroup(IEnumerable<LVImage> imageControls)
	{
		InitializeComponent();
		SetupStretchCombo();
		InitializeFromElements(imageControls);
	}

	public void InitializeFromElements(IEnumerable<LVImage> imageControls)
	{
		IEnumerable<XamlElement> enumerable = imageControls.Select((LVImage av) => (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)av));
		_sourceDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_popup, enumerable, _sourceIdentifier);
		_stretchDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(enumerable, _stretchIdentifier, OnStretchDataModelChanged);
		((Control)_value).IsEnabled = !enumerable.Any((XamlElement x) => x.Parent is DataTemplateProxy);
		CopyStretchDataModelToCombo();
	}

	private void OnStretchDataModelChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Value" || e.PropertyName == "IsMixed")
		{
			CopyStretchDataModelToCombo();
		}
	}

	private void CopyStretchDataModelToCombo()
	{
		if (_stretchDataModel.IsMixed)
		{
			((Selector)_stretchCombo).SelectedIndex = -1;
		}
		else
		{
			((Selector)_stretchCombo).SelectedItem = _stretchDataModel.Value;
		}
	}

	private void SetupStretchCombo()
	{
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_stretchCombo).Items).Add((object)(Stretch)1);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_stretchCombo).Items).Add((object)(Stretch)0);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_stretchCombo).Items).Add((object)(Stretch)2);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_stretchCombo).Items).Add((object)(Stretch)3);
	}

	private void OnStretchComboSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		IList addedItems = e.AddedItems;
		if (addedItems != null && ((Selector)_stretchCombo).SelectedIndex != -1)
		{
			Stretch val = (Stretch)e.AddedItems[0];
			if (val != (Stretch)_stretchDataModel.Value)
			{
				_stretchDataModel.Value = val;
			}
		}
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
