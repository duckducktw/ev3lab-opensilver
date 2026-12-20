using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class ArrayConstantViewModel : ElementBoundsViewModel
{
	private ObservableCollection<ArrayElementDisplayableItem> _visibleArrayElements = new ObservableCollection<ArrayElementDisplayableItem>();

	private static readonly SolidColorBrush _grayBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)204, (byte)204, (byte)204));

	private static readonly SolidColorBrush _whiteBrush = Brushes.White;

	private static readonly ArrayElementDisplayableItem _unsetArrayElement = new ArrayElementDisplayableItem(string.Empty, (Brush)(object)_grayBrush);

	private static readonly ArrayElementDisplayableItem _emptyStringArrayElement = new ArrayElementDisplayableItem(string.Empty, (Brush)(object)_whiteBrush);

	public IEnumerable<ArrayElementDisplayableItem> VisibleArrayElements => _visibleArrayElements;

	public Literal Model => (Literal)Element;

	public int ArrayLength
	{
		get
		{
			if (Model.Data is Array array)
			{
				return array.GetLength(0);
			}
			return 0;
		}
	}

	public ArrayConstantViewModel(Element element)
		: base(element)
	{
		UpdateVisibleArrayElementsProperty();
	}

	public bool ConvertStringAndSetValue(string s, int index)
	{
		if (string.IsNullOrEmpty(s) && Model.GetArrayDataForCell(index) == null)
		{
			return false;
		}
		bool flag = Model.SetArrayDataFromUserText(s, index);
		if (flag)
		{
			UpdateVisibleArrayElementsProperty();
		}
		return flag;
	}

	public void DeleteElement(int index)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Delete Element", TransactionPurpose.User);
		if (index >= 0 && index < ArrayLength)
		{
			Model.DeleteElement(index);
		}
		activeTransaction.Commit();
	}

	public void AddElement(int index)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add Element", TransactionPurpose.User);
		Model.AddElement(index);
		activeTransaction.Commit();
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Height" || propertyName == "Data")
		{
			UpdateVisibleArrayElementsProperty();
		}
	}

	private void UpdateVisibleArrayElementsProperty()
	{
		if (!Model.DataType.IsArray)
		{
			return;
		}
		Array array = Model.Data as Array;
		int num = (int)(Model.Height / 14.0);
		int arrayLength = ArrayLength;
		int rank = array.Rank;
		while (_visibleArrayElements.Count > num)
		{
			_visibleArrayElements.RemoveAt(_visibleArrayElements.Count - 1);
		}
		for (int i = 0; i < num; i++)
		{
			if (i < _visibleArrayElements.Count)
			{
				if (rank != 1 || i >= arrayLength)
				{
					if (_visibleArrayElements[i] != _unsetArrayElement)
					{
						_visibleArrayElements[i] = _unsetArrayElement;
					}
					continue;
				}
				object value = array.GetValue(i);
				if (value != null && !string.IsNullOrEmpty(value.ToString()))
				{
					if (!value.ToString().Equals(_visibleArrayElements[i].TextToDisplay))
					{
						_visibleArrayElements[i] = new ArrayElementDisplayableItem(value.ToString(), (Brush)(object)_whiteBrush);
					}
				}
				else if (_visibleArrayElements[i] != _emptyStringArrayElement)
				{
					_visibleArrayElements[i] = _emptyStringArrayElement;
				}
			}
			else if (rank != 1 || i >= arrayLength)
			{
				_visibleArrayElements.Add(_unsetArrayElement);
			}
			else
			{
				object value2 = array.GetValue(i);
				if (value2 != null && !string.IsNullOrEmpty(value2.ToString()))
				{
					_visibleArrayElements.Add(new ArrayElementDisplayableItem(value2.ToString(), (Brush)(object)_whiteBrush));
				}
				else
				{
					_visibleArrayElements.Add(_emptyStringArrayElement);
				}
			}
		}
	}

	static ArrayConstantViewModel()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
	}
}
