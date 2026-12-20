using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Controls;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class EditArrayValuesDialog : BaseWindow
{
	private readonly XamlElement _xamlElement;

















	public bool DialogOK { get; set; }

	public EditArrayValuesDialog(IDataType type, XamlElement xamlElement)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		_xamlElement = xamlElement;
		InitializeComponent();
		if (!type.IsArray)
		{
			throw new ArgumentException("DataType must be array", "type");
		}
		int arrayRank = type.GetArrayRank();
		IDataType elementType = type.GetElementType();
		if (arrayRank > 1)
		{
			_array.ArrayRank = arrayRank;
			_array.VisibleColumns = 2;
		}
		if (elementType == BuiltinDataType.String)
		{
			_array.ElementType = typeof(string);
			ArrayViewer array = _array;
			object obj = ((FrameworkElement)_layoutRoot).Resources[(object)"_stringTemplate"];
			array.ElementTemplate = (DataTemplate)((obj is DataTemplate) ? obj : null);
			_array.VisibleRows = 6;
			Binding val = new Binding("ElementVisual.ProxiedObject.AcceptsReturn");
			val.Source = _xamlElement;
			((FrameworkElement)_externalTextBoxLink).SetBinding(TextBox.AcceptsReturnProperty, val);
			TypeToBrushConverter typeToBrushConverter = new TypeToBrushConverter();
			TextBox externalTextBoxLink = _externalTextBoxLink;
			object obj2 = typeToBrushConverter.Convert(elementType, null, null, null);
			((Control)externalTextBoxLink).BorderBrush = (Brush)((obj2 is Brush) ? obj2 : null);
		}
		else if (elementType == BuiltinDataType.Boolean)
		{
			if (arrayRank > 1)
			{
				_array.VisibleColumns = 10;
			}
			((Control)_array).Padding = new Thickness(2.0);
			_array.ElementType = typeof(bool);
			ArrayViewer array2 = _array;
			object obj3 = ((FrameworkElement)_layoutRoot).Resources[(object)"_boolTemplate"];
			array2.ElementTemplate = (DataTemplate)((obj3 is DataTemplate) ? obj3 : null);
		}
		else if (elementType.IsNumeric())
		{
			_array.ElementType = elementType.CompiledType;
			TypeToBrushConverter typeToBrushConverter2 = new TypeToBrushConverter();
			TextBox externalTextBoxLink2 = _externalTextBoxLink;
			object obj4 = typeToBrushConverter2.Convert(elementType, null, null, null);
			((Control)externalTextBoxLink2).BorderBrush = (Brush)((obj4 is Brush) ? obj4 : null);
			Binding val2 = new Binding("ElementVisual.ProxiedObject.Interval");
			val2.Source = _xamlElement;
			((BindingBase)val2).FallbackValue = 1;
			Binding val3 = new Binding("ElementVisual.ProxiedObject.RadixBase");
			val3.Source = _xamlElement;
			((BindingBase)val3).FallbackValue = RadixBase.Decimal;
			Binding val4 = new Binding("ElementVisual.ProxiedObject.RadixVisibility");
			val4.Source = _xamlElement;
			((BindingBase)val4).FallbackValue = (object)(Visibility)1;
			if (elementType.Equals(BuiltinDataType.Double))
			{
				ArrayViewer array3 = _array;
				object obj5 = ((FrameworkElement)_layoutRoot).Resources[(object)"_doubleTemplate"];
				array3.ElementTemplate = (DataTemplate)((obj5 is DataTemplate) ? obj5 : null);
				((FrameworkElement)_externalDoubleNumericTextBox).SetBinding(NumericControl<double, double>.IntervalProperty, val2);
			}
			else if (elementType.Equals(BuiltinDataType.Single))
			{
				ArrayViewer array4 = _array;
				object obj6 = ((FrameworkElement)_layoutRoot).Resources[(object)"_singleTemplate"];
				array4.ElementTemplate = (DataTemplate)((obj6 is DataTemplate) ? obj6 : null);
				((FrameworkElement)_externalSingleNumericTextBox).SetBinding(NumericControl<float, float>.IntervalProperty, val2);
			}
			else if (elementType.Equals(BuiltinDataType.Int64))
			{
				ArrayViewer array5 = _array;
				object obj7 = ((FrameworkElement)_layoutRoot).Resources[(object)"_int64Template"];
				array5.ElementTemplate = (DataTemplate)((obj7 is DataTemplate) ? obj7 : null);
				((FrameworkElement)_externalInt64NumericTextBox).SetBinding(NumericControl<long, long>.IntervalProperty, val2);
				((FrameworkElement)_externalInt64NumericTextBox).SetBinding(RadixNumericTextBox<long>.RadixBaseProperty, val3);
				((FrameworkElement)_externalInt64NumericTextBox).SetBinding(RadixNumericTextBox<long>.RadixVisibilityProperty, val4);
			}
			else if (elementType.Equals(BuiltinDataType.Int32))
			{
				ArrayViewer array6 = _array;
				object obj8 = ((FrameworkElement)_layoutRoot).Resources[(object)"_int32Template"];
				array6.ElementTemplate = (DataTemplate)((obj8 is DataTemplate) ? obj8 : null);
				((FrameworkElement)_externalInt32NumericTextBox).SetBinding(NumericControl<int, int>.IntervalProperty, val2);
				((FrameworkElement)_externalInt32NumericTextBox).SetBinding(RadixNumericTextBox<int>.RadixBaseProperty, val3);
				((FrameworkElement)_externalInt32NumericTextBox).SetBinding(RadixNumericTextBox<int>.RadixVisibilityProperty, val4);
			}
			else if (elementType.Equals(BuiltinDataType.Int16))
			{
				ArrayViewer array7 = _array;
				object obj9 = ((FrameworkElement)_layoutRoot).Resources[(object)"_int16Template"];
				array7.ElementTemplate = (DataTemplate)((obj9 is DataTemplate) ? obj9 : null);
				((FrameworkElement)_externalInt16NumericTextBox).SetBinding(NumericControl<short, short>.IntervalProperty, val2);
				((FrameworkElement)_externalInt16NumericTextBox).SetBinding(RadixNumericTextBox<short>.RadixBaseProperty, val3);
				((FrameworkElement)_externalInt16NumericTextBox).SetBinding(RadixNumericTextBox<short>.RadixVisibilityProperty, val4);
			}
			else if (elementType.Equals(BuiltinDataType.SByte))
			{
				ArrayViewer array8 = _array;
				object obj10 = ((FrameworkElement)_layoutRoot).Resources[(object)"_int8Template"];
				array8.ElementTemplate = (DataTemplate)((obj10 is DataTemplate) ? obj10 : null);
				((FrameworkElement)_externalInt8NumericTextBox).SetBinding(NumericControl<sbyte, sbyte>.IntervalProperty, val2);
				((FrameworkElement)_externalInt8NumericTextBox).SetBinding(RadixNumericTextBox<sbyte>.RadixBaseProperty, val3);
				((FrameworkElement)_externalInt8NumericTextBox).SetBinding(RadixNumericTextBox<sbyte>.RadixVisibilityProperty, val4);
			}
			else if (elementType.Equals(BuiltinDataType.UInt64))
			{
				ArrayViewer array9 = _array;
				object obj11 = ((FrameworkElement)_layoutRoot).Resources[(object)"_uInt64Template"];
				array9.ElementTemplate = (DataTemplate)((obj11 is DataTemplate) ? obj11 : null);
				((FrameworkElement)_externalUInt64NumericTextBox).SetBinding(NumericControl<ulong, ulong>.IntervalProperty, val2);
				((FrameworkElement)_externalUInt64NumericTextBox).SetBinding(RadixNumericTextBox<ulong>.RadixBaseProperty, val3);
				((FrameworkElement)_externalUInt64NumericTextBox).SetBinding(RadixNumericTextBox<ulong>.RadixVisibilityProperty, val4);
			}
			else if (elementType.Equals(BuiltinDataType.UInt32))
			{
				ArrayViewer array10 = _array;
				object obj12 = ((FrameworkElement)_layoutRoot).Resources[(object)"_uInt32Template"];
				array10.ElementTemplate = (DataTemplate)((obj12 is DataTemplate) ? obj12 : null);
				((FrameworkElement)_externalUInt32NumericTextBox).SetBinding(NumericControl<uint, uint>.IntervalProperty, val2);
				((FrameworkElement)_externalUInt32NumericTextBox).SetBinding(RadixNumericTextBox<uint>.RadixBaseProperty, val3);
				((FrameworkElement)_externalUInt32NumericTextBox).SetBinding(RadixNumericTextBox<uint>.RadixVisibilityProperty, val4);
			}
			else if (elementType.Equals(BuiltinDataType.UInt16))
			{
				ArrayViewer array11 = _array;
				object obj13 = ((FrameworkElement)_layoutRoot).Resources[(object)"_uInt16Template"];
				array11.ElementTemplate = (DataTemplate)((obj13 is DataTemplate) ? obj13 : null);
				((FrameworkElement)_externalUInt16NumericTextBox).SetBinding(NumericControl<ushort, ushort>.IntervalProperty, val2);
				((FrameworkElement)_externalUInt16NumericTextBox).SetBinding(RadixNumericTextBox<ushort>.RadixBaseProperty, val3);
				((FrameworkElement)_externalUInt16NumericTextBox).SetBinding(RadixNumericTextBox<ushort>.RadixVisibilityProperty, val4);
			}
			else
			{
				if (!elementType.Equals(BuiltinDataType.Byte))
				{
					throw new ArgumentException("Datatype passed the IsNumeric test but is not one of the known numeric types.", "type");
				}
				ArrayViewer array12 = _array;
				object obj14 = ((FrameworkElement)_layoutRoot).Resources[(object)"_uInt8Template"];
				array12.ElementTemplate = (DataTemplate)((obj14 is DataTemplate) ? obj14 : null);
				((FrameworkElement)_externalUInt8NumericTextBox).SetBinding(NumericControl<byte, byte>.IntervalProperty, val2);
				((FrameworkElement)_externalUInt8NumericTextBox).SetBinding(RadixNumericTextBox<byte>.RadixBaseProperty, val3);
				((FrameworkElement)_externalUInt8NumericTextBox).SetBinding(RadixNumericTextBox<byte>.RadixVisibilityProperty, val4);
			}
		}
		_typeImage.Source = DataTypeImages.GetSmallImage(elementType.CompiledType);
		_typeString.Text = TypeToUserDisplayableStringConverter.ToDisplayString(type.CompiledType, TypeStringFormat.Long);
	}

	private void OKClick(object sender, RoutedEventArgs e)
	{
		DialogOK = true;
		Close();
	}

	private void CancelClick(object sender, RoutedEventArgs e)
	{
		Close();
	}

}
