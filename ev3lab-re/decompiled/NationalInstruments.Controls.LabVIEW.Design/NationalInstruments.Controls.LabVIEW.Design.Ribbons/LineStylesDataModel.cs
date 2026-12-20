using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Adorners;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class LineStylesDataModel : INotifyPropertyChanged, IWeakEventListener
{
	private static PropertyIdentifier _strokeId = new PropertyIdentifier("Stroke");

	private static PropertyIdentifier _fillId = new PropertyIdentifier("Fill");

	private static PropertyIdentifier _opacityId = new PropertyIdentifier("Opacity");

	private static PropertyIdentifier _widthId = new PropertyIdentifier("Width");

	private static PropertyIdentifier _heightId = new PropertyIdentifier("Height");

	private static PropertyIdentifier _completePieId = new PropertyIdentifier("CompletePie");

	private static PropertyIdentifier _lineWeightId = new PropertyIdentifier("StrokeThickness");

	private static PropertyIdentifier _lineDashesId = new PropertyIdentifier("StrokeDashArray");

	private readonly PropertyIdentifierDataModel _strokeDataModel;

	private readonly PropertyIdentifierDataModel _fillDataModel;

	private readonly PropertyIdentifierDataModel _opacityDataModel;

	private readonly PropertyIdentifierDataModel _widthDataModel;

	private readonly PropertyIdentifierDataModel _heightDataModel;

	private readonly PropertyIdentifierDataModel _completePieDataModel;

	private readonly PropertyIdentifierDataModel _lineWeightDataModel;

	private readonly PropertyIdentifierDataModel _lineDashDataModel;

	private XamlElement[] _sources;

	private bool _inUpdate;

	private bool _showWidthAndHeight;

	private static Brush _lastFillBrush = (Brush)(object)Brushes.White;

	private static Brush _lastStrokeBrush = (Brush)(object)Brushes.White;

	private SimpleCommand _setRecentFillAction;

	private SimpleCommand _setRecentStrokeAction;

	private SimpleCommand _setLineWeight;

	private SimpleCommand _setLineDashes;

	public Brush Stroke
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			if (_strokeDataModel != null)
			{
				return (Brush)_strokeDataModel.Value;
			}
			return null;
		}
		set
		{
			_strokeDataModel.Value = value;
			LastStrokeBrush = value;
		}
	}

	public Brush Fill
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			if (_fillDataModel != null)
			{
				return (Brush)_fillDataModel.Value;
			}
			return null;
		}
		set
		{
			_fillDataModel.Value = value;
			LastFillBrush = value;
		}
	}

	public Brush LastFillBrush
	{
		get
		{
			return _lastFillBrush;
		}
		set
		{
			_lastFillBrush = value;
			RaisePropertyChanged("LastFillBrush");
		}
	}

	public Brush LastStrokeBrush
	{
		get
		{
			return _lastStrokeBrush;
		}
		set
		{
			_lastStrokeBrush = value;
			RaisePropertyChanged("LastStrokeBrush");
		}
	}

	public double? Opacity
	{
		get
		{
			if (_opacityDataModel != null)
			{
				return (double?)_opacityDataModel.Value;
			}
			return null;
		}
		set
		{
			_opacityDataModel.Value = value.Value;
		}
	}

	public double? Width
	{
		get
		{
			if (_widthDataModel != null)
			{
				return (double?)_widthDataModel.Value;
			}
			return null;
		}
		set
		{
			_widthDataModel.Value = value.Value;
		}
	}

	public Visibility WidthVisibility
	{
		get
		{
			if (_showWidthAndHeight)
			{
				return (Visibility)0;
			}
			return (Visibility)1;
		}
	}

	public double? Height
	{
		get
		{
			if (_heightDataModel != null)
			{
				return (double?)_heightDataModel.Value;
			}
			return null;
		}
		set
		{
			_heightDataModel.Value = value.Value;
		}
	}

	public Visibility HeightVisibility
	{
		get
		{
			if (_showWidthAndHeight)
			{
				return (Visibility)0;
			}
			return (Visibility)1;
		}
	}

	public bool? CompletePie
	{
		get
		{
			if (_completePieDataModel != null)
			{
				return (bool?)_completePieDataModel.Value;
			}
			return null;
		}
		set
		{
			_completePieDataModel.Value = value.Value;
		}
	}

	public ICommand SetRecentFillAction
	{
		get
		{
			if (_setRecentFillAction == null)
			{
				_setRecentFillAction = new SimpleCommand(SetRecentFill);
			}
			return _setRecentFillAction;
		}
	}

	public ICommand SetRecentStrokeAction
	{
		get
		{
			if (_setRecentStrokeAction == null)
			{
				_setRecentStrokeAction = new SimpleCommand(SetRecentStroke);
			}
			return _setRecentStrokeAction;
		}
	}

	public double? LineWeight
	{
		get
		{
			if (_lineWeightDataModel != null)
			{
				return (double?)_lineWeightDataModel.Value;
			}
			return null;
		}
		set
		{
			_lineWeightDataModel.Value = value.Value;
		}
	}

	public bool IsLineWeightQuarterPoint => LineWeight == 0.25;

	public bool IsLineWeightHalfPoint => LineWeight == 0.5;

	public bool IsLineWeightOnePoint => LineWeight == 1.0;

	public bool IsLineWeightTwoPoint => LineWeight == 2.0;

	public bool IsLineWeightFourPoint => LineWeight == 4.0;

	public bool IsLineWeightEightPoint => LineWeight == 8.0;

	public ICommand SetLineWeight
	{
		get
		{
			if (_setLineWeight == null)
			{
				_setLineWeight = new SimpleCommand((object parameter) =>
				{
					LineWeight = (double)parameter;
				});
			}
			return _setLineWeight;
		}
	}

	public LineDashes? LineDashStyle
	{
		get
		{
			return (LineDashes?)_lineDashDataModel.Value;
		}
		set
		{
			_lineDashDataModel.Value = value.Value;
		}
	}

	public ICommand SetLineDashes
	{
		get
		{
			if (_setLineDashes == null)
			{
				_setLineDashes = new SimpleCommand((object parameter) =>
				{
					LineDashStyle = (LineDashes)parameter;
				});
			}
			return _setLineDashes;
		}
	}

	public bool IsLineSolid => LineDashStyle == LineDashes.Solid;

	public bool IsLineDash => LineDashStyle == LineDashes.Dash;

	public bool IsLineMediumDash => LineDashStyle == LineDashes.MediumDash;

	public bool IsLineMediumDashDot => LineDashStyle == LineDashes.MediumDashDot;

	public bool IsLineLongDash => LineDashStyle == LineDashes.LongDash;

	public bool IsLineLongDashDot => LineDashStyle == LineDashes.LongDashDot;

	public bool IsLineLongDashDotDot => LineDashStyle == LineDashes.LongDashDotDot;

	public event PropertyChangedEventHandler PropertyChanged;

	public LineStylesDataModel(IEnumerable<XamlElement> elements)
	{
		_sources = elements.ToArray();
		_strokeDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _strokeId, OnSourcePropertyChanged);
		_fillDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _fillId, OnSourcePropertyChanged);
		_opacityDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _opacityId, OnSourcePropertyChanged);
		if (elements.All((XamlElement e) => (bool)e.GetValueProperty(new PropertyIdentifier("NoPointEdit", typeof(PolyLineAdorner))) || (object)e.ReflectedType == typeof(Ellipse) || (object)e.ReflectedType == typeof(Rectangle)))
		{
			_widthDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _widthId, OnSourcePropertyChanged);
			_heightDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _heightId, OnSourcePropertyChanged);
			_showWidthAndHeight = true;
		}
		if ((object)elements.First().ReflectedType == typeof(LVArc))
		{
			_completePieDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _completePieId, OnSourcePropertyChanged);
		}
		_lineWeightDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _lineWeightId, OnSourcePropertyChanged);
		_lineDashDataModel = LineDashDataModel.GetCreator().AttemptToCreate(elements, _lineDashesId, OnSourcePropertyChanged);
		elements.ForEach((XamlElement element) =>
		{
			PropertyChangedEventManager.AddListener(element, this, "Bindings");
		});
	}

	private void OnSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_inUpdate)
		{
			RaiseAllPropertiesChanged();
		}
	}

	private void RaiseAllPropertiesChanged()
	{
		RaisePropertyChanged("Stroke");
		RaisePropertyChanged("Fill");
		RaisePropertyChanged("Opacity");
		RaisePropertyChanged("Width");
		RaisePropertyChanged("Height");
		RaisePropertyChanged("CompletePie");
		RaisePropertyChanged("LineWeight");
		RaisePropertyChanged("IsLineWeightQuarterPoint");
		RaisePropertyChanged("IsLineWeightHalfPoint");
		RaisePropertyChanged("IsLineWeightOnePoint");
		RaisePropertyChanged("IsLineWeightTwoPoint");
		RaisePropertyChanged("IsLineWeightFourPoint");
		RaisePropertyChanged("IsLineWeightEightPoint");
		RaisePropertyChanged("LineDashStyle");
		RaisePropertyChanged("IsLineSolid");
		RaisePropertyChanged("IsLineDash");
		RaisePropertyChanged("IsLineMediumDash");
		RaisePropertyChanged("IsLineMediumDashDot");
		RaisePropertyChanged("IsLineLongDash");
		RaisePropertyChanged("IsLineLongDashDot");
		RaisePropertyChanged("IsLineLongDashDotDot");
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			_ = (PropertyChangedEventArgs)e;
			if (!_inUpdate)
			{
				RaiseAllPropertiesChanged();
			}
			return true;
		}
		return false;
	}

	private void SetRecentFill(object parameter)
	{
		Fill = _lastFillBrush;
	}

	private void SetRecentStroke(object parameter)
	{
		Stroke = _lastStrokeBrush;
	}

	private void RaisePropertyChanged(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}
}
