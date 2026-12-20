using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class IntensityGraphAxisDataModel : XamlElementViewModel, IWeakEventListener
{
	private XamlElement _axisModel;

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _labelPropIdentifier = new PropertyIdentifier("Label");

	private static PropertyIdentifier _minimumPropIdentifier = new PropertyIdentifier("Minimum");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _visibilityPropIdentifier = new PropertyIdentifier("Visibility");

	private SimpleCommand _adjustScaleCommand;

	public double Minimum
	{
		get
		{
			return ((Range<double>)_axisModel.GetValueProperty(_rangePropIdentifier)).Minimum;
		}
		set
		{
			if (Minimum != value && Minimum < Maximum)
			{
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing axis minimum", TransactionPurpose.User))
				{
					_axisModel.SetValueProperty(_rangePropIdentifier, new Range<double>(value, Maximum));
					RaisePropertyChanged("Minimum");
					activeTransaction.Commit();
				}
			}
		}
	}

	public double Maximum
	{
		get
		{
			return ((Range<double>)_axisModel.GetValueProperty(_rangePropIdentifier)).Maximum;
		}
		set
		{
			if (Maximum != value && Minimum < Maximum)
			{
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing axis maximum", TransactionPurpose.User))
				{
					_axisModel.SetValueProperty(_rangePropIdentifier, new Range<double>(Minimum, value));
					RaisePropertyChanged("Maximum");
					activeTransaction.Commit();
				}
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

	public RangeAdjuster RangeAdjuster => (RangeAdjuster)_axisModel.GetValueProperty(_adjusterPropIdentifier);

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

	public bool IsNoneChecked => RangeAdjuster == RangeAdjuster.None;

	public IntensityGraphAxisDataModel(XamlElement axisModel)
		: base(axisModel)
	{
		_axisModel = axisModel;
		List<XamlElement> list = new List<XamlElement> { Model };
		PropertyChangedEventManager.AddListener(Model, this, string.Empty);
	}

	private void SetScaleAdjuster(string adjustType)
	{
		RangeAdjuster value = adjustType switch
		{
			"FitExactly" => RangeAdjuster.FitExactly, 
			"None" => RangeAdjuster.None, 
			_ => RangeAdjuster.FitLoosely, 
		};
		using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing axis properties", TransactionPurpose.User))
		{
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
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "Minimum" || e2.PropertyName == "Maximum")
			{
				RaisePropertyChanged("Range");
			}
		}
		return true;
	}
}
