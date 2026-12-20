using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public partial class RingValuesDialog : BaseWindow, IRingValuesDialog
{
	private List<Grid> _itemGrids = new List<Grid>();

	private TextBlock _origTextBlock;

	private bool _inUpdate;

	private bool _adding;




	public ObservableCollection<RingValue> ItemsList { get; set; }

	public bool DialogOK { get; set; }

	public bool EditableValues { get; set; }

	internal bool ShowMessages { get; set; }

	internal RingValue OrigValue { get; set; }

	internal int OrigValueIndex { get; set; }

	public RingValuesDialog()
	{
		InitializeComponent();
		ItemsList = new ObservableCollection<RingValue>();
		((ItemsControl)_itemsListBox).ItemsSource = ItemsList;
		ItemsList.CollectionChanged += ItemsListCollectionChanged;
		if (ItemsList.Count > 0)
		{
			((Selector)_itemsListBox).SelectedIndex = 0;
		}
		OrigValueIndex = -1;
		OrigValue = new RingValue(string.Empty, string.Empty);
	}

	private void ItemsListCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems.Count > 0)
		{
			foreach (RingValue newItem in e.NewItems)
			{
				newItem.PropertyChanged += RingValueChanged;
			}
			return;
		}
		if (e.Action != NotifyCollectionChangedAction.Remove || e.OldItems.Count <= 0)
		{
			return;
		}
		foreach (RingValue oldItem in e.OldItems)
		{
			oldItem.PropertyChanged -= RingValueChanged;
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		((FrameworkElement)this).DataContext = this;
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)_itemsListBox).Items).Count > 0)
		{
			((Selector)_itemsListBox).SelectedIndex = 0;
		}
	}

	private void OKClick(object sender, RoutedEventArgs e)
	{
		HandleOK();
	}

	internal void HandleOK()
	{
		DialogOK = true;
		Close();
	}

	private void CancelClick(object sender, RoutedEventArgs e)
	{
		HandleCancel();
	}

	internal void HandleCancel()
	{
		DialogOK = false;
		Close();
	}

	private void AddClick(object sender, RoutedEventArgs e)
	{
		HandleAdd();
	}

	internal void HandleAdd()
	{
		_adding = true;
		string text = "RingItem";
		if (!EditableValues)
		{
			text = "EnumItem";
		}
		string text2 = text;
		bool flag = true;
		int num = 0;
		while (flag)
		{
			text2 = text + num;
			flag = false;
			foreach (RingValue items in ItemsList)
			{
				if (items.Name == text2 || items.Value == num.ToString(CultureInfo.CurrentCulture))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				num++;
			}
		}
		RingValue ringValue = new RingValue(text2, num.ToString(CultureInfo.CurrentCulture));
		ItemsList.Add(ringValue);
		((Selector)_itemsListBox).SelectedIndex = ItemsList.Count - 1;
		((UIElement)_itemsListBox).UpdateLayout();
		_itemsListBox.ScrollIntoView((object)ringValue);
	}

	private void RingValueChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_inUpdate)
		{
			RingValue ringValue = (RingValue)sender;
			ValidateValue((e.PropertyName == "Name") ? ringValue.Name : ringValue.Value);
		}
	}

	private void DelClick(object sender, RoutedEventArgs e)
	{
		HandleDelete();
	}

	internal void HandleDelete()
	{
		if (((Selector)_itemsListBox).SelectedIndex >= 0 && ((Selector)_itemsListBox).SelectedIndex < ItemsList.Count)
		{
			int selectedIndex = ((Selector)_itemsListBox).SelectedIndex;
			if (_itemGrids.Count > selectedIndex)
			{
				_itemGrids.RemoveAt(selectedIndex);
			}
			_ = ItemsList[selectedIndex];
			ItemsList.RemoveAt(selectedIndex);
			if (selectedIndex < ItemsList.Count)
			{
				((Selector)_itemsListBox).SelectedIndex = selectedIndex;
			}
			else if (ItemsList.Count > 0)
			{
				((Selector)_itemsListBox).SelectedIndex = ItemsList.Count - 1;
			}
		}
	}

	private void UpClick(object sender, RoutedEventArgs e)
	{
		HandleUp();
	}

	internal void HandleUp()
	{
		if (((Selector)_itemsListBox).SelectedIndex > 0 && ((Selector)_itemsListBox).SelectedIndex < ItemsList.Count)
		{
			int selectedIndex = ((Selector)_itemsListBox).SelectedIndex;
			RingValue item = ItemsList[selectedIndex];
			ItemsList.RemoveAt(selectedIndex);
			ItemsList.Insert(selectedIndex - 1, item);
			if (selectedIndex < _itemGrids.Count)
			{
				Grid item2 = _itemGrids[selectedIndex];
				_itemGrids.RemoveAt(selectedIndex);
				_itemGrids.Insert(selectedIndex - 1, item2);
			}
			((Selector)_itemsListBox).SelectedIndex = selectedIndex - 1;
		}
	}

	private void DnClick(object sender, RoutedEventArgs e)
	{
		HandleDown();
	}

	internal void HandleDown()
	{
		if (((Selector)_itemsListBox).SelectedIndex >= 0 && ((Selector)_itemsListBox).SelectedIndex < ItemsList.Count - 1)
		{
			int selectedIndex = ((Selector)_itemsListBox).SelectedIndex;
			RingValue item = ItemsList[selectedIndex];
			ItemsList.RemoveAt(selectedIndex);
			ItemsList.Insert(selectedIndex + 1, item);
			if (selectedIndex < _itemGrids.Count)
			{
				Grid item2 = _itemGrids[selectedIndex];
				_itemGrids.RemoveAt(selectedIndex);
				_itemGrids.Insert(selectedIndex + 1, item2);
			}
			((Selector)_itemsListBox).SelectedIndex = selectedIndex + 1;
		}
	}

	private void TextBlockClick(object sender, MouseButtonEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		TextBlock val = (TextBlock)((sender is TextBlock) ? sender : null);
		if (val == null)
		{
			return;
		}
		Grid val2 = (Grid)((FrameworkElement)val).Parent;
		foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)
		{
			FrameworkElement val3 = item;
			if (val3 is TextBox && Grid.GetColumn(val3) == Grid.GetColumn((FrameworkElement)(object)val) && (Grid.GetColumn(val3) == 0 || (Grid.GetColumn(val3) == 2 && EditableValues)))
			{
				((UIElement)val3).Opacity = 1.0;
				((UIElement)val3).IsHitTestVisible = true;
				SelectText((TextBox)(object)((val3 is TextBox) ? val3 : null));
			}
		}
		if (((Selector)_itemsListBox).SelectedIndex >= 0)
		{
			OrigValue.Name = ItemsList[((Selector)_itemsListBox).SelectedIndex].Name;
			OrigValue.Value = ItemsList[((Selector)_itemsListBox).SelectedIndex].Value;
			OrigValueIndex = ((Selector)_itemsListBox).SelectedIndex;
			_origTextBlock = val;
		}
	}

	private void SelectText(TextBox box)
	{
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			((UIElement)this).InvalidateArrange();
			if (box != null)
			{
				((Control)box).Focus();
				box.SelectAll();
			}
		}));
	}

	private void ItemGridLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		_itemGrids.Add((Grid)sender);
		if (_adding)
		{
			TextBlockClick(((PresentationFrameworkCollection<UIElement>)(object)((Panel)(Grid)sender).Children)[0], null);
			_adding = false;
		}
	}

	private void NewSelection(object sender, SelectionChangedEventArgs e)
	{
		HandleSelection();
	}

	internal void HandleSelection()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		foreach (Grid itemGrid in _itemGrids)
		{
			foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)itemGrid).Children)
			{
				FrameworkElement val = item;
				((UIElement)val).IsHitTestVisible = false;
				if (val is TextBox)
				{
					CommitTextChange((TextBox)(object)((val is TextBox) ? val : null));
				}
			}
		}
		if (((Selector)_itemsListBox).SelectedIndex < 0 || ((Selector)_itemsListBox).SelectedIndex >= _itemGrids.Count)
		{
			return;
		}
		Grid val2 = _itemGrids[((Selector)_itemsListBox).SelectedIndex];
		foreach (FrameworkElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)
		{
			FrameworkElement val3 = item2;
			if (val3 is TextBlock)
			{
				((UIElement)val3).IsHitTestVisible = true;
			}
		}
	}

	private void CommitTextChange(TextBox textBox)
	{
		((UIElement)textBox).Opacity = 0.0;
		((UIElement)textBox).IsHitTestVisible = false;
	}

	private void TextKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		TextBox textBox = (TextBox)sender;
		if ((int)e.Key == 3)
		{
			CommitTextChange(textBox);
			int selectedIndex = ((Selector)_itemsListBox).SelectedIndex;
			((Selector)_itemsListBox).SelectedIndex = -1;
			((Selector)_itemsListBox).SelectedIndex = selectedIndex;
		}
	}

	private void TextLostFocus(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TextBox textBox = (TextBox)sender;
		CommitTextChange(textBox);
	}

	private void ValidateValue(string value)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (RingValue items in ItemsList)
		{
			if ((string.CompareOrdinal(items.Value, value) == 0 || string.CompareOrdinal(items.Name, value) == 0) && flag)
			{
				if (ShowMessages)
				{
					NIMessageBox.Show("Duplicates not allowed");
				}
				_inUpdate = true;
				ItemsList[OrigValueIndex].Name = OrigValue.Name;
				ItemsList[OrigValueIndex].Value = OrigValue.Value;
				((Selector)_itemsListBox).SelectedIndex = OrigValueIndex;
				_inUpdate = false;
				TextBlockClick(_origTextBlock, null);
			}
			else if ((string.CompareOrdinal(items.Value, value) == 0 || string.CompareOrdinal(items.Name, value) == 0) && !flag)
			{
				flag = true;
			}
		}
	}

	[DebuggerNonUserCode]
	void IRingValuesDialog.ShowModal(DependencyObject P_0, DialogCloseHandler P_1, object P_2)
	{
		ShowModal(P_0, P_1, P_2);
	}
}
