using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class Literal : Node
{
	private object _data;

	private IDataType _dataType;

	private LiteralInterpretation _interpretation = LiteralInterpretation.Exact;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ObservableCollection<string> _visibleArrayElements = new ObservableCollection<string>();

	public NodeTerminal OutputTerminal => (NodeTerminal)Terminals[0];

	public string Text
	{
		get
		{
			if (Data == null)
			{
				return DataType.ToString();
			}
			return Data.ToString();
		}
	}

	public static string DataTypeChangeTag => "literal change data type";

	public static string ChangeToTerminalTag => "literal change to terminal";

	public object Data
	{
		get
		{
			return _data;
		}
		set
		{
			if (value == null)
			{
				throw new InvalidOperationException("Cannot set literal data to null.");
			}
			DoSetData(value, value.GetDataType(), setMinimumSize: true);
		}
	}

	public IDataType DataType => _dataType;

	public LiteralInterpretation Interpretation
	{
		get
		{
			return _interpretation;
		}
		set
		{
			LiteralInterpretation interpretation = _interpretation;
			_interpretation = value;
			TransactionRecruiter.EnlistPropertyItem(this, "Interpretation", interpretation, _interpretation, (LiteralInterpretation t, TransactionItemCallbackReason _) =>
			{
				_interpretation = t;
			}, TransactionHints.Semantic);
		}
	}

	public override bool Resizable
	{
		get
		{
			if (DataType.IsArray)
			{
				return Facade.Equals("ArrayConstantFacade");
			}
			return false;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public Literal()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		NodeTerminal item = new NodeTerminal(Direction.Output, BuiltinDataType.Void, "Out", string.Empty, new Rect(0.0, 0.0, 128.0, 32.0), new Point(1.0, 0.5));
		Terminals.Add(item);
		DoSetData(string.Empty, BuiltinDataType.String, setMinimumSize: false);
		Width = 28.0;
		Height = 14.0;
	}

	public static bool SupportsType(IDataType type)
	{
		IDataType dataType = type;
		if (type.IsArray)
		{
			dataType = type.GetElementType();
			if (type.GetArrayRank() > 1)
			{
				return false;
			}
		}
		if (dataType != BuiltinDataType.Boolean && dataType != BuiltinDataType.String)
		{
			return dataType.IsNumeric();
		}
		return true;
	}

	public string ToEncodedText()
	{
		if (Data != null)
		{
			return InlineWriter.ToEncodedText(Data);
		}
		if (DataType != null)
		{
			return InlineWriter.ToEncodedType(DataType);
		}
		return string.Empty;
	}

	private void DoSetData(object data, IDataType type, bool setMinimumSize)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (type == null)
		{
			throw new InvalidOperationException("Must provide type for literal data.");
		}
		if (_dataType != type)
		{
			IDataType dataType = _dataType;
			_dataType = type;
			if (setMinimumSize && (string.IsNullOrEmpty(Facade) || Facade == "BooleanConstantFacade" || Facade == "BooleanArrayConstantFacade" || Facade == "ArrayConstantFacade"))
			{
				MinimumSize = new Size((double)(type.IsArray ? 21 : ((type.TypeCode == TypeCode.Boolean) ? 14 : 28)), 14.0);
			}
			if (type.TypeCode == TypeCode.Boolean)
			{
				double width = (Height = 14.0);
				Width = width;
			}
			TransactionRecruiter.EnlistPropertyItem(this, "DataType", dataType, type, (IDataType d, TransactionItemCallbackReason _) =>
			{
				_dataType = d;
			}, TransactionHints.Semantic);
			OutputTerminal.DataType = _dataType;
		}
		object data2 = _data;
		_data = data;
		TransactionRecruiter.EnlistPropertyItem(this, "Data", data2, data, (object d, TransactionItemCallbackReason _) =>
		{
			_data = d;
		}, TransactionHints.Semantic);
	}

	public override void EnsureView()
	{
		base.EnsureView();
		OutputTerminal.Left = 0.0;
		OutputTerminal.Top = 0.0;
		OutputTerminal.Width = Width;
		OutputTerminal.Height = Height;
	}

	public override object GetDefaultValueForTerminal(WireableTerminal terminal)
	{
		return _data;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitLiteral(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public void SetDataFromType(IDataType typeOfData)
	{
		DoSetData(typeOfData.CreateDefaultValue(), typeOfData, setMinimumSize: true);
	}

	public void SetDataFromText(string inputText, CultureInfo cultureInfo)
	{
		if (Interpretation == LiteralInterpretation.Exact)
		{
			bool flag = SetDataFromTextCore(inputText, DataType, cultureInfo, useScalarParser: true);
		}
		else if (!SetDataFromTextCore(inputText, BuiltinDataType.Int32, cultureInfo, useScalarParser: true))
		{
			bool flag = SetDataFromTextCore(inputText, BuiltinDataType.Double, cultureInfo, useScalarParser: true);
		}
	}

	public void SetDataFromSerializedText(string inputText, IDataType type)
	{
		SetDataFromTextCore(inputText, type, CultureInfo.InvariantCulture, useScalarParser: false);
	}

	private bool SetDataFromTextCore(string inputText, IDataType dataType, CultureInfo cultureInfo, bool useScalarParser)
	{
		if (inputText == null)
		{
			throw new ArgumentException("SetDataFromTextCore can't take null.");
		}
		if (dataType.TypeCode == TypeCode.String)
		{
			Data = inputText;
			return true;
		}
		InlineConverterModes inlineConverterModes = (dataType.GetInnerTypeIfExists().IsNumeric() ? InlineConverterModes.InterpretNumericIdentifiers : InlineConverterModes.None);
		inlineConverterModes = (InlineConverterModes)((int)inlineConverterModes | ((Interpretation == LiteralInterpretation.Exact) ? 4 : 0));
		object obj = null;
		if (useScalarParser)
		{
			ScalarConverter scalarConverter = new ScalarConverter();
			obj = scalarConverter.ConvertData(inputText, cultureInfo, dataType?.CompiledType, inlineConverterModes);
		}
		else
		{
			obj = ConverterUtilities.ToData(inputText, dataType, inlineConverterModes);
		}
		if (obj != null && obj.GetDataType() != dataType)
		{
			throw new InvalidOperationException("Unexpected Data Type in Parsing Literal");
		}
		if (obj != null)
		{
			Data = obj;
			return true;
		}
		try
		{
			IDataType dataType2 = MixedInlineConverter.ToDataType(inputText);
			if (dataType2 != null && dataType2 == dataType)
			{
				SetDataFromType(dataType2);
				return true;
			}
		}
		catch (InvalidOperationException)
		{
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ArrayLiteral", Justification = "TODO")]
	public bool SetArrayDataFromUserText(string inputText, int index)
	{
		if (inputText == null)
		{
			throw new ArgumentException("SetArrayDataFromUserText can't take null.");
		}
		Array array = Data as Array;
		if (array != null)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (array.Length <= index)
			{
				ExpandArrayToIncludeIndex(index);
				array = Data as Array;
			}
			bool flag = false;
			if (DataType.GetElementType().TypeCode == TypeCode.String)
			{
				array.SetValue(inputText, index);
				flag = true;
			}
			else
			{
				InlineConverterModes inlineConverterModes = (DataType.GetElementType().IsNumeric() ? InlineConverterModes.InterpretNumericIdentifiers : InlineConverterModes.None);
				inlineConverterModes |= InlineConverterModes.AllowFloatingPointForIntegers;
				ScalarConverter scalarConverter = new ScalarConverter();
				object obj = scalarConverter.ConvertData(inputText, CultureInfo.CurrentCulture, DataType.GetElementType().CompiledType, inlineConverterModes);
				if (obj == null)
				{
					return false;
				}
				array.SetValue(obj, index);
				flag = true;
			}
			Data = array;
			return flag;
		}
		throw new InvalidCastException("ArrayLiteral without Array as Data?");
	}

	public object GetArrayDataForCell(int index)
	{
		if (Data is Array array)
		{
			if (index < 0 || index >= array.Length)
			{
				return null;
			}
			return array.GetValue(index);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ExpandArrayToIncludeIndex", Justification = "TODO")]
	public void ExpandArrayToIncludeIndex(int index)
	{
		if (Data is Array)
		{
			Array array = Data as Array;
			if (array.Length <= index)
			{
				Array array2 = Array.CreateInstance(array.GetType().GetElementType(), index + 1);
				Array.Copy(array, array2, array.Length);
				CreateNewDefaultObjectsIfNecessary(array2);
				Data = array2;
			}
			return;
		}
		throw new InvalidOperationException("ExpandArrayToIncludeIndex on non-array?");
	}

	public bool SetArrayValue(object newValue, int index)
	{
		newValue.VerifyArgumentIsNotNull("newValue");
		if (_data is Array array)
		{
			object obj = null;
			try
			{
				obj = array.GetValue(index);
			}
			catch (IndexOutOfRangeException innerException)
			{
				throw new ArgumentOutOfRangeException("index was out of range", innerException);
			}
			if (obj != null && obj.Equals(newValue))
			{
				return true;
			}
			try
			{
				array.SetValue(newValue, index);
				TransactionRecruiter.EnlistListItem(this, array, ListChangeTypes.Replace, obj, newValue, index, TransactionHints.Semantic);
				TransactionRecruiter.EnlistPropertyItem(this, "Data", array, array, (Array x, TransactionItemCallbackReason y) =>
				{
				}, TransactionHints.Semantic);
				return true;
			}
			catch (ArgumentException)
			{
				return false;
			}
			catch (InvalidCastException)
			{
				return false;
			}
		}
		return false;
	}

	protected override void OnBoundsChanged(Rect oldBounds, Rect newBounds)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		base.OnBoundsChanged(oldBounds, newBounds);
		OutputTerminal.Width = newBounds.Width;
		OutputTerminal.Height = newBounds.Height;
		OutputTerminal.RelativeHotspotY = 7.0 / newBounds.Height;
	}

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
		if (propertyName == "Data")
		{
			base.OnPropertyChanged("DataType");
			base.OnPropertyChanged("Text");
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "multi", Justification = "TODO")]
	public void DeleteElement(int index)
	{
		if (!DataType.IsArray)
		{
			throw new InvalidOperationException("Can only delete element if we are an array.");
		}
		if (DataType.GetArrayRank() != 1)
		{
			throw new InvalidOperationException("We don't support multi dim arrays yet.");
		}
		Array array = Data as Array;
		if (index < 0 || index >= array.GetLength(0))
		{
			throw new ArgumentOutOfRangeException("index", "Index must be >= 0 and < length of array.");
		}
		int length = array.GetLength(0);
		int length2 = Math.Max(0, length - 1);
		Array array2 = Array.CreateInstance(array.GetType().GetElementType(), length2);
		Array.Copy(array, 0, array2, 0, index);
		Array.Copy(array, index + 1, array2, index, Math.Max(0, length - index - 1));
		Data = array2;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "multi", Justification = "TODO")]
	public void AddElement(int index)
	{
		if (!DataType.IsArray)
		{
			throw new InvalidOperationException("Can only delete element if we are an array.");
		}
		if (DataType.GetArrayRank() != 1)
		{
			throw new InvalidOperationException("We don't support multi dim arrays yet.");
		}
		Array array = Data as Array;
		if (index < 0 || index > array.GetLength(0))
		{
			throw new ArgumentOutOfRangeException("index", "Index must be >= 0 and <= length of array.");
		}
		int length = array.GetLength(0);
		int num = length + 1;
		Array array2 = Array.CreateInstance(array.GetType().GetElementType(), num);
		Array.Copy(array, 0, array2, 0, index);
		Array.Copy(array, index, array2, index + 1, num - index - 1);
		CreateNewDefaultObjectsIfNecessary(array2);
		Data = array2;
	}

	private void CreateNewDefaultObjectsIfNecessary(Array array)
	{
		if (DataType.GetElementType().TypeCode != TypeCode.String)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array.GetValue(i) == null)
			{
				array.SetValue(DataType.GetElementType().CreateDefaultValue(), i);
			}
		}
	}
}
