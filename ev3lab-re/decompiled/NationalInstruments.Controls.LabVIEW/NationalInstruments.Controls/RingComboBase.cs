using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_RingCombo", Type = typeof(ComboBox))]
public class RingComboBase<T> : LVSelector<T>
{
	private ComboBox _comboBox;

	private ObservableCollection<string> _comboBoxItems = new ObservableCollection<string>();

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are owned by the control.")]
	public override void OnApplyTemplate()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("PART_RingCombo");
		_comboBox = (ComboBox)(object)((templateChild is ComboBox) ? templateChild : null);
		if (_comboBox != null)
		{
			((ItemsControl)_comboBox).ItemsSource = _comboBoxItems;
			if (RingNames != null)
			{
				CreateMenuFromNames();
			}
			((Selector)_comboBox).SelectionChanged += ComboBoxSelectionChanged;
			if (_comboBoxItems != null && Index >= 0 && Index < _comboBoxItems.Count)
			{
				((Selector)_comboBox).SelectedIndex = Index;
			}
		}
	}

	private void ComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Index = ((Selector)_comboBox).SelectedIndex;
	}

	protected void CreateMenuFromNames()
	{
		_comboBoxItems.Clear();
		foreach (string ringName in RingNames)
		{
			_comboBoxItems.Add(ringName);
		}
	}

	public void UpdateMenu(RingDict dictionary)
	{
		List<string> list = new List<string>();
		if (dictionary != null)
		{
			foreach (string key in dictionary.Keys)
			{
				list.Add(key);
			}
		}
		RingNames = new ReadOnlyCollection<string>(list);
		Index = 0;
		CreateMenuFromNames();
	}

	protected override void OnIndexSet(int newIndex)
	{
		base.OnIndexSet(newIndex);
		if (_comboBox != null && _comboBoxItems != null && newIndex >= 0 && newIndex < _comboBoxItems.Count)
		{
			((Selector)_comboBox).SelectedIndex = newIndex;
		}
	}
}
