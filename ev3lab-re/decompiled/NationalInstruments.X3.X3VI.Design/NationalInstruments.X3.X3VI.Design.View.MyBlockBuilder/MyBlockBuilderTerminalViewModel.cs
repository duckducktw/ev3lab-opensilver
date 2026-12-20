using System;
using System.ComponentModel;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.MyBlockBuilder;

public class MyBlockBuilderTerminalViewModel : INotifyPropertyChanged
{
	public const string IsToggledPropertyName = "IsToggled";

	public const string CanMoveLeftPropertyName = "CanMoveLeft";

	public const string CanMoveRightPropertyName = "CanMoveRight";

	public const string CanMoveLeftOrRightPropertyName = "CanMoveLeftOrRight";

	public const string NamePropertyName = "Name";

	public const string IsInputPropertyName = "IsInput";

	public const string TerminalDataTypePropertyName = "TerminalDataType";

	public const string DirectionAndTypePropertyName = "DirectionAndType";

	public const string DefaultValueNumberPropertyName = "DefaultValueNumber";

	public const string MinPropertyName = "Min";

	public const string MaxPropertyName = "Max";

	public const string HasMaxAndMinPropertyName = "HasMaxAndMin";

	public const string AdornerPopupTypePropertyName = "AdornerPopupType";

	public const string DefaultValueBooleanPropertyName = "DefaultValueBoolean";

	public const string DefaultValueTextPropertyName = "DefaultValueText";

	public const string DefaultValueNumericArrayPropertyName = "DefaultValueNumericArray";

	public const string DefaultValueBooleanArrayPropertyName = "DefaultValueBooleanArray";

	public const string CanDeletePropertyName = "CanDelete";

	public const string HasValidationErrorPropertyName = "HasValidationError";

	public const string IconUriPropertyName = "IconUri";

	public const int DefaultNumber = 0;

	public const int DefaultMin = -100;

	public const int DefaultMax = 100;

	public const bool DefaultBoolean = false;

	public const string DefaultText = "";

	public const string DefaultNumericArray = "[1,2,3]";

	public const string DefaultBooleanArray = "[true,true,false]";

	private bool _isToggled;

	private bool _canMoveLeft;

	private bool _canMoveRight;

	private string _nameOriginalValue = string.Empty;

	private string _name = string.Empty;

	private bool _isInput;

	private X3Type _terminalDataType;

	private string _defaultValueNumber;

	private string _min;

	private string _max;

	private MyBlockAdornerPopupType _adornerPopupType;

	private bool _defaultValueBoolean;

	private string _defaultValueText;

	private string _defaultValueNumericArray;

	private string _defaultValueBooleanArray;

	private bool _canDelete;

	private bool _hasValidationError;

	private Uri _iconUri;

	public bool IsToggled
	{
		get
		{
			return _isToggled;
		}
		set
		{
			if (_isToggled != value)
			{
				_isToggled = value;
				RaisePropertyChanged("IsToggled");
			}
		}
	}

	public bool CanMoveLeft
	{
		get
		{
			return _canMoveLeft;
		}
		set
		{
			if (_canMoveLeft != value)
			{
				_canMoveLeft = value;
				RaisePropertyChanged("CanMoveLeft");
				RaisePropertyChanged("CanMoveLeftOrRight");
			}
		}
	}

	public bool CanMoveRight
	{
		get
		{
			return _canMoveRight;
		}
		set
		{
			if (_canMoveRight != value)
			{
				_canMoveRight = value;
				RaisePropertyChanged("CanMoveRight");
				RaisePropertyChanged("CanMoveLeftOrRight");
			}
		}
	}

	public bool CanMoveLeftOrRight
	{
		get
		{
			if (!CanMoveLeft)
			{
				return CanMoveRight;
			}
			return true;
		}
	}

	public string NameOriginalValue
	{
		get
		{
			return _nameOriginalValue;
		}
		set
		{
			if (string.IsNullOrEmpty(_nameOriginalValue) && _nameOriginalValue != value)
			{
				_nameOriginalValue = value;
			}
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (!(_name == value))
			{
				if (!string.IsNullOrEmpty(value))
				{
					NameOriginalValue = value;
				}
				_name = value;
				RaisePropertyChanged("Name");
			}
		}
	}

	public bool IsInput
	{
		get
		{
			return _isInput;
		}
		set
		{
			if (_isInput != value)
			{
				_isInput = value;
				RaisePropertyChanged("IsInput");
				RaisePropertyChanged("DirectionAndType");
			}
		}
	}

