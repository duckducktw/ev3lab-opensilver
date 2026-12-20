using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class AxisViewModel : XamlElementViewModel, IWeakEventListener
{
	private GraphAxesViewModel _graphAxesModel;

	private static PropertyIdentifier _scaleKindPropIdentifier = new PropertyIdentifier("ScaleKind");

	private static PropertyIdentifier _majDivisionPropIdentifier = new PropertyIdentifier("MajorDivisions");

	private static PropertyIdentifier _majGridLinesPropIdentifier = new PropertyIdentifier("MajorGridLines");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _locationPropIdentifier = new PropertyIdentifier("Location");

	private static PropertyIdentifier _orientationPropIdentifier = new PropertyIdentifier("Orientation");

	private static PropertyIdentifier _labelPropIdentifier = new PropertyIdentifier("Label");

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static PropertyIdentifier _strokePropertyIdentifier = new PropertyIdentifier("Stroke");

	private static PropertyIdentifier _tickBrushPropIdentifier = new PropertyIdentifier("TickBrush");

	private static PropertyIdentifier _plotsPropIdentifier = new PropertyIdentifier("Plots");

	private static PropertyIdentifier _countPropIdentifier = new PropertyIdentifier("Count");

	private static PropertyIdentifier _tickThicknessPropIdentifier = new PropertyIdentifier("TickThickness");

	private static PropertyIdentifier _tickLengthPropIdentifier = new PropertyIdentifier("TickLength");

	private static PropertyIdentifier _visibilityPropIdentifier = new PropertyIdentifier("Visibility");

	private AxisViewModelCollection _owningCollection;

	private SimpleCommand _adjustScaleCommand;

	private AxisViewModelCollection OwningCollection => _owningCollection;

	public double Maximum
	{
		get
		{
			return ((Range<double>)Model.GetValueProperty(_rangePropIdentifier)).Maximum;
		}
		set
		{
			if (Maximum != value && Maximum > Minimum)
			{
				_graphAxesModel.ModifySelectedAxisRange(new Range<double>(Minimum, value));
			}
		}
	}

	public double Minimum
	{
		get
		{
			return ((Range<double>)Model.GetValueProperty(_rangePropIdentifier)).Minimum;
		}
		set
		{
			if (Minimum != value && Minimum < Maximum)
			{
				_graphAxesModel.ModifySelectedAxisRange(new Range<double>(value, Maximum));
			}
		}
	}

	public string Label
	{
		get
		{
			return Model.GetValueProperty(_labelPropIdentifier) as string;
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing axis label", TransactionPurpose.User);
			Model.SetValueProperty(_labelPropIdentifier, value);
			RaisePropertyChanged("Label");
			activeTransaction.Commit();
		}
	}

	public Visibility Visible
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)Model.GetValueProperty(_visibilityPropIdentifier);
		}
		set
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing axis visibility", TransactionPurpose.User);
			Model.SetValueProperty(_visibilityPropIdentifier, value);
			RaisePropertyChanged("Visible");
			activeTransaction.Commit();
		}
	}

	public RangeScaleKind ScaleKind => (RangeScaleKind)Model.GetValueProperty(_scaleKindPropIdentifier);

	public Orientation Orientation
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)Model.GetValueProperty(_orientationPropIdentifier);
		}
	}

	public RangeAdjuster RangeAdjuster => (RangeAdjuster)Model.GetValueProperty(_adjusterPropIdentifier);

	public RelativeLocation Location
	{
		get
		{
			return (RelativeLocation)Model.GetValueProperty(_locationPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing axis location", TransactionPurpose.User);
			Model.SetValueProperty(_locationPropIdentifier, value);
			activeTransaction.Commit();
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

	public bool IsFitLooselyChecked => RangeAdjuster == RangeAdjuster.FitLoosely;

	public bool IsFitExactlyChecked => RangeAdjuster == RangeAdjuster.FitExactly;

	public bool IsChartChecked => RangeAdjuster == RangeAdjuster.ContinuousChart;

	public bool IsNoneChecked => RangeAdjuster == RangeAdjuster.None;

	public AxisViewModel(AxisViewModelCollection owner, XamlElement element)
		: base(element)
	{
		_owningCollection = owner;
		_graphAxesModel = _owningCollection.Owner as GraphAxesViewModel;
		element.Verify((object)element.ReflectedType == typeof(DoubleAxis), ExceptionGenerator.Argument, "element");
		PropertyChangedEventManager.RemoveListener(element, this, string.Empty);
		PropertyChangedEventManager.AddListener(element, this, string.Empty);
	}

	protected override void RegisterForModelChanges()
	{
		base.RegisterForModelChanges();
	}

	private void SetScaleAdjuster(string adjustType)
	{
		RangeAdjuster value = adjustType switch
		{
			"FitExactly" => RangeAdjuster.FitExactly, 
			"ContinuousChart" => RangeAdjuster.ContinuousChart, 
			"None" => RangeAdjuster.None, 
			_ => RangeAdjuster.FitLoosely, 
		};
		if (Model.TransactionManager != null)
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing axis properties", TransactionPurpose.User);
			Model.SetValueProperty(_adjusterPropIdentifier, value);
			activeTransaction.Commit();
		}
		RaisePropertyChanged("IsFitLooselyChecked");
		RaisePropertyChanged("IsFitExactlyChecked");
		RaisePropertyChanged("IsChartChecked");
		RaisePropertyChanged("IsNoneChecked");
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "Range")
			{
				RaisePropertyChanged("Maximum");
				RaisePropertyChanged("Minimum");
			}
			else if (e2.PropertyName == "Adjuster")
			{
				RaisePropertyChanged("IsFitLooselyChecked");
				RaisePropertyChanged("IsFitExactlyChecked");
				RaisePropertyChanged("IsChartChecked");
				RaisePropertyChanged("IsNoneChecked");
			}
		}
		return result;
	}
}
