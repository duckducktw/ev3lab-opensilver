using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalNumericArray : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>, IPopupControlInitializer
{
	public const string Identifier = "NumericArray";

	public const double CustomLeftOffset = 15.0;

	public const double CustomTopOffset = -3.0;

	public const PopupPositionAroundOrigin CustomPopupPositionAroundOrigin = PopupPositionAroundOrigin.BottomCenter;

	public const double SpecialCustomLeftOffset = 0.0;

	public const double SpecialCustomTopOffset = -1.0;

	public const PopupPositionAroundOrigin SpecialCustomPopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight;

	public const string DefaultNumericValue = "0";

	public const string ControlValueName = "ControlValue";

	private string _controlValue;

	private BlockTerminalViewModel _blockTerminalViewModel;




	public ObservableCollection<NumericArrayElementViewModel> ViewModel { get; private set; }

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

	public TerminalNumericArray()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		InitializeComponent();
		ViewModel = new ObservableCollection<NumericArrayElementViewModel>();
		((FrameworkElement)Adorner).DataContext = this;
		((UIElement)this).MouseEnter += TerminalNumericArray_MouseEnter;
	}

	private void TerminalNumericArray_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	public void Initialize(object initalizeObject)
	{
		Adorner.HideHeader = (bool)initalizeObject;
	}

	private void UpdateVisual()
	{
		if (DataType == null)
		{
			return;
		}
		if (ViewModel.Count == 0 || !ViewModel.Last().IsAddButton)
		{
			ViewModel.Add(new NumericArrayElementViewModel(isAddButton: true));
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
				NumericArrayElementViewModel item = new NumericArrayElementViewModel();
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
			string userValueString = ConfiguredValueUtilities.GetUserValueString(array.GetValue(i));
			ViewModel[i].Value = userValueString;
			ViewModel[i].Index = i;
		}
	}

	private void UpdateControlValueForArray()
	{
		string userValueString = ConfiguredValueUtilities.CreateUserValueArrayStringFromUserValueElements((from a in ViewModel
			where !a.IsAddButton
			select a.Value).ToList());
		if (ConfiguredValueUtilities.TryParseUserValueString(userValueString, DataType, out var value))
		{
			ControlValue = X3Serialization.Serialize(value);
		}
	}

	private void AddArrayElement_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.Insert(ViewModel.Count - 1, new NumericArrayElementViewModel("0", ViewModel.Count - 2));
		UpdateControlValueForArray();
	}

	private void ValueTextBlock_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBoxValidationTooltip textBoxValidationTooltip = (TextBoxValidationTooltip)sender;
		string text = ((TextBox)textBoxValidationTooltip).Text;
		string serializedValueStringFromUserValueString = ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(text, BuiltinDataType.Double);
		if (!TerminalTextboxValidationHelper.ValidateText(textBoxValidationTooltip, BlockTerminalViewModel, text, serializedValueStringFromUserValueString, BuiltinDataType.Double))
		{
			NumericArrayElementViewModel viewModelToReplace = (NumericArrayElementViewModel)((FrameworkElement)textBoxValidationTooltip).DataContext;
			UpdateControlValueForArraySpecialReplace(viewModelToReplace, ((TextBox)textBoxValidationTooltip).Text);
		}
	}

	private void UpdateControlValueForArraySpecialReplace(NumericArrayElementViewModel viewModelToReplace, string newValue)
	{
		string userValueString = ConfiguredValueUtilities.CreateUserValueArrayStringFromUserValueElements(from a in ViewModel
			where !a.IsAddButton
			select (a == viewModelToReplace) ? newValue : a.Value);
		if (ConfiguredValueUtilities.TryParseUserValueString(userValueString, DataType, out var value))
		{
			ControlValue = X3Serialization.Serialize(value);
		}
	}

	private void DeleteArrayElement_Click(object sender, RoutedEventArgs e)
	{
		NumericArrayElementViewModel item = (NumericArrayElementViewModel)((FrameworkElement)(ImageButton)sender).DataContext;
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
