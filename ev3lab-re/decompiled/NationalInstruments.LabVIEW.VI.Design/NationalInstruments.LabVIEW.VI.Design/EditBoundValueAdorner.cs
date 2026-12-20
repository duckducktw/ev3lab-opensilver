using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Divelements.SandRibbon;
using NationalInstruments.Controls;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class EditBoundValueAdorner : UserControl
{
	private class ArrayValueDataModel : PropertyIdentifierDataModel
	{
		public ArrayValueDataModel(IEnumerable<XamlElement> elements, PropertyIdentifier property)
			: base(elements, property, null, null, startTransactions: false, catchExceptions: true)
		{
		}
	}

	private XamlElement _xamlElement;

	private FrameworkElement _visual;

	private PropertyIdentifierDataModel _dataModel;

	private static readonly PropertyIdentifier _radixBaseIdentifier = new PropertyIdentifier("RadixBase");

	private PropertyIdentifierDataModel _radixBaseDataModel;

	private IActiveTransaction _arrayTransaction;

	private PropertyIdentifier _propertyIdentifier;

	public static readonly DependencyProperty UpdateNumericStyleAfterLoadProperty = DependencyProperty.RegisterAttached("UpdateNumericStyleAfterLoad", typeof(Style), typeof(EditBoundValueAdorner), new PropertyMetadata((object)null, (PropertyChangedCallback)UpdateNumericStyleAfterLoadChanged));

	public static readonly RibbonCommand EditValuesCommand = DocumentCommands.CreateRibbonCommand("Edit Values", typeof(EditBoundValueAdorner), "Designer/Resources/FrontPanel/EditValues32x32.png", "Designer/Resources/FrontPanel/EditValues16x16.png");

	private static List<Key> _keysToEat = new List<Key>
	{
		Key.Up,
		Key.Down,
		Key.Left,
		Key.Right,
		Key.PageDown,
		Key.PageUp,
		(Key)13,
		(Key)12
	};





	public static void SetUpdateNumericStyleAfterLoad(DependencyObject element, Style value)
	{
		element.SetValue(UpdateNumericStyleAfterLoadProperty, (object)value);
	}

	public static Style GetUpdateNumericStyleAfterLoad(DependencyObject element)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		return (Style)element.GetValue(UpdateNumericStyleAfterLoadProperty);
	}

	public static void UpdateNumericStyleAfterLoadChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		Control val = (Control)(object)((d is Control) ? d : null);
		if (e.OldValue == null)
		{
			((FrameworkElement)val).Loaded += NumericControlLoaded;
		}
		else if (e.NewValue == null)
		{
			((FrameworkElement)val).Loaded -= NumericControlLoaded;
		}
	}

	public EditBoundValueAdorner(UIElement adornedElement, PropertyIdentifier identifier)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected Obj, but got Unknown
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected Obj, but got Unknown
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Expected Obj, but got Unknown
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Expected Obj, but got Unknown
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Expected Obj, but got Unknown
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Expected Obj, but got Unknown
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Expected Obj, but got Unknown
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(EditValuesCommand, HandleEditValues));
		XamlElement xamlElement = (_xamlElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(FrameworkElement)adornedElement) as FrontPanelModelElement);
		_propertyIdentifier = identifier;
		((FrameworkElement)_root).Margin = new Thickness(1.0);
		_dataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(new XamlElement[1] { xamlElement }, identifier);
		bool dirtyingTransaction = false;
		if (xamlElement.GetDataItemForBoundProperty(identifier) == null)
		{
			dirtyingTransaction = true;
		}
		_dataModel.DirtyingTransaction = dirtyingTransaction;
		((FrameworkElement)this).DataContext = _dataModel;
		IDataType editType = GetEditType(xamlElement, identifier);
		Binding val = new Binding("Value");
		val.Mode = (BindingMode)3;
		if (editType == null)
		{
			throw new InvalidOperationException("Cannot edit bound value for given data item type.");
		}
		if (editType.IsArray)
		{
			_visual = (FrameworkElement)(object)new PopupButton
			{
				Command = EditValuesCommand
			};
		}
		else if (editType == BuiltinDataType.Boolean)
		{
			BitmapImage imageSource = ResourceHelpers.LoadBitmapImage(this, "/Designer/Resources/BlockDiagram/TrueConstant_16x16.png");
			BitmapImage imageSource2 = ResourceHelpers.LoadBitmapImage(this, "/Designer/Resources/BlockDiagram/FalseConstant_16x16.png");
			Divelements.SandRibbon.Button button = new Divelements.SandRibbon.Button
			{
				Size = ButtonSize.Small
			};
			DependencyProperty smallImageProperty = Divelements.SandRibbon.Button.SmallImageProperty;
			Binding val2 = new Binding("Value");
			val2.Converter = (IValueConverter)(object)new BooleanToImageConverter();
			((FrameworkElement)button).SetBinding(smallImageProperty, val2);
			button.Popup = new Divelements.SandRibbon.RibbonPopup();
			RibbonMenuItem ribbonMenuItem = RibbonMenuItem.Create("True", "Value", (ImageSource)(object)imageSource, true);
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)button.Popup).Items).Add((object)ribbonMenuItem);
			ribbonMenuItem = RibbonMenuItem.Create("False", "Value", (ImageSource)(object)imageSource2, false);
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)button.Popup).Items).Add((object)ribbonMenuItem);
			_visual = (FrameworkElement)(object)button;
		}
		else if (editType == BuiltinDataType.String)
		{
			StringControl stringControl = new StringControl();
			object obj = ((FrameworkElement)this).Resources[(object)"_textBoxForMultiLineValueAdorners"];
			((FrameworkElement)stringControl).Style = (Style)((obj is Style) ? obj : null);
			((FrameworkElement)stringControl).MinWidth = 90.0;
			((FrameworkElement)stringControl).MinHeight = 20.0;
			((FrameworkElement)stringControl).Width = 100.0;
			((FrameworkElement)stringControl).Height = double.NaN;
			((FrameworkElement)stringControl).MaxHeight = 60.0;
			((FrameworkElement)stringControl).Margin = new Thickness(2.0);
			((Control)stringControl).FontSize = 10.0;
			((TextBox)stringControl).VerticalScrollBarVisibility = (ScrollBarVisibility)1;
			((TextBox)stringControl).TextWrapping = (TextWrapping)2;
			stringControl.SelectOnFocus = true;
			((FrameworkElement)stringControl).SetBinding(TextBox.TextProperty, val);
			DependencyProperty borderBrushProperty = Control.BorderBrushProperty;
			Binding val3 = new Binding("PropertyType");
			val3.Converter = (IValueConverter)(object)new TypeToBrushConverter();
			((FrameworkElement)stringControl).SetBinding(borderBrushProperty, val3);
			Binding val4 = new Binding("AcceptsReturn");
			val4.Source = adornedElement;
			((FrameworkElement)stringControl).SetBinding(TextBox.AcceptsReturnProperty, val4);
			_visual = (FrameworkElement)(object)stringControl;
		}
		else if (editType.IsNumeric())
		{
			double width = 100.0;
			DependencyProperty val5 = null;
			DependencyProperty val6 = null;
			Control val7;
			DependencyProperty valueProperty;
			DependencyProperty intervalProperty;
			if (editType.Equals(BuiltinDataType.Double))
			{
				val7 = (Control)(object)new DoubleNumericTextBox();
				(val7 as DoubleNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<double, double>.ValueProperty;
				intervalProperty = NumericControl<double, double>.IntervalProperty;
			}
			else if (editType.Equals(BuiltinDataType.Single))
			{
				val7 = (Control)(object)new SingleNumericTextBox();
				(val7 as SingleNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<float, float>.ValueProperty;
				intervalProperty = NumericControl<float, float>.IntervalProperty;
			}
			else if (editType.Equals(BuiltinDataType.Int64))
			{
				val7 = (Control)(object)new Int64RadixNumericTextBox();
				(val7 as Int64RadixNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<long, long>.ValueProperty;
				intervalProperty = NumericControl<long, long>.IntervalProperty;
				val5 = RadixNumericTextBox<long>.RadixBaseProperty;
				val6 = RadixNumericTextBox<long>.RadixVisibilityProperty;
				width = 160.0;
			}
			else if (editType.Equals(BuiltinDataType.Int32))
			{
				val7 = (Control)(object)new Int32RadixNumericTextBox();
				(val7 as Int32RadixNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<int, int>.ValueProperty;
				intervalProperty = NumericControl<int, int>.IntervalProperty;
				val5 = RadixNumericTextBox<int>.RadixBaseProperty;
				val6 = RadixNumericTextBox<int>.RadixVisibilityProperty;
			}
			else if (editType.Equals(BuiltinDataType.Int16))
			{
				val7 = (Control)(object)new Int16RadixNumericTextBox();
				(val7 as Int16RadixNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<short, short>.ValueProperty;
				intervalProperty = NumericControl<short, short>.IntervalProperty;
				val5 = RadixNumericTextBox<short>.RadixBaseProperty;
				val6 = RadixNumericTextBox<short>.RadixVisibilityProperty;
			}
			else if (editType.Equals(BuiltinDataType.SByte))
			{
				val7 = (Control)(object)new Int8RadixNumericTextBox();
				(val7 as Int8RadixNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<sbyte, sbyte>.ValueProperty;
				intervalProperty = NumericControl<sbyte, sbyte>.IntervalProperty;
				val5 = RadixNumericTextBox<sbyte>.RadixBaseProperty;
				val6 = RadixNumericTextBox<sbyte>.RadixVisibilityProperty;
			}
			else if (editType.Equals(BuiltinDataType.UInt64))
			{
				val7 = (Control)(object)new UInt64RadixNumericTextBox();
				(val7 as UInt64RadixNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<ulong, ulong>.ValueProperty;
				intervalProperty = NumericControl<ulong, ulong>.IntervalProperty;
				val5 = RadixNumericTextBox<ulong>.RadixBaseProperty;
				val6 = RadixNumericTextBox<ulong>.RadixVisibilityProperty;
				width = 160.0;
			}
			else if (editType.Equals(BuiltinDataType.UInt32))
			{
				val7 = (Control)(object)new UInt32RadixNumericTextBox();
				(val7 as UInt32RadixNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<uint, uint>.ValueProperty;
				intervalProperty = NumericControl<uint, uint>.IntervalProperty;
				val5 = RadixNumericTextBox<uint>.RadixBaseProperty;
				val6 = RadixNumericTextBox<uint>.RadixVisibilityProperty;
			}
			else if (editType.Equals(BuiltinDataType.UInt16))
			{
				val7 = (Control)(object)new UInt16RadixNumericTextBox();
				(val7 as UInt16RadixNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<ushort, ushort>.ValueProperty;
				intervalProperty = NumericControl<ushort, ushort>.IntervalProperty;
				val5 = RadixNumericTextBox<ushort>.RadixBaseProperty;
				val6 = RadixNumericTextBox<ushort>.RadixVisibilityProperty;
			}
			else
			{
				if (!editType.Equals(BuiltinDataType.Byte))
				{
					throw new ArgumentException("Datatype passed the IsNumeric test but is not one of the known numeric types.", "identifier");
				}
				val7 = (Control)(object)new UInt8RadixNumericTextBox();
				(val7 as UInt8RadixNumericTextBox).SelectOnFocus = true;
				valueProperty = NumericControl<byte, byte>.ValueProperty;
				intervalProperty = NumericControl<byte, byte>.IntervalProperty;
				val5 = RadixNumericTextBox<byte>.RadixBaseProperty;
				val6 = RadixNumericTextBox<byte>.RadixVisibilityProperty;
			}
			if (val6 != null)
			{
				Binding val8 = new Binding("RadixVisibility");
				val8.Source = adornedElement;
				((BindingBase)val8).FallbackValue = (object)(Visibility)1;
				((FrameworkElement)val7).SetBinding(val6, val8);
				List<XamlElement> models = new List<XamlElement> { _xamlElement };
				_radixBaseDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(models, _radixBaseIdentifier, NoOpPropertyDataModelPropertyChanged);
				val8 = new Binding("RadixBase");
				val8.Source = _radixBaseDataModel;
				val8.Mode = (BindingMode)3;
				((BindingBase)val8).FallbackValue = RadixBase.Decimal;
				((FrameworkElement)val7).SetBinding(val5, val8);
			}
			((FrameworkElement)val7).SetBinding(valueProperty, val);
			Binding val9 = new Binding("Interval");
			val9.Source = adornedElement;
			((BindingBase)val9).FallbackValue = 1;
			((FrameworkElement)val7).SetBinding(intervalProperty, val9);
			Control val10 = val7;
			DependencyProperty borderBrushProperty2 = Control.BorderBrushProperty;
			Binding val11 = new Binding("PropertyType");
			val11.Converter = (IValueConverter)(object)new TypeToBrushConverter();
			((FrameworkElement)val10).SetBinding(borderBrushProperty2, val11);
			((FrameworkElement)val7).Width = width;
			((FrameworkElement)val7).Height = 20.0;
			((FrameworkElement)val7).Margin = new Thickness(2.0);
			val7.FontSize = 10.0;
			Control element = val7;
			object obj2 = ((FrameworkElement)this).Resources[(object)"_textBoxForSingleLineValueAdorners"];
			SetUpdateNumericStyleAfterLoad((DependencyObject)(object)element, (Style)((obj2 is Style) ? obj2 : null));
			_visual = (FrameworkElement)(object)val7;
		}
		if (_visual != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_root).Children).Add((UIElement)(object)_visual);
		}
		((UIElement)this).KeyDown += HandleKeyDown;
		((UIElement)this).KeyUp += HandleKeyUp;
	}

	private void HandleEditValues(object sender, ExecutedRoutedEventArgs e)
	{
		EditArrayValuesDialog editArrayValuesDialog = new EditArrayValuesDialog(GetEditType(_xamlElement, _propertyIdentifier), _xamlElement);
		PropertyIdentifierDataModel dataContext = new ArrayValueDataModel(new XamlElement[1] { _xamlElement }, _propertyIdentifier);
		((FrameworkElement)editArrayValuesDialog).DataContext = dataContext;
		_arrayTransaction = _xamlElement.TransactionManager.BeginTransaction("Edit Array Values.", TransactionPurpose.User);
		editArrayValuesDialog.ShowModal((DependencyObject)(object)this, HandleEditValuesClosed, null);
	}

	private void HandleEditValuesClosed(BaseWindow who, object userState)
	{
		EditArrayValuesDialog editArrayValuesDialog = who as EditArrayValuesDialog;
		if (editArrayValuesDialog.DialogOK)
		{
			_arrayTransaction.Commit();
		}
		else
		{
			_arrayTransaction.Cancel();
		}
	}

	private static void NumericControlLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		TextBox val2 = ((val == null) ? null : VisualTreeWalker.FindVisualChild<TextBox>((DependencyObject)(object)val));
		if (val2 != null)
		{
			Style updateNumericStyleAfterLoad = GetUpdateNumericStyleAfterLoad((DependencyObject)(object)val);
			if (updateNumericStyleAfterLoad != null)
			{
				((FrameworkElement)val2).Style = updateNumericStyleAfterLoad;
			}
		}
		val.Loaded -= NumericControlLoaded;
	}

	private void NoOpPropertyDataModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}

	private void HandleKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (_keysToEat.Contains(e.Key))
		{
			e.Handled = true;
		}
		if ((int)e.Key == 2)
		{
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			if (designer != null)
			{
				((Control)designer).Focus();
			}
			e.Handled = true;
		}
	}

	private void HandleKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (_keysToEat.Contains(e.Key))
		{
			e.Handled = true;
		}
	}

	public static bool CanEdit(XamlElement xamlElement, PropertyIdentifier property)
	{
		return GetEditType(xamlElement, property) != null;
	}

	public static IDataType GetEditType(XamlElement xamlElement, PropertyIdentifier property)
	{
		object valueProperty = xamlElement.GetValueProperty(property);
		if (xamlElement is IDesignerFrontPanelControl { ShowDefaultBindingEditor: not false })
		{
			if (valueProperty != null && SupportsType(valueProperty.GetDataType()))
			{
				return valueProperty.GetDataType();
			}
			IDataType propertyIDataType = xamlElement.GetPropertyIDataType(property);
			if (SupportsType(propertyIDataType))
			{
				return propertyIDataType;
			}
		}
		return null;
	}

	public static bool SupportsType(IDataType type)
	{
		if (type != null && type.IsArray)
		{
			type = type.GetElementType();
		}
		if (type != null)
		{
			if (type != BuiltinDataType.Boolean && type != BuiltinDataType.String)
			{
				return type.IsNumeric();
			}
			return true;
		}
		return false;
	}

	[DebuggerNonUserCode]
	static EditBoundValueAdorner()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
	}
}
