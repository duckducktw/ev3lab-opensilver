using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.Compiler;

public partial class AddTargetRibbonGroup : RibbonGroup
{
	private const string DefaultTargetModel = "Target";

	private int _defaultSelectionIndex = -1;

	public static readonly DependencyProperty ProjectProperty = DependencyProperty.Register("Project", typeof(Project), typeof(AddTargetRibbonGroup), (PropertyMetadata)null);

	private IList<ITargetModel> _factoryList;






	internal Project Project
	{
		get
		{
			return (Project)((DependencyObject)this).GetValue(ProjectProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ProjectProperty, (object)value);
		}
	}

	internal void AddNewTargetButtonHandler(object sender, RoutedEventArgs e)
	{
		int selectedIndex = ((Selector)_AddTargetModelComboBox).SelectedIndex;
		if (selectedIndex >= 0 && selectedIndex < _factoryList.Count)
		{
			Project.AddTargetModel(_factoryList[selectedIndex]);
		}
	}

	internal void DefaultCheckBoxClicked(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)_IsDefaultCheckBox).IsChecked.Value)
		{
			_defaultSelectionIndex = ((Selector)_AddTargetModelComboBox).SelectedIndex;
			_DefaultTarget.Text = _factoryList[_defaultSelectionIndex].UserFriendlyName;
			TargetManager.DefaultTargetModel = _factoryList[_defaultSelectionIndex].TargetModel;
		}
		else
		{
			_defaultSelectionIndex = -1;
			_DefaultTarget.Text = "Target";
			TargetManager.DefaultTargetModel = string.Empty;
		}
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs args)
	{
		((ToggleButton)_IsDefaultCheckBox).IsChecked = ((Selector)_AddTargetModelComboBox).SelectedIndex == _defaultSelectionIndex;
	}

	internal AddTargetRibbonGroup()
	{
		InitializeComponent();
		InitTargetComboBox();
	}

	internal void InitTargetComboBox()
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		_DefaultTarget.Text = "Target";
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_AddTargetModelComboBox).Items).Clear();
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite != null)
		{
			_factoryList = TargetManager.GetTargetModels(editSite.Host);
		}
		if (_factoryList != null)
		{
			string defaultTargetModel = TargetManager.DefaultTargetModel;
			int num = 0;
			foreach (ITargetModel factory in _factoryList)
			{
				RibbonComboBoxItem ribbonComboBoxItem = new RibbonComboBoxItem();
				((ContentControl)ribbonComboBoxItem).Content = factory.UserFriendlyName;
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)_AddTargetModelComboBox).Items).Add((object)ribbonComboBoxItem);
				if (defaultTargetModel == factory.TargetModel)
				{
					_defaultSelectionIndex = num;
					_DefaultTarget.Text = factory.UserFriendlyName;
				}
				num++;
			}
			if (_defaultSelectionIndex >= 0)
			{
				((Selector)_AddTargetModelComboBox).SelectedIndex = _defaultSelectionIndex;
			}
			else
			{
				((Selector)_AddTargetModelComboBox).SelectedIndex = 0;
			}
		}
		else
		{
			((Control)_AddTargetButton).IsEnabled = false;
		}
		((ToggleButton)_IsDefaultCheckBox).IsChecked = ((Selector)_AddTargetModelComboBox).SelectedIndex == _defaultSelectionIndex;
		Binding val = new Binding("ActiveProject");
		val.Source = ((DependencyObject)(object)this).GetDocumentManager();
		val.Mode = (BindingMode)1;
		((FrameworkElement)this).SetBinding(ProjectProperty, val);
	}

}
