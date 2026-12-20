using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalBooleanArray : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>, IPopupControlInitializer
{
	public const string Identifier = "BooleanArray";

	public const double CustomLeftOffset = 15.0;

	public const double CustomTopOffset = -3.0;

	public const PopupPositionAroundOrigin CustomPopupPositionAroundOrigin = PopupPositionAroundOrigin.BottomCenter;

	public const double SpecialCustomLeftOffset = 0.0;

	public const double SpecialCustomTopOffset = -1.0;

	public const PopupPositionAroundOrigin SpecialCustomPopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight;

	public const bool DefaultBooleanValue = false;

	public const string ControlValueName = "ControlValue";

	private ListBox _listBox;

	private string _controlValue;

	private BlockTerminalViewModel _blockTerminalViewModel;




	public ObservableCollection<BooleanArrayElementViewModel> ViewModel { get; private set; }

	public IDataType DataType { get; private set; }

	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (!(value == _controlValue))
			{
				_controlValue = value;
				UpdateVisual();
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public BlockTerminalViewModel BlockTerminalViewModel => _blockTerminalViewModel;

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalBooleanArray()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		InitializeComponent();
		_listBox = VisualTreeWalker.FindVisualChild<ListBox>((DependencyObject)(object)Adorner.BodyContent);
		ViewModel = new ObservableCollection<BooleanArrayElementViewModel>();
		((FrameworkElement)Adorner).DataContext = this;
		((FrameworkElement)_listBox).Loaded += TerminalBooleanArray_Loaded;
		((UIElement)this).MouseEnter += TerminalBooleanArray_MouseEnter;
	}

	private void TerminalBooleanArray_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	public void Initialize(object initalizeObject)
	{
		Adorner.HideHeader = (bool)initalizeObject;
	}

	private void TerminalBooleanArray_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((FrameworkElement)_listBox).Loaded -= TerminalBooleanArray_Loaded;
		UpdateVisual();
	}

	private void UpdateVisual()
	{
		if (DataType == null)
		{
			return;
		}
		if (ViewModel.Count == 0 || !ViewModel.Last().IsAddButton)
		{
			ViewModel.Add(new BooleanArrayElementViewModel(isAddButton: true));
		}
		Array array = (Array)X3Serialization.NullSafeParse(ControlValue, DataType);
		if (array == null)
		{
			return;
		}
		if (array.Length + 1 > ViewModel.Count)
		{
			while (array.Length + 1 != ViewModel.Count)
			{
				BooleanArrayElementViewModel item = new BooleanArrayElementViewModel();
				ViewModel.Insert(ViewModel.Count - 1, item);
			}
		}
		else if (array.Length + 1 < ViewModel.Count)
		{
			while (array.Length + 1 != ViewModel.Count)
			{
				ViewModel.RemoveAt(ViewModel.Count - 1);
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			DependencyObject val = ((ItemsControl)_listBox).ItemContainerGenerator.ContainerFromIndex(i);
			ComboBox val2 = null;
			if (val != null)
			{
				val2 = VisualTreeWalker.FindVisualChild<ComboBox>(val);
			}
			if (array.GetValue(i) is bool)
			{
				bool flag = (bool)array.GetValue(i);
				if (val2 != null)
				{
					((Selector)val2).SelectedIndex = ((!flag) ? 1 : 0);
				}
				ViewModel[i].Value = flag;
				ViewModel[i].Index = i;
			}
			else
			{
				if (val2 != null)
				{
					((Selector)val2).SelectedIndex = 1;
				}
				ViewModel[i].Value = false;
				ViewModel[i].Index = i;
			}
		}
	}

	private void UpdateControlValueForArray()
	{
		string userValueString = ConfiguredValueUtilities.CreateUserValueArrayStringFromUserValueElements((from a in ViewModel
			where !a.IsAddButton
			select a.Value.ToString()).ToList());
		if (ConfiguredValueUtilities.TryParseUserValueString(userValueString, DataType, out var value))
		{
			ControlValue = X3Serialization.Serialize(value);
		}
	}

	private void AddArrayElement_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.Insert(ViewModel.Count - 1, new BooleanArrayElementViewModel(value: false, ViewModel.Count - 2));
		UpdateControlValueForArray();
	}

	private void ValueComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ComboBox val = (ComboBox)sender;
		BooleanArrayElementViewModel booleanArrayElementViewModel = (BooleanArrayElementViewModel)((FrameworkElement)val).DataContext;
		if (((Selector)val).SelectedItem != null)
		{
			string value = (string)((FrameworkElement)(ComboBoxItem)((Selector)val).SelectedItem).Tag;
			booleanArrayElementViewModel.Value = bool.Parse(value);
			UpdateControlValueForArray();
		}
	}

	private void DeleteArrayElement_Click(object sender, RoutedEventArgs e)
	{
		BooleanArrayElementViewModel item = (BooleanArrayElementViewModel)((FrameworkElement)(ImageButton)sender).DataContext;
		ViewModel.Remove(item);
		for (int i = 0; i < ViewModel.Count - 1; i++)
		{
			ViewModel[i].Index = i;
		}
		UpdateControlValueForArray();
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		_blockTerminalViewModel = creator.BlockTerminalViewModel;
		DataType = creator.BlockTerminalViewModel.DataType;
		UpdateVisual();
	}

}
