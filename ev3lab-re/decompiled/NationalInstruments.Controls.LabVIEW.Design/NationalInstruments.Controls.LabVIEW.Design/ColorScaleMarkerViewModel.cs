using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class ColorScaleMarkerViewModel : XamlElementViewModel, IWeakEventListener
{
	private ColorScaleMarkersViewModelCollection _owningCollection;

	private IntensityGraphColorScaleViewModel _colorScaleVM;

	private ListModelElement _markersModel;

	private static PropertyIdentifier _valuePropIdentifier = new PropertyIdentifier("Value");

	private static PropertyIdentifier _colorPropIdentifier = new PropertyIdentifier("Color");

	private static PropertyIdentifier _colorScaleMarkersPropIdentifier = new PropertyIdentifier("Markers");

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private Brush _brush;

	private Color _color;

	private ColorScaleMarkersViewModelCollection OwningCollection => _owningCollection;

	public double Value
	{
		get
		{
			return (double)Model.GetValueProperty(_valuePropIdentifier);
		}
		set
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			_ = (Range<double>)_colorScaleVM.ColorScaleModel.GetValueProperty(new PropertyIdentifier("Range"));
			using (Model.TransactionManager.BeginAtomicAction())
			{
				using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing marker value", TransactionPurpose.User);
				_colorScaleVM.ColorScaleMarkerChanged(_markersModel, Model, new ColorScaleMarker(value, Color));
				RaisePropertyChanged("Value");
				activeTransaction.Commit();
			}
		}
	}

	public Color Color
	{
		get
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			if (_brush == null)
			{
				_brush = (Brush)new SolidColorBrush(_color);
				RaisePropertyChanged("Brush");
			}
			return (Color)Model.GetValueProperty(_colorPropIdentifier);
		}
		set
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			using (Model.TransactionManager.BeginAtomicAction())
			{
				using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing marker color", TransactionPurpose.User);
				_color = value;
				_colorScaleVM.ColorScaleMarkerChanged(_markersModel, Model, new ColorScaleMarker(Value, _color));
				RaisePropertyChanged("Brush");
				activeTransaction.Commit();
			}
		}
	}

	public Brush Brush
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			return (Brush)new SolidColorBrush(Color);
		}
	}

	public ColorScaleMarkerViewModel(ColorScaleMarkersViewModelCollection owner, XamlElement element, ListModelElement source)
		: base(element)
	{
		_owningCollection = owner;
		_colorScaleVM = _owningCollection.Owner as IntensityGraphColorScaleViewModel;
		_markersModel = source;
		element.Verify((object)element.ReflectedType == typeof(ColorScaleMarker), ExceptionGenerator.Argument, "element");
		PropertyChangedEventManager.RemoveListener(element, this, "Value");
		PropertyChangedEventManager.RemoveListener(element, this, "Color");
		PropertyChangedEventManager.AddListener(element, this, "Value");
		PropertyChangedEventManager.AddListener(element, this, "Color");
	}

	protected override void RegisterForModelChanges()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		base.RegisterForModelChanges();
		_color = (Color)Model.GetValueProperty(_colorPropIdentifier);
	}

	public void SetValue(double value)
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Changing color scale value property", TransactionPurpose.User);
		Model.SetValueProperty(_valuePropIdentifier, value);
		activeTransaction.Commit();
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "Color")
			{
				RaisePropertyChanged("Color");
				_brush = (Brush)new SolidColorBrush(Color);
				RaisePropertyChanged("Brush");
			}
			else if (e2.PropertyName == "Value")
			{
				Range<double> range = (Range<double>)_colorScaleVM.ColorScaleModel.GetValueProperty(new PropertyIdentifier("Range"));
				List<double> list = new List<double>();
				foreach (XamlElement item in _markersModel)
				{
					list.Add((double)item.GetValueProperty(_valuePropIdentifier));
				}
				double num = list.Min();
				double num2 = list.Max();
				if (num != range.Minimum || num2 != range.Maximum)
				{
					_colorScaleVM.ColorScaleModel.SetValueProperty(_rangePropIdentifier, new Range<double>(num, num2), useTransactions: false);
				}
				RaisePropertyChanged("Value");
			}
		}
		return result;
	}
}
