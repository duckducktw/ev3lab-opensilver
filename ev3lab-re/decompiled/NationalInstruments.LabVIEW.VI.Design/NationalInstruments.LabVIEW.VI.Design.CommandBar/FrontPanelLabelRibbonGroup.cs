using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design.CommandBar;

public partial class FrontPanelLabelRibbonGroup : RibbonGroup
{
	private bool _inUpdate;

	private List<FrameworkElement> _oldSelection = new List<FrameworkElement>();



	public FrontPanelLabelRibbonGroup()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		((ToggleButton)_lockLabel).Checked += LockLabel_Checked;
		((ToggleButton)_lockLabel).Unchecked += LockLabel_Unchecked;
	}

	private FrontPanelModelElement GetLabel(FrontPanelModelElement fp)
	{
		FrontPanelModelElement result = null;
		if (fp.HasBuddy("Label"))
		{
			result = (FrontPanelModelElement)fp.GetBuddyElement("Label");
		}
		else if (fp.GetOwnerElement() != null)
		{
			result = fp;
		}
		return result;
	}

	private bool GetIsLocked(FrontPanelModelElement fp)
	{
		bool result = false;
		if (fp != null)
		{
			FrontPanelModelElement label = GetLabel(fp);
			if (label != null)
			{
				result = label.GetBuddyElementLocked();
			}
		}
		return result;
	}

	public void UpdateSelection(FrameworkElement[] selection)
	{
		bool flag = true;
		bool flag2 = false;
		if (_oldSelection.Count > 0)
		{
			foreach (FrameworkElement item in _oldSelection)
			{
				FrontPanelModelElement frontPanelModelElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item) as FrontPanelModelElement;
				if (frontPanelModelElement.HasBuddy("Label"))
				{
					FrontPanelModelElement label = GetLabel(frontPanelModelElement);
					XamlElement buddyProps = BuddyReferencePropertiesWrapper.GetBuddyProps(label);
					buddyProps.PropertyChanged -= OnPropertyChanged;
				}
			}
		}
		List<FrontPanelModelElement> models = new List<FrontPanelModelElement>();
		selection.ForEach((FrameworkElement f) =>
		{
			models.Add((FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)f));
		});
		foreach (FrontPanelModelElement item2 in models)
		{
			bool isLocked = GetIsLocked(item2);
			if (flag)
			{
				flag = false;
				flag2 = isLocked;
			}
			else if (flag2 != isLocked)
			{
				flag2 = false;
				break;
			}
			if (item2 != null && item2.HasBuddy("Label"))
			{
				FrontPanelModelElement label2 = GetLabel(item2);
				XamlElement buddyProps2 = BuddyReferencePropertiesWrapper.GetBuddyProps(label2);
				buddyProps2.PropertyChanged += OnPropertyChanged;
			}
		}
		SetCheckBox(flag2);
		if (models.Any((FrontPanelModelElement m) => ShowHideRibbonGroup.GetLabelParent(m) == null))
		{
			((Control)_lockLabel).IsEnabled = false;
		}
		else
		{
			((Control)_lockLabel).IsEnabled = true;
		}
	}

	private void SetCheckBox(bool locked)
	{
		_inUpdate = true;
		((ToggleButton)_lockLabel).IsChecked = locked;
		_inUpdate = false;
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "BuddyLocked")
		{
			XamlElement xamlElement = (XamlElement)sender;
			bool checkBox = (bool)xamlElement.GetValueProperty(new PropertyIdentifier("BuddyLocked"));
			SetCheckBox(checkBox);
		}
	}

	private void LockLabel_Checked(object sender, RoutedEventArgs e)
	{
		if (!_inUpdate)
		{
			FrontPanelHelpers.LockLabel.Execute(null, null);
		}
	}

	private void LockLabel_Unchecked(object sender, RoutedEventArgs e)
	{
		if (!_inUpdate)
		{
			FrontPanelHelpers.UnlockLabel.Execute(null, null);
		}
	}

}
