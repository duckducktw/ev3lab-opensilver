using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogDataSet : Content
{
	public const string CurveFitGUID = "0b7f2326-70c5-4ac2-81a1-c761205d6568";

	public const string HardwareIconPathPropertyName = "HardwareIconPath";

	public const string UnitsPropertyName = "Units";

	public const string SelectedUnitPropertyName = "SelectedUnit";

	public const string IDPropertyName = "ID";

	public const string NamePropertyName = "Name";

	public const string PortPropertyName = "Port";

	public const string SensorPropertyName = "Sensor";

	public const string SensorModePropertyName = "SensorMode";

	public const string BaseColorPropertyName = "BaseColor";

	public const string ColorPropertyName = "Color";

	public const string IsColorManuallyConfiguredPropertyName = "IsColorManuallyConfigured";

	public const string PlotVisibilityPropertyName = "PlotVisibility";

	public const string IsSelectedPropertyName = "IsSelected";

	public const string UnitPropertyName = "Unit";

	public const string StartTimePropertyName = "StartTime";

	public const string SourcePropertyName = "Source";

	public const string VerticalAxisIDPropertyName = "VerticalAxisID";

	public const string FormulaPropertyName = "Formula";

	public const string DataPointsPropertyName = "DataPoints";

	public const string ConstantValuePropertyName = "ConstantValue";

	public const string CurveFitPropertyName = "CurveFit";

	public const string PlotPointShapePropertyName = "PlotPointShape";

	public const string PencilPredictionIndexPropertyName = "PencilPredictionIndex";

	public const string OscilloscopeIndexPropertyName = "OscilloscopeIndex";

	public const string AddDataPointPropertyName = "AddDataPoint";

	public const string ReplaceDataPointsPropertyName = "ReplaceDataPoints";

	private string _hardwareIconPath;

	private List<string> _units;

	private string _selectedUnit;

	private string _name;

	private string _baseColor;

	private string _color;

	private bool _isColorManuallyConfigured;

	private bool _plotVisibility;

	private bool _isSelected;

	private string _unit;

	private double _duration;

	private double _rate;

	private string _verticalAxisID;

	private string _formula;

	private DatalogCurveFit _curveFit;

	private DatalogPointShape _plotPointShape;

	private int _pencilPredictionIndex;

	private int _oscilloscopeIndex;

	public string HardwareIconPath
	{
		get
		{
			return _hardwareIconPath;
		}
		set
		{
			if (_hardwareIconPath != value)
			{
				_hardwareIconPath = value;
				OnPropertyChanged("HardwareIconPath");
			}
		}
	}

	public List<string> Units
	{
		get
		{
			return _units;
		}
		set
		{
			if (_units != value)
			{
				_units = value;
				OnPropertyChanged("Units");
			}
		}
	}

	public string SelectedUnit
	{
		get
		{
			return _selectedUnit;
		}
		set
		{
			if (value != _selectedUnit)
			{
				string selectedUnit = _selectedUnit;
				_selectedUnit = value;
				TransactionRecruiter.EnlistPropertyItem(this, "SelectedUnit", selectedUnit, _selectedUnit, (string d, TransactionItemCallbackReason _) =>
				{
					_selectedUnit = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string ID { get; set; }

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
				string name = _name;
				_name = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Name", name, _name, (string d, TransactionItemCallbackReason _) =>
				{
					_name = d;
				}, TransactionHints.Semantic);
			}
			else
			{
				OnPropertyChanged("Name");
			}
		}
	}

	public string Port { get; set; }

	public string Sensor { get; set; }

	public byte SensorMode { get; set; }

	public string BaseColor
	{
		get
		{
			return _baseColor;
		}
		set
		{
			if (value != _baseColor)
			{
				_baseColor = value;
				OnPropertyChanged("BaseColor");
				Color = value;
			}
		}
	}

	public string Color
	{
		get
		{
			return _color;
		}
		set
		{
			if (value != _color)
			{
				string color = _color;
				_color = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Color", color, _color, (string d, TransactionItemCallbackReason _) =>
				{
					_color = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsColorManuallyConfigured
	{
		get
		{
			return _isColorManuallyConfigured;
		}
		set
		{
			if (value != _isColorManuallyConfigured)
			{
				bool isColorManuallyConfigured = _isColorManuallyConfigured;
				_isColorManuallyConfigured = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsColorManuallyConfigured", isColorManuallyConfigured, _isColorManuallyConfigured, (bool d, TransactionItemCallbackReason _) =>
				{
					_isColorManuallyConfigured = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool PlotVisibility
	{
		get
		{
			return _plotVisibility;
		}
		set
		{
			if (value != _plotVisibility)
			{
				bool plotVisibility = _plotVisibility;
				_plotVisibility = value;
				TransactionRecruiter.EnlistPropertyItem(this, "PlotVisibility", plotVisibility, _plotVisibility, (bool d, TransactionItemCallbackReason _) =>
				{
					_plotVisibility = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string Unit
	{
		get
		{
			return _unit;
		}
		set
		{
			if (value != _unit)
			{
				string unit = _unit;
				_unit = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Unit", unit, _unit, (string d, TransactionItemCallbackReason _) =>
				{
					_unit = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string StartTime { get; set; }

	public double Duration
	{
		get
		{
			return _duration;
		}
		set
		{
			_duration = value;
			DataPoints = new List<Point>(Capacity);
		}
	}

	public double Rate
	{
		get
		{
			return _rate;
		}
		set
		{
			_rate = value;
			DataPoints = new List<Point>(Capacity);
		}
	}

	public int Capacity => (int)(Rate * Duration + 1.0);

	public DataSetSource Source { get; set; }

	public string VerticalAxisID
	{
		get
		{
			return _verticalAxisID;
		}
		set
		{
			if (value != _verticalAxisID)
			{
				string verticalAxisID = _verticalAxisID;
				_verticalAxisID = value;
				TransactionRecruiter.EnlistPropertyItem(this, "VerticalAxisID", verticalAxisID, _verticalAxisID, (string d, TransactionItemCallbackReason _) =>
				{
					_verticalAxisID = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string Formula
	{
		get
		{
			return _formula;
		}
		set
		{
			if (value != _formula)
			{
				string formula = _formula;
				_formula = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Formula", formula, _formula, (string d, TransactionItemCallbackReason _) =>
				{
					_formula = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public List<Point> DataPoints { get; private set; }

	public double ConstantValue { get; set; }

	public DatalogCurveFit CurveFit
	{
		get
		{
			return _curveFit;
		}
		set
		{
			if (value != _curveFit)
			{
				_curveFit = value;
				OnPropertyChanged("CurveFit");
			}
		}
	}

	public DatalogPointShape PlotPointShape
	{
		get
		{
			return _plotPointShape;
		}
		set
		{
			if (value != _plotPointShape)
			{
				DatalogPointShape plotPointShape = _plotPointShape;
				_plotPointShape = value;
				TransactionRecruiter.EnlistPropertyItem(this, "PlotPointShape", plotPointShape, _plotPointShape, (DatalogPointShape d, TransactionItemCallbackReason _) =>
				{
					_plotPointShape = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public int PencilPredictionIndex
	{
		get
		{
			return _pencilPredictionIndex;
		}
		set
		{
			if (value != _pencilPredictionIndex)
			{
				int pencilPredictionIndex = _pencilPredictionIndex;
				_pencilPredictionIndex = value;
				TransactionRecruiter.EnlistPropertyItem(this, "PencilPredictionIndex", pencilPredictionIndex, _pencilPredictionIndex, (int d, TransactionItemCallbackReason _) =>
				{
					_pencilPredictionIndex = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public int OscilloscopeIndex
	{
		get
		{
			return _oscilloscopeIndex;
		}
		set
		{
			if (value != _oscilloscopeIndex)
			{
				_oscilloscopeIndex = value;
			}
		}
	}

	public string ToolTipDisplayName { get; set; }

	public double MinDataPoint
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			double num = 0.0;
			if (DataPoints.Count > 0)
			{
				Point val = DataPoints[0];
				num = val.Y;
			}
			foreach (Point dataPoint in DataPoints)
			{
				Point current = dataPoint;
				if (current.Y < num)
				{
					num = current.Y;
				}
			}
			return num;
		}
	}

	public double MaxDataPoint
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			double num = 0.0;
			if (DataPoints.Count > 0)
			{
				Point val = DataPoints[0];
				num = val.Y;
			}
			foreach (Point dataPoint in DataPoints)
			{
				Point current = dataPoint;
				if (current.Y > num)
				{
					num = current.Y;
				}
			}
			return num;
		}
	}

	public bool SupportsUnitConversion => Units.Count > 1;

	public int PlotColorFadeStep { get; set; }

	public DatalogDataSet()
	{
		ID = Guid.NewGuid().ToString();
		PlotColorFadeStep = 0;
		_isColorManuallyConfigured = false;
		PlotVisibility = true;
		IsSelected = false;
		StartTime = string.Format(CultureInfo.InvariantCulture, "{0:h:mm:ss tt M/d/yyyy}", new object[1] { DateTime.Now });
		HardwareIconPath = string.Empty;
		Units = new List<string>();
		SelectedUnit = string.Empty;
		Name = string.Empty;
		Port = string.Empty;
		Sensor = string.Empty;
		SensorMode = 0;
		BaseColor = "#FF000000";
		Color = "#FF000000";
		PlotPointShape = DatalogPointShape.NoStyle;
		Unit = string.Empty;
		Rate = 0.0;
		Source = DataSetSource.NotConfigured;
		VerticalAxisID = string.Empty;
		Formula = string.Empty;
		PencilPredictionIndex = -1;
		ConstantValue = 0.0;
		DataPoints = new List<Point>();
	}

	public DatalogDataSet(DatalogDataSet dataset, bool copyDataPoints)
	{
		ID = Guid.NewGuid().ToString();
		PlotVisibility = true;
		IsSelected = false;
		StartTime = string.Format(CultureInfo.InvariantCulture, "{0:h:mm:ss tt M/d/yyyy}", new object[1] { DateTime.Now });
		HardwareIconPath = dataset.HardwareIconPath;
		Units = dataset.Units;
		SelectedUnit = dataset.SelectedUnit;
		Name = dataset.Name;
		Port = dataset.Port;
		Sensor = dataset.Sensor;
		SensorMode = dataset.SensorMode;
		BaseColor = dataset.BaseColor;
		Color = dataset.Color;
		PlotPointShape = dataset.PlotPointShape;
		IsColorManuallyConfigured = dataset.IsColorManuallyConfigured;
		Unit = dataset.Unit;
		Rate = dataset.Rate;
		Source = dataset.Source;
		VerticalAxisID = dataset.VerticalAxisID;
		Formula = dataset.Formula;
		PencilPredictionIndex = dataset.PencilPredictionIndex;
		ConstantValue = dataset.ConstantValue;
		ToolTipDisplayName = dataset.ToolTipDisplayName;
		DataPoints = new List<Point>(dataset.DataPoints.Capacity);
		if (copyDataPoints)
		{
			DataPoints.AddRange(dataset.DataPoints);
		}
	}

	public void AddDataPoint(Point point)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DataPoints.Add(point);
		OnPropertyChanged("AddDataPoint");
	}

	public void ReplaceSinglePoint(int index, Point newPoint)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (index >= 0 && index < DataPoints.Count)
		{
			double y = newPoint.Y;
			Point val = DataPoints[index];
			if (y != val.Y)
			{
				EnlistReplacePoints(index, new List<Point> { DataPoints[index] }, new List<Point> { newPoint });
				DataPoints[index] = newPoint;
			}
		}
	}

	public void ReplaceAllPoints(List<Point> newPoints)
	{
		if (newPoints == null)
		{
			DataPoints.Clear();
			OnPropertyChanged("ReplaceDataPoints");
		}
		else
		{
			EnlistReplaceAllPoints(0, new List<Point>(DataPoints), newPoints);
			DataPoints = new List<Point>(newPoints.Capacity);
			DataPoints.AddRange(newPoints);
		}
	}

	private void EnlistReplacePoints(int index, List<Point> oldPoints, List<Point> newPoints)
	{
		UndoRedoPointsPolicy oldValue = new UndoRedoPointsPolicy(index, oldPoints);
		UndoRedoPointsPolicy newValue = new UndoRedoPointsPolicy(index, newPoints);
		TransactionRecruiter.EnlistPropertyItem(this, "ReplaceDataPoints", oldValue, newValue, (ReplacePointsPolicy d, TransactionItemCallbackReason _) =>
		{
			d.Apply(this);
		}, TransactionHints.Semantic);
	}

	private void EnlistReplaceAllPoints(int index, List<Point> oldPoints, List<Point> newPoints)
	{
		UndoRedoAllPointsPolicy oldValue = new UndoRedoAllPointsPolicy(index, oldPoints);
		UndoRedoAllPointsPolicy newValue = new UndoRedoAllPointsPolicy(index, newPoints);
		TransactionRecruiter.EnlistPropertyItem(this, "ReplaceDataPoints", oldValue, newValue, (ReplacePointsPolicy d, TransactionItemCallbackReason _) =>
		{
			d.Apply(this);
		}, TransactionHints.Semantic);
	}

	public double GetDataPointYValueFromXValue(double x)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (DataPoints.Count > 0)
		{
			int dataPointIndexFromXValue = GetDataPointIndexFromXValue(x);
			if (dataPointIndexFromXValue >= 0 && dataPointIndexFromXValue < DataPoints.Count)
			{
				Point val = DataPoints[dataPointIndexFromXValue];
				return val.Y;
			}
		}
		return double.NaN;
	}

	public int GetDataPointIndexFromXValue(double x)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int result = -1;
		if (DataPoints.Count > 0)
		{
			result = DataPoints.BinarySearch(new Point(x, 0.0), new CompareXComparer());
		}
		return result;
	}

	public double GetDataPointYValueFromIndex(int index)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (Source == DataSetSource.Constant)
		{
			return ConstantValue;
		}
		if (index < DataPoints.Count)
		{
			Point val = DataPoints[index];
			return val.Y;
		}
		return double.NaN;
	}

	public double GetMinValue()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		double num = double.NaN;
		if (DataPoints.Count > 0)
		{
			Point val = DataPoints[0];
			num = val.Y;
			foreach (Point dataPoint in DataPoints)
			{
				Point current = dataPoint;
				if (current.Y < num || (double.IsNaN(num) && !double.IsNaN(current.Y)))
				{
					num = current.Y;
				}
			}
		}
		return num;
	}

	public double GetMaxValue()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		double num = double.NaN;
		if (DataPoints.Count > 0)
		{
			Point val = DataPoints[0];
			num = val.Y;
			foreach (Point dataPoint in DataPoints)
			{
				Point current = dataPoint;
				if (current.Y > num || (double.IsNaN(num) && !double.IsNaN(current.Y)))
				{
					num = current.Y;
				}
			}
		}
		return num;
	}

	public void FadePlotColor()
	{
		if (Source != DataSetSource.CurveFit && !_isColorManuallyConfigured && PlotColorFadeStep < 3)
		{
			PlotColorFadeStep++;
			using IActiveTransaction transaction = ((TransactionManager != null && TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? TransactionManager.BeginTransaction("Fade plot color", TransactionPurpose.NonUser) : null);
			Color = DatalogPlotColor.GetColorFromIndex(DatalogPlotColor.GetIndexFromColor(Color) + 1);
			transaction.CheckNullCommit();
		}
	}

	public static string CreateCurveFitID(string sourceDatasetID, string graphChildID)
	{
		return "0b7f2326-70c5-4ac2-81a1-c761205d6568:" + sourceDatasetID + ":" + graphChildID;
	}

	public void Mutation_SetRateWithoutCreatingNewDataPoints(double rate)
	{
		_rate = rate;
	}
}