	public X3Type TerminalDataType
	{
		get
		{
			return _terminalDataType;
		}
		set
		{
			if (_terminalDataType != value)
			{
				_terminalDataType = value;
				RaisePropertyChanged("TerminalDataType");
				RaisePropertyChanged("DirectionAndType");
			}
		}
	}

	public Tuple<bool, X3Type> DirectionAndType => new Tuple<bool, X3Type>(IsInput, TerminalDataType);

	public string DefaultValueNumber
	{
		get
		{
			return _defaultValueNumber;
		}
		set
		{
			if (!(_defaultValueNumber == value))
			{
				_defaultValueNumber = value;
				RaisePropertyChanged("DefaultValueNumber");
			}
		}
	}

	public string Min
	{
		get
		{
			return _min;
		}
		set
		{
			if (!(_min == value))
			{
				_min = value;
				RaisePropertyChanged("Min");
				RaisePropertyChanged("Max");
			}
		}
	}

	public string Max
	{
		get
		{
			return _max;
		}
		set
		{
			if (!(_max == value))
			{
				_max = value;
				RaisePropertyChanged("Min");
				RaisePropertyChanged("Max");
			}
		}
	}

	public bool HasMaxAndMin
	{
		get
		{
			if (AdornerPopupType != MyBlockAdornerPopupType.HorizontalSlider)
			{
				return AdornerPopupType == MyBlockAdornerPopupType.VerticalSlider;
			}
			return true;
		}
	}

	public MyBlockAdornerPopupType AdornerPopupType
	{
		get
		{
			return _adornerPopupType;
		}
		set
		{
			if (_adornerPopupType != value)
			{
				_adornerPopupType = value;
				RaisePropertyChanged("AdornerPopupType");
				RaisePropertyChanged("HasMaxAndMin");
			}
		}
	}

	public bool DefaultValueBoolean
	{
		get
		{
			return _defaultValueBoolean;
		}
		set
		{
			if (_defaultValueBoolean != value)
			{
				_defaultValueBoolean = value;
				RaisePropertyChanged("DefaultValueBoolean");
			}
		}
	}

	public string DefaultValueText
	{
		get
		{
			return _defaultValueText;
		}
		set
		{
			if (!(_defaultValueText == value))
			{
				_defaultValueText = value;
				RaisePropertyChanged("DefaultValueText");
			}
		}
	}

	public string DefaultValueNumericArray
	{
		get
		{
			return _defaultValueNumericArray;
		}
		set
		{
			if (!(_defaultValueNumericArray == value))
			{
				_defaultValueNumericArray = value;
				RaisePropertyChanged("DefaultValueNumericArray");
			}
		}
	}

	public string DefaultValueBooleanArray
	{
		get
		{
			return _defaultValueBooleanArray;
		}
		set
		{
			if (!(_defaultValueBooleanArray == value))
			{
				_defaultValueBooleanArray = value;
				RaisePropertyChanged("DefaultValueBooleanArray");
			}
		}
	}

	public bool CanDelete
	{
		get
		{
			return _canDelete;
		}
		set
		{
			if (_canDelete != value)
			{
				_canDelete = value;
				RaisePropertyChanged("CanDelete");
			}
		}
	}

	public bool HasValidationError
	{
		get
		{
			return _hasValidationError;
		}
		set
		{
			if (_hasValidationError != value)
			{
				_hasValidationError = value;
				RaisePropertyChanged("HasValidationError");
			}
		}
	}

	public Uri IconUri
	{
		get
		{
			return _iconUri;
		}
		set
		{
			if (!(_iconUri == value))
			{
				_iconUri = value;
				RaisePropertyChanged("IconUri");
			}
		}
	}

	public DataItem DataItem { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public MyBlockBuilderTerminalViewModel()
	{
		CanDelete = true;
		IsInput = true;
		TerminalDataType = X3Type.X3Numeric;
		DefaultValueNumber = ConfiguredValueUtilities.GetUserValueString(0);
		Min = ConfiguredValueUtilities.GetUserValueString(-100);
		Max = ConfiguredValueUtilities.GetUserValueString(100);
		DefaultValueBoolean = false;
		DefaultValueText = "";
		DefaultValueNumericArray = Builder.UnFixArrayString(ConfiguredValueUtilities.TryGetUserValueStringFromSerializedValueString("[1,2,3]", BuiltinDataType.SingleArray1D));
		DefaultValueBooleanArray = Builder.UnFixArrayString(ConfiguredValueUtilities.TryGetUserValueStringFromSerializedValueString("[true,true,false]", BuiltinDataType.BooleanArray1D));
	}

	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
