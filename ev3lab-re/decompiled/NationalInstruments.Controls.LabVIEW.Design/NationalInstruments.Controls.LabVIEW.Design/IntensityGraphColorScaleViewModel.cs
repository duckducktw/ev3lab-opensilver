using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class IntensityGraphColorScaleViewModel : CollectionPropertyViewModel, IWeakEventListener
{
	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _colorScaleMarkersPropIdentifier = new PropertyIdentifier("Markers");

	private static PropertyIdentifier _rangePropertyIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _highColorPropIdentifier = new PropertyIdentifier("HighColor");

	private static PropertyIdentifier _lowColorPropIdentifier = new PropertyIdentifier("LowColor");

	private static PropertyIdentifier _valuePropIdentifier = new PropertyIdentifier("Value");

	private static PropertyIdentifier _visibilityPropIdentifier = new PropertyIdentifier("ColorScaleVisibility");

	private static PropertyIdentifier _colorPropIdentifier = new PropertyIdentifier("Color");

	private static PropertyIdentifier _colorDataScalePropIdentifier = new PropertyIdentifier("ColorDataScale");

	private static PropertyIdentifier _scaleLocationPropIdentifier = new PropertyIdentifier("Location");

	private ColorScaleModelElement _colorScaleModel;

	private ListModelElement _markersModel;

	private XamlElement _graphModel;

	private ColorScaleMarkersViewModelCollection _markersVM;

	private Brush _highBrush;

	private Brush _lowBrush;

	private Color _highColor;

	private Color _lowColor;

	private SimpleCommand _addMarkerCommand;

	private SimpleCommand _deleteCommand;

	private SimpleCommand _adjustScaleCommand;

	public Color HighColor
	{
		get
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			if (_highBrush == null)
			{
				_highBrush = (Brush)new SolidColorBrush(_highColor);
				RaisePropertyChanged("HighBrush");
			}
			ColorScaleModelElement colorScaleModelElement = _graphModel.GetReferenceProperty(_colorDataScalePropIdentifier, createIfNotExists: true) as ColorScaleModelElement;
			return (Color)colorScaleModelElement.GetValueProperty(_highColorPropIdentifier);
		}
		set
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected Obj, but got Unknown
			using (_colorScaleModel.TransactionManager.BeginAtomicAction())
			{
				using IActiveTransaction activeTransaction = _colorScaleModel.TransactionManager.BeginTransaction("editing marker color", TransactionPurpose.User);
				_highColor = value;
				ColorScaleModelElement value2 = CopyColorScale(_colorScaleModel.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true) as ListModelElement);
				_graphModel.SetValueProperty(_colorDataScalePropIdentifier, value2);
				_highBrush = (Brush)new SolidColorBrush(_highColor);
				RaisePropertyChanged("HighColor");
				RaisePropertyChanged("HighBrush");
				activeTransaction.Commit();
			}
		}
	}

	public Brush HighBrush
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			return (Brush)new SolidColorBrush(HighColor);
		}
	}

	public Color LowColor
	{
		get
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			if (_lowBrush == null)
			{
				_lowBrush = (Brush)new SolidColorBrush(_lowColor);
				RaisePropertyChanged("LowBrush");
			}
			ColorScaleModelElement colorScaleModelElement = _graphModel.GetReferenceProperty(_colorDataScalePropIdentifier, createIfNotExists: true) as ColorScaleModelElement;
			return (Color)colorScaleModelElement.GetValueProperty(_lowColorPropIdentifier);
		}
		set
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected Obj, but got Unknown
			using (_colorScaleModel.TransactionManager.BeginAtomicAction())
			{
				using IActiveTransaction activeTransaction = _colorScaleModel.TransactionManager.BeginTransaction("editing marker color", TransactionPurpose.User);
				_lowColor = value;
				ColorScaleModelElement value2 = CopyColorScale(_colorScaleModel.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true) as ListModelElement);
				_graphModel.SetValueProperty(_colorDataScalePropIdentifier, value2);
				RaisePropertyChanged("LowColor");
				_lowBrush = (Brush)new SolidColorBrush(_lowColor);
				RaisePropertyChanged("LowBrush");
				activeTransaction.Commit();
			}
		}
	}

	public Brush LowBrush
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			return (Brush)new SolidColorBrush(LowColor);
		}
	}

	public ColorScaleModelElement ColorScaleModel => _colorScaleModel;

	public Visibility Visible
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (_graphModel != null)
			{
				return (Visibility)_graphModel.GetValueProperty(_visibilityPropIdentifier);
			}
			return (Visibility)0;
		}
		set
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (_graphModel != null)
			{
				using (IActiveTransaction activeTransaction = _graphModel.TransactionManager.BeginTransaction("editing axis visibility", TransactionPurpose.User))
				{
					_graphModel.SetValueProperty(_visibilityPropIdentifier, value);
					RaisePropertyChanged("Visible");
					activeTransaction.Commit();
				}
			}
		}
	}

	public ICommand AddMarkerCommand
	{
		get
		{
			if (_addMarkerCommand == null)
			{
				_addMarkerCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					AddNewColorScaleMarker();
				});
			}
			return _addMarkerCommand;
		}
	}

	public new ICommand DeleteCommand
	{
		get
		{
			if (_deleteCommand == null)
			{
				_deleteCommand = new SimpleCommand((object c) => CheckForDelete(), (object c) =>
				{
					RemoveColorScaleMarker();
				});
			}
			return _deleteCommand;
		}
	}

	public ICommand AdjustScaleCommand
	{
		get
		{
			if (_adjustScaleCommand == null)
			{
				_adjustScaleCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					SetScaleAdjuster((string)c);
				});
			}
			return _adjustScaleCommand;
		}
	}

	public bool IsFitLooselyChecked
	{
		get
		{
			RangeAdjuster rangeAdjuster = ColorScaleModel.GetValueProperty(_adjusterPropIdentifier) as RangeAdjuster;
			return rangeAdjuster == RangeAdjuster.FitLoosely;
		}
	}

	public bool IsFitExactlyChecked
	{
		get
		{
			RangeAdjuster rangeAdjuster = ColorScaleModel.GetValueProperty(_adjusterPropIdentifier) as RangeAdjuster;
			return rangeAdjuster == RangeAdjuster.FitExactly;
		}
	}

	public bool IsNoneChecked
	{
		get
		{
			RangeAdjuster rangeAdjuster = ColorScaleModel.GetValueProperty(_adjusterPropIdentifier) as RangeAdjuster;
			return rangeAdjuster == RangeAdjuster.None;
		}
	}

	public IntensityGraphColorScaleViewModel(XamlElement element)
		: base(element, _colorScaleMarkersPropIdentifier)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_colorScaleModel = element as ColorScaleModelElement;
		_lowColor = (Color)_colorScaleModel.GetValueProperty(_lowColorPropIdentifier);
		_highColor = (Color)_colorScaleModel.GetValueProperty(_highColorPropIdentifier);
		_graphModel = _colorScaleModel.OwningXamlElement;
		_markersModel = _colorScaleModel.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true) as ListModelElement;
		PropertyChangedEventManager.RemoveListener(_colorScaleModel, this, string.Empty);
		PropertyChangedEventManager.AddListener(_colorScaleModel, this, string.Empty);
		((SimpleCommand)DeleteCommand).InvalidateCanExecute();
	}

	protected override XamlElementViewModelCollection CreateViewModelCollection(ListModelElement source)
	{
		_markersVM = new ColorScaleMarkersViewModelCollection(this, source);
		return _markersVM;
	}

	protected override void OnCollectionItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionItemsChanged(sender, e);
	}

	protected override XamlElementViewModel GetSelectedViewModel()
	{
		if (_colorScaleModel.SelectedMarker == null)
		{
			return null;
		}
		return Collection.FirstOrDefault((XamlElementViewModel vm) => object.ReferenceEquals(vm.Model, _colorScaleModel.SelectedMarker));
	}

	protected override void SetSelectedViewModel(XamlElementViewModel selectedItem)
	{
		if (selectedItem == null)
		{
			_colorScaleModel.SelectedMarker = null;
			return;
		}
		_colorScaleModel.SelectedMarker = selectedItem.Model;
		((SimpleCommand)DeleteCommand).InvalidateCanExecute();
	}

	private ColorScaleModelElement CopyColorScale(ListModelElement markersModel)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		ColorScaleModelElement colorScaleModelElement = CopyColorScale();
		ColorScaleMarkerCollection colorScaleMarkerCollection = new ColorScaleMarkerCollection();
		ColorScaleMarkerCollection colorScaleMarkerCollection2 = new ColorScaleMarkerCollection();
		foreach (XamlElement item in markersModel)
		{
			colorScaleMarkerCollection.Add(item.ProxiedObject as ColorScaleMarker);
		}
		colorScaleMarkerCollection2.AddRange(colorScaleMarkerCollection.OrderBy((ColorScaleMarker marker) => marker.Value));
		ListModelElement listModelElement = colorScaleModelElement.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true) as ListModelElement;
		XamlElementFactory exportedValue = _graphModel.Host.GetExportedValue<XamlElementFactory>();
		for (int num = 0; num < markersModel.Count; num++)
		{
			XamlElement xamlElement = exportedValue.FromType(typeof(ColorScaleMarker), new object[0]);
			xamlElement.SetValueProperty(_valuePropIdentifier, colorScaleMarkerCollection2[num].Value, useTransactions: false);
			xamlElement.SetValueProperty(_colorPropIdentifier, colorScaleMarkerCollection2[num].Color, useTransactions: false);
			listModelElement.Add(xamlElement);
		}
		return colorScaleModelElement;
	}

	private ColorScaleModelElement CopyColorScale()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		XamlElementFactory exportedValue = _graphModel.Host.GetExportedValue<XamlElementFactory>();
		ColorScaleModelElement colorScaleModelElement = exportedValue.FromType(typeof(ColorDataScale), new object[0]) as ColorScaleModelElement;
		colorScaleModelElement.SetValueProperty(_highColorPropIdentifier, _highColor, useTransactions: false);
		colorScaleModelElement.SetValueProperty(_lowColorPropIdentifier, _lowColor, useTransactions: false);
		colorScaleModelElement.SetValueProperty(_rangePropertyIdentifier, _colorScaleModel.GetValueProperty(_rangePropertyIdentifier), useTransactions: false);
		colorScaleModelElement.SetValueProperty(_adjusterPropIdentifier, _colorScaleModel.GetValueProperty(_adjusterPropIdentifier), useTransactions: false);
		colorScaleModelElement.SetValueProperty(_scaleLocationPropIdentifier, RelativeLocation.Far);
		return colorScaleModelElement;
	}

	public void ColorScaleMarkerChanged(ListModelElement markersModel, XamlElement markerModel, ColorScaleMarker newMarker)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		XamlElementFactory exportedValue = _graphModel.Host.GetExportedValue<XamlElementFactory>();
		ListModelElement markerCollectionCopy = GetMarkerCollectionCopy();
		for (int i = 0; i < markersModel.Count; i++)
		{
			XamlElement xamlElement = exportedValue.FromType(typeof(ColorScaleMarker), new object[0]);
			if (object.ReferenceEquals(markerModel, markersModel[i]))
			{
				xamlElement.SetValueProperty(_valuePropIdentifier, newMarker.Value, useTransactions: false);
				xamlElement.SetValueProperty(_colorPropIdentifier, newMarker.Color, useTransactions: false);
			}
			else
			{
				xamlElement.SetValueProperty(_valuePropIdentifier, markersModel[i].GetValueProperty(_valuePropIdentifier), useTransactions: false);
				xamlElement.SetValueProperty(_colorPropIdentifier, markersModel[i].GetValueProperty(_colorPropIdentifier), useTransactions: false);
			}
			markerCollectionCopy[i] = xamlElement;
		}
		ColorScaleModelElement value = CopyColorScale(markerCollectionCopy);
		_graphModel.SetValueProperty(_colorDataScalePropIdentifier, value);
	}

	public new bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		bool result = base.ReceiveWeakEvent(managerType, sender, e);
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedMarker")
			{
				OnSelectedItemChanged();
			}
			else if (e2.PropertyName == "LowColor")
			{
				RaisePropertyChanged("LowColor");
				_lowBrush = (Brush)new SolidColorBrush(LowColor);
				RaisePropertyChanged("LowBrush");
			}
			else if (e2.PropertyName == "HighColor")
			{
				RaisePropertyChanged("HighColor");
				_highBrush = (Brush)new SolidColorBrush(HighColor);
				RaisePropertyChanged("HighBrush");
			}
			result = true;
		}
		return result;
	}

	protected override void SetSelectedIndex(int selectedIndex)
	{
		ListModelElement listModelElement = (ListModelElement)_colorScaleModel.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true);
		if (selectedIndex >= 0 && selectedIndex < listModelElement.Count)
		{
			_colorScaleModel.SelectedMarker = listModelElement[selectedIndex];
		}
	}

	internal void SortMarkers(XamlElement markerModel)
	{
		ColorScaleMarkerCollection source = _colorScaleModel.GetValueProperty(_colorScaleMarkersPropIdentifier) as ColorScaleMarkerCollection;
		ColorScaleMarkerCollection colorScaleMarkerCollection = new ColorScaleMarkerCollection();
		colorScaleMarkerCollection.AddRange(source.OrderBy((ColorScaleMarker marker) => marker.Value));
		((ColorScaleMarkersViewModelCollection)Collection).OrderMarkers();
		int selectedIndex = colorScaleMarkerCollection.FindIndex((ColorScaleMarker marker) => marker.Value == ((ColorScaleMarker)markerModel.ProxiedObject).Value);
		SelectedIndex = selectedIndex;
	}

	private bool CheckForDelete()
	{
		ColorScaleModelElement colorScaleModelElement = _graphModel.GetReferenceProperty(_colorDataScalePropIdentifier, createIfNotExists: true) as ColorScaleModelElement;
		if (colorScaleModelElement.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true) is ListModelElement { Count: >2 })
		{
			if (SelectedItem == null)
			{
				SetSelectedIndex(0);
			}
			return true;
		}
		return false;
	}

	private void SetScaleAdjuster(string adjustType)
	{
		RangeAdjuster value = adjustType switch
		{
			"FitExactly" => RangeAdjuster.FitExactly, 
			"None" => RangeAdjuster.None, 
			_ => RangeAdjuster.FitLoosely, 
		};
		if (ColorScaleModel.TransactionManager != null)
		{
			using IActiveTransaction activeTransaction = ColorScaleModel.TransactionManager.BeginTransaction("Begin transaction for changing axis properties", TransactionPurpose.User);
			ColorScaleModel.SetValueProperty(_adjusterPropIdentifier, value);
			activeTransaction.Commit();
		}
		RaisePropertyChanged("IsFitLooselyChecked");
		RaisePropertyChanged("IsFitExactlyChecked");
		RaisePropertyChanged("IsNoneChecked");
	}

	private void RemoveColorScaleMarker()
	{
		int selectedIndex = SelectedIndex;
		ListModelElement markerCollectionCopy = GetMarkerCollectionCopy();
		markerCollectionCopy.RemoveAt(selectedIndex);
		ColorScaleModelElement value = CopyColorScale(markerCollectionCopy);
		if (ColorScaleModel.TransactionManager != null)
		{
			using (IActiveTransaction activeTransaction = ColorScaleModel.TransactionManager.BeginTransaction("Begin transaction for removing marker", TransactionPurpose.User))
			{
				_graphModel.SetValueProperty(_colorDataScalePropIdentifier, value);
				activeTransaction.Commit();
			}
		}
	}

	private void AddNewColorScaleMarker()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double value = 0.0;
		if (_colorScaleModel.ProxiedObject is ColorDataScale { Markers: not null } colorDataScale && colorDataScale.Markers.Count > 0)
		{
			if (colorDataScale.Markers.Count >= 2)
			{
				num = colorDataScale.Markers[1].Value - colorDataScale.Markers[0].Value;
			}
			value = colorDataScale.Markers[colorDataScale.Markers.Count - 1].Value + num;
		}
		ColorScaleMarker o = new ColorScaleMarker(value, Colors.White);
		XamlElementFactory exportedValue = _graphModel.Host.GetExportedValue<XamlElementFactory>();
		XamlElement item = exportedValue.CreateModelElement(o);
		ListModelElement markerCollectionCopy = GetMarkerCollectionCopy();
		markerCollectionCopy.Add(item);
		ColorScaleModelElement value2 = CopyColorScale(markerCollectionCopy);
		if (ColorScaleModel.TransactionManager != null)
		{
			using (IActiveTransaction activeTransaction = ColorScaleModel.TransactionManager.BeginTransaction("Begin transaction for adding marker", TransactionPurpose.User))
			{
				_graphModel.SetValueProperty(_colorDataScalePropIdentifier, value2);
				activeTransaction.Commit();
			}
		}
	}

	private ListModelElement GetMarkerCollectionCopy()
	{
		XamlElementFactory exportedValue = _graphModel.Host.GetExportedValue<XamlElementFactory>();
		ListModelElement listModelElement = exportedValue.FromType(typeof(ColorScaleMarkerCollection), new object[0]) as ListModelElement;
		ListModelElement listModelElement2 = _colorScaleModel.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true) as ListModelElement;
		foreach (XamlElement item in listModelElement2)
		{
			XamlElement xamlElement = exportedValue.FromType(typeof(ColorScaleMarker), new object[0]);
			xamlElement.SetValueProperty(_valuePropIdentifier, item.GetValueProperty(_valuePropIdentifier), useTransactions: false);
			xamlElement.SetValueProperty(_colorPropIdentifier, item.GetValueProperty(_colorPropIdentifier), useTransactions: false);
			listModelElement.Add(xamlElement);
		}
		return listModelElement;
	}
}
