using System.ComponentModel;
using System.Linq;
using System.Windows.Media;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class RangeCursorData : INotifyPropertyChanged
{
	private const string ColorPropertyName = "Color";

	private const string NamePropertyName = "Name";

	private const string MinPropertyName = "Min";

	private const string MaxPropertyName = "Max";

	private const string MeanPropertyName = "Mean";

	private const string MedianPropertyName = "Median";

	private const string StdDeviationPropertyName = "StdDeviation";

	private const string IntegralPropertyName = "Integral";

	private const string RangeMinXValuePropertyName = "RangeMinXValue";

	private const string RangeMaxXValuePropertyName = "RangeMaxXValue";

	private const string CurveFitPropertyName = "CurveFit";

	private const string CurveFitEquationPropertyName = "CurveFitEquation";

	private SolidColorBrush _color;

	private string _name;

	private string _min;

	private string _max;

	private string _mean;

	private string _median;

	private string _stdDeviation;

	private string _integral;

	private double _rangeMinXValue;

	private double _rangeMaxXValue;

	private DatalogCurveFit _curveFit;

	private string _curveFitEquation;

	public DatalogDataSetViewModel DatasetViewModel { get; set; }

	public DataLogExperimentViewModel ExperimentViewModel { get; set; }

	public DatalogRangeCursor CursorViewModel { get; set; }

	public string DatasetID => DatasetViewModel.ID;

	public SolidColorBrush Color
	{
		get
		{
			return _color;
		}
		set
		{
			if (value != _color)
			{
				_color = value;
				NotifyPropertyChanged("Color");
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
			if (value != _name)
			{
				_name = value;
				NotifyPropertyChanged("Name");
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
			if (value != _min)
			{
				_min = value;
				NotifyPropertyChanged("Min");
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
			if (value != _max)
			{
				_max = value;
				NotifyPropertyChanged("Max");
			}
		}
	}

	public string Mean
	{
		get
		{
			return _mean;
		}
		set
		{
			if (value != _mean)
			{
				_mean = value;
				NotifyPropertyChanged("Mean");
			}
		}
	}

	public string Median
	{
		get
		{
			return _median;
		}
		set
		{
			if (value != _median)
			{
				_median = value;
				NotifyPropertyChanged("Median");
			}
		}
	}

	public string StdDeviation
	{
		get
		{
			return _stdDeviation;
		}
		set
		{
			if (value != _stdDeviation)
			{
				_stdDeviation = value;
				NotifyPropertyChanged("StdDeviation");
			}
		}
	}

	public string Integral
	{
		get
		{
			return _integral;
		}
		set
		{
			if (value != _integral)
			{
				_integral = value;
				NotifyPropertyChanged("Integral");
			}
		}
	}

	public double RangeMinXValue
	{
		get
		{
			return _rangeMinXValue;
		}
		set
		{
			if (value != _rangeMinXValue)
			{
				_rangeMinXValue = value;
				NotifyPropertyChanged("RangeMinXValue");
			}
		}
	}

	public double RangeMaxXValue
	{
		get
		{
			return _rangeMaxXValue;
		}
		set
		{
			if (value != _rangeMaxXValue)
			{
				_rangeMaxXValue = value;
				NotifyPropertyChanged("RangeMaxXValue");
			}
		}
	}

	public DatalogCurveFit CurveFit
	{
		get
		{
			return _curveFit;
		}
		set
		{
			_curveFit = value;
			if (!CursorViewModel.CurveFits.ContainsKey(DatasetViewModel.ID))
			{
				CursorViewModel.CurveFits.Add(DatasetViewModel.ID, value);
			}
			else
			{
				CursorViewModel.CurveFits[DatasetViewModel.ID] = value;
			}
			NotifyPropertyChanged("CurveFit");
		}
	}

	public string CurveFitEquation
	{
		get
		{
			return _curveFitEquation;
		}
		set
		{
			if (value != _curveFitEquation)
			{
				_curveFitEquation = value;
				NotifyPropertyChanged("CurveFitEquation");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public RangeCursorData(DatalogRangeCursor cursorViewModel, DatalogDataSetViewModel datasetViewModel, DataLogExperimentViewModel experimentViewModel)
	{
		CursorViewModel = cursorViewModel;
		DatasetViewModel = datasetViewModel;
		ExperimentViewModel = experimentViewModel;
		Name = datasetViewModel.Name;
		Color = datasetViewModel.Color;
		Min = "-";
		Max = "-";
		Mean = "-";
		Median = "-";
		StdDeviation = "-";
		Integral = "-";
		if (!CursorViewModel.CurveFits.ContainsKey(datasetViewModel.ID))
		{
			CursorViewModel.CurveFits.Add(datasetViewModel.ID, DatalogCurveFit.None);
		}
		_curveFit = CursorViewModel.CurveFits[datasetViewModel.ID];
		NotifyPropertyChanged("CurveFit");
	}

	public void CreateCurveFit(string curveFitString)
	{
		DatalogCurveFit datalogCurveFit = ((curveFitString == Datalogging.CurveFit1stOrderText) ? DatalogCurveFit.FirstOrder : ((curveFitString == Datalogging.CurveFit2ndOrderText) ? DatalogCurveFit.SecondOrder : ((curveFitString == Datalogging.CurveFit3rdOrderText) ? DatalogCurveFit.ThirdOrder : DatalogCurveFit.None)));
		double[] coefficients = DatasetViewModel.DatalogExperimentViewModel.CalculateCurveFitDataSet(CursorViewModel.ID, datalogCurveFit, Name, RangeMinXValue, RangeMaxXValue);
		CurveFit = datalogCurveFit;
		CurveFitEquation = CreateCurveFitEquation(datalogCurveFit, coefficients);
		CursorViewModel.CurveFits[DatasetViewModel.ID] = datalogCurveFit;
	}

	private static string CreateCurveFitEquation(DatalogCurveFit curveFitType, double[] coefficients)
	{
		string text = string.Empty;
		if (curveFitType != DatalogCurveFit.None && coefficients != null)
		{
			text = "y=";
			switch (curveFitType)
			{
			case DatalogCurveFit.FirstOrder:
				if (coefficients.Length == 2)
				{
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[1]) + "x";
					if (coefficients[0] >= 0.0)
					{
						text += "+";
					}
					text += ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[0]);
				}
				break;
			case DatalogCurveFit.SecondOrder:
				if (coefficients.Length == 3)
				{
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[2]) + "x²";
					if (coefficients[1] >= 0.0)
					{
						text += "+";
					}
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[1]) + "x";
					if (coefficients[0] >= 0.0)
					{
						text += "+";
					}
					text += ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[0]);
				}
				break;
			case DatalogCurveFit.ThirdOrder:
				if (coefficients.Length == 4)
				{
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[3]) + "x³";
					if (coefficients[2] >= 0.0)
					{
						text += "+";
					}
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[2]) + "x²";
					if (coefficients[1] >= 0.0)
					{
						text += "+";
					}
					text = text + ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[1]) + "x";
					if (coefficients[0] >= 0.0)
					{
						text += "+";
					}
					text += ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", coefficients[0]);
				}
				break;
			}
		}
		return text;
	}

	public void SetCurveFitVisibility(bool isCurveFitVisible)
	{
		string curveFitDatasetID = DatalogDataSet.CreateCurveFitID(DatasetID, CursorViewModel.ID);
		DatalogDataSetViewModel datalogDataSetViewModel = ExperimentViewModel.DataSets.Where((DatalogDataSetViewModel x) => x.ID == curveFitDatasetID).SingleOrDefault();
		if (datalogDataSetViewModel != null)
		{
			datalogDataSetViewModel.PlotVisibility = !isCurveFitVisible;
		}
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
