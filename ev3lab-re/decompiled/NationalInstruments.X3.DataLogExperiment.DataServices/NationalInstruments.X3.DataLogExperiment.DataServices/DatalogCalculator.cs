using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.LinearAlgebra.Double.Factorization;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public static class DatalogCalculator
{
	private const int CurveFitMaxSamples = 25;

	public static DatalogDataSet CalculateFromFormula(string datasetName, DatalogVerticalAxisModel axisModel, FormulaPredictionType formulaType, string formula, double duration, double period)
	{
		double num = 1.0 / period;
		Math.Ceiling(num * duration);
		DatalogDataSet datalogDataSet = null;
		DatalogDataSet datalogDataSet2 = new DatalogDataSet();
		datalogDataSet2.Name = datasetName;
		datalogDataSet2.VerticalAxisID = axisModel.ID;
		datalogDataSet2.HardwareIconPath = axisModel.HardwareIconPath;
		datalogDataSet2.Port = axisModel.Port;
		datalogDataSet2.BaseColor = axisModel.Color;
		datalogDataSet2.StartTime = string.Format(CultureInfo.InvariantCulture, "{0:h:mm:ss tt M/d/yyyy}", new object[1] { DateTime.Now });
		datalogDataSet2.Duration = duration;
		datalogDataSet2.Rate = num;
		datalogDataSet2.Unit = axisModel.Unit;
		datalogDataSet2.Units = axisModel.Units;
		datalogDataSet2.SelectedUnit = axisModel.Unit;
		datalogDataSet2.Sensor = axisModel.Name;
		datalogDataSet2.PlotVisibility = true;
		datalogDataSet2.Formula = formulaType.ToString() + ":" + formula;
		datalogDataSet2.Source = DataSetSource.FormulaPrediction;
		datalogDataSet2.ToolTipDisplayName = axisModel.ToolTipDisplayName;
		datalogDataSet = datalogDataSet2;
		string[] array = formula.Split(new char[1] { ':' });
		List<double> list = new List<double>();
		bool flag = false;
		string[] array2 = array;
		foreach (string userValueString in array2)
		{
			if (ConfiguredValueUtilities.TryParseUserValueString(userValueString, BuiltinDataType.Double, out var value))
			{
				list.Add((double)value);
				continue;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			datalogDataSet.ReplaceAllPoints(CalculateFormulaPredictionPoints(axisModel, formulaType, formula, duration, period));
			return datalogDataSet;
		}
		return null;
	}

	public static List<Point> CalculateFormulaPredictionPoints(DatalogVerticalAxisModel axisModel, FormulaPredictionType formulaType, string formula, double duration, double period)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.0 / period;
		int num2 = (int)Math.Ceiling(num * duration) + 1;
		List<Point> list = new List<Point>(num2);
		string[] array = formula.Split(new char[1] { ':' });
		List<double> list2 = new List<double>();
		bool flag = false;
		string[] array2 = array;
		foreach (string userValueString in array2)
		{
			if (ConfiguredValueUtilities.TryParseUserValueString(userValueString, BuiltinDataType.Double, out var value))
			{
				list2.Add((double)value);
				continue;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			FormulaPredictionCalculator formulaPredictionCalculator = CreateFormulaPredictionCalculator(formulaType, list2, axisModel.FitToScaleMin, axisModel.FitToScaleMax);
			if (formulaPredictionCalculator.IsConfigured)
			{
				for (int j = 0; j < num2; j++)
				{
					double x = Math.Round((double)j * period, 3);
					double y = formulaPredictionCalculator.Calculate(x);
					Point item = default;
					item.X = x;
					item.Y = y;
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static FormulaPredictionCalculator CreateFormulaPredictionCalculator(FormulaPredictionType predictionType, List<double> formulaArgs, double minClip, double maxClip)
	{
		return predictionType switch
		{
			FormulaPredictionType.Linear => (FormulaPredictionCalculator)new LinearFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.Quadratic => new QuadraticFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.Cubic => new CubicFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.Inverse => new InverseFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.Power => new PowerFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.Exponential => new ExponentialFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.Sine => new SineFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.Cosine => new CosineFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.Tangent => new TangentFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.InverseTangent => new InverseTangentFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.NaturalLog => new NaturalLogFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			FormulaPredictionType.CommonLog => new CommonLogFormulaPredictionCalculator(formulaArgs, minClip, maxClip), 
			_ => null, 
		};
	}

	public static Tuple<double[], List<Point>> CalculateCurveFit(DatalogCurveFit curveFitType, double rangeMinXValue, double rangeMaxXValue, DatalogDataSet sourceDataset)
	{
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		double[] item = null;
		List<Point> item2 = null;
		if (curveFitType != DatalogCurveFit.None)
		{
			int num = 0;
			int num2 = 0;
			if (!double.IsNaN(rangeMinXValue) && !double.IsNaN(rangeMaxXValue))
			{
				num = sourceDataset.GetDataPointIndexFromXValue(rangeMinXValue);
				num2 = sourceDataset.GetDataPointIndexFromXValue(rangeMaxXValue);
				if (num < 0)
				{
					num = ~num;
				}
				if (num2 < 0)
				{
					num2 = ~num2;
				}
				if (num2 > sourceDataset.DataPoints.Count)
				{
					num2 = sourceDataset.DataPoints.Count - 1;
				}
				if (num < num2 && num < sourceDataset.DataPoints.Count && num2 < sourceDataset.DataPoints.Count)
				{
					int num3 = num2 - num + 1;
					if (num3 <= sourceDataset.DataPoints.Count - num)
					{
						List<Point> range = sourceDataset.DataPoints.GetRange(num, num3);
						double num4 = 0.0;
						double[] array;
						double[] array2;
						if (num3 <= 25)
						{
							array = new double[num3];
							array2 = new double[num3];
							for (int i = 0; i < range.Count; i++)
							{
								double[] array3 = array;
								int num5 = i;
								Point val = range[i];
								array3[num5] = val.X;
								double[] array4 = array2;
								int num6 = i;
								Point val2 = range[i];
								array4[num6] = val2.Y;
							}
						}
						else
						{
							List<double> list = new List<double>();
							List<double> list2 = new List<double>();
							num4 = (double)num3 / 25.0;
							for (int num7 = 0; num7 < range.Count; num7 = (int)Math.Round((double)num7 + num4))
							{
								if (num7 < range.Count)
								{
									Point val3 = range[num7];
									list.Add(val3.X);
									Point val4 = range[num7];
									list2.Add(val4.Y);
								}
							}
							if (list.Count > 0 && range.Count > 0)
							{
								double num8 = list[list.Count - 1];
								Point val5 = range[range.Count - 1];
								if (num8 != val5.X)
								{
									Point val6 = range[range.Count - 1];
									list.Add(val6.X);
									Point val7 = range[range.Count - 1];
									list2.Add(val7.Y);
								}
							}
							array = list.ToArray();
							array2 = list2.ToArray();
						}
						if (array.Length > (int)curveFitType && array2.Length > (int)curveFitType)
						{
							Tuple<double[], List<Point>> tuple = CalculateRegressionFit(array, array2, (int)curveFitType);
							item = tuple.Item1;
							item2 = tuple.Item2;
						}
					}
				}
			}
			else
			{
				List<Point> list3 = new List<Point>();
				list3.Add(new Point(0.0, 0.0));
				item2 = list3;
			}
		}
		return new Tuple<double[], List<Point>>(item, item2);
	}

	public static Tuple<double[], List<Point>> CalculateRegressionFit(double[] xdata, double[] ydata, int degree)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		int num = xdata.Length;
		double[] array = new double[degree + 1];
		Matrix matrix = new DenseMatrix(num, 1, ydata);
		Matrix matrix2 = new DenseMatrix(num, degree + 1);
		double[] column = FilledArray(num, 1.0);
		matrix2.SetColumn(0, column);
		for (int i = 0; i < degree; i++)
		{
			matrix2.SetColumn(i + 1, RaisePower(xdata, i + 1));
		}
		QR qR = matrix2.QR();
		_ = (Matrix)qR.Solve(matrix);
		Matrix matrix3 = (Matrix)qR.R.TransposeThisAndMultiply(qR.R).Inverse();
		Matrix matrix4 = (Matrix)matrix3.Multiply(matrix2.Transpose() * matrix);
		array = matrix4.Column(0).ToArray();
		double num2 = (xdata.Max() - xdata.Min()) / 50.0;
		List<Point> list = new List<Point>(50);
		new List<double>();
		new List<double>();
		for (double num3 = xdata.Min(); num3 < xdata.Max(); num3 += num2)
		{
			double num4 = 0.0;
			for (int j = 0; j < array.Length; j++)
			{
				num4 += array[j] * Math.Pow(num3, j);
			}
			Point item = default;
			item.X = num3;
			item.Y = num4;
			list.Add(item);
		}
		return new Tuple<double[], List<Point>>(array, list);
	}

	private static double[] FilledArray(int length, double value)
	{
		double[] array = new double[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = value;
		}
		return array;
	}

	private static double[] RaisePower(double[] data, int power)
	{
		double[] array = new double[data.GetLength(0)];
		for (int i = 0; i < data.GetLength(0); i++)
		{
			array[i] = Math.Pow(data[i], power);
		}
		return array;
	}

	public static DatalogDataSet AddDatasets(DatalogDataSet dataset1, DatalogDataSet dataset2)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1, dataset2);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = dataset1.ConstantValue + dataset2.ConstantValue;
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = dataset1.GetDataPointYValueFromIndex(i) + dataset2.GetDataPointYValueFromIndex(i);
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet SubtractDatasets(DatalogDataSet dataset1, DatalogDataSet dataset2)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1, dataset2);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = dataset1.ConstantValue - dataset2.ConstantValue;
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = dataset1.GetDataPointYValueFromIndex(i) - dataset2.GetDataPointYValueFromIndex(i);
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet MultiplyDatasets(DatalogDataSet dataset1, DatalogDataSet dataset2)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1, dataset2);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = dataset1.ConstantValue * dataset2.ConstantValue;
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = dataset1.GetDataPointYValueFromIndex(i) * dataset2.GetDataPointYValueFromIndex(i);
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet DivideDatasets(DatalogDataSet dataset1, DatalogDataSet dataset2)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		double num = 1E-07;
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1, dataset2);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet2 = datalogDataSet;
			if (Math.Abs(dataset2.ConstantValue) > num)
			{
				datalogDataSet2.ConstantValue = dataset1.ConstantValue / dataset2.ConstantValue;
			}
			else
			{
				datalogDataSet2.ConstantValue = double.NaN;
			}
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				if (Math.Abs(dataset2.GetDataPointYValueFromIndex(i)) > num)
				{
					Point item = default;
					Point val = initializingDataset.DataPoints[i];
					item.X = val.X;
					item.Y = dataset1.GetDataPointYValueFromIndex(i) / dataset2.GetDataPointYValueFromIndex(i);
					list.Add(item);
				}
				else
				{
					Point item2 = default;
					Point val2 = initializingDataset.DataPoints[i];
					item2.X = val2.X;
					item2.Y = double.NaN;
					list.Add(item2);
				}
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet PowerDatasets(DatalogDataSet dataset1, DatalogDataSet dataset2)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1, dataset2);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Pow(dataset1.ConstantValue, dataset2.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Pow(dataset1.GetDataPointYValueFromIndex(i), dataset2.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet LogDataset(DatalogDataSet dataset1, double logBase)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Log(dataset1.ConstantValue, logBase);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Log(dataset1.GetDataPointYValueFromIndex(i), logBase);
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet AbsDataset(DatalogDataSet dataset1)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Abs(dataset1.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Abs(dataset1.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet SqrtDataset(DatalogDataSet dataset1)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Sqrt(dataset1.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Sqrt(dataset1.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet FloorDataset(DatalogDataSet dataset1)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Floor(dataset1.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Floor(dataset1.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet CeilingDataset(DatalogDataSet dataset1)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Ceiling(dataset1.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Ceiling(dataset1.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet RoundDataset(DatalogDataSet dataset1)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Round(dataset1.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Round(dataset1.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet DerivativeDataset(DatalogDataSet dataset1)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = 0.0;
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			if (initializingDataset.DataPoints.Count >= 3)
			{
				Point val = initializingDataset.DataPoints[1];
				double x = val.X;
				Point val2 = initializingDataset.DataPoints[0];
				double num = x - val2.X;
				for (int i = 1; i < initializingDataset.DataPoints.Count - 1; i++)
				{
					dataset1.GetDataPointYValueFromIndex(i - 1);
					dataset1.GetDataPointYValueFromIndex(i);
					dataset1.GetDataPointYValueFromIndex(i + 1);
					Point item = default;
					Point val3 = initializingDataset.DataPoints[i];
					item.X = val3.X;
					item.Y = (dataset1.GetDataPointYValueFromIndex(i + 1) - dataset1.GetDataPointYValueFromIndex(i - 1)) / 2.0 / num;
					list.Add(item);
				}
				datalogDataSet2.ReplaceAllPoints(list);
			}
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet AverageDatasets(params DatalogDataSet[] datasets)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(datasets);
		DatalogDataSet datalogDataSet;
		if (initializingDataset == null)
		{
			datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			double num = 0.0;
			foreach (DatalogDataSet datalogDataSet2 in datasets)
			{
				num += datalogDataSet2.ConstantValue;
			}
			num /= (double)datasets.Length;
			datalogDataSet.ConstantValue = num;
		}
		else
		{
			datalogDataSet = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int j = 0; j < initializingDataset.DataPoints.Count; j++)
			{
				double num2 = 0.0;
				foreach (DatalogDataSet datalogDataSet3 in datasets)
				{
					num2 += datalogDataSet3.GetDataPointYValueFromIndex(j);
				}
				num2 /= (double)datasets.Length;
				Point item = default;
				Point val = initializingDataset.DataPoints[j];
				item.X = val.X;
				item.Y = num2;
				list.Add(item);
			}
			datalogDataSet.ReplaceAllPoints(list);
		}
		return datalogDataSet;
	}

	public static DatalogDataSet MinDatasets(params DatalogDataSet[] datasets)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(datasets);
		DatalogDataSet datalogDataSet;
		if (initializingDataset == null)
		{
			datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			double num = 0.0;
			for (int i = 0; i < datasets.Length; i++)
			{
				if (i == 0)
				{
					num = datasets[i].ConstantValue;
				}
				else if (datasets[i].ConstantValue < num)
				{
					num = datasets[i].ConstantValue;
				}
			}
			datalogDataSet.ConstantValue = num;
		}
		else
		{
			datalogDataSet = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int j = 0; j < initializingDataset.DataPoints.Count; j++)
			{
				double num2 = 0.0;
				for (int k = 0; k < datasets.Length; k++)
				{
					if (k == 0)
					{
						num2 = datasets[k].GetDataPointYValueFromIndex(j);
					}
					else if (datasets[k].GetDataPointYValueFromIndex(j) < num2)
					{
						num2 = datasets[k].GetDataPointYValueFromIndex(j);
					}
				}
				Point item = default;
				Point val = initializingDataset.DataPoints[j];
				item.X = val.X;
				item.Y = num2;
				list.Add(item);
			}
			datalogDataSet.ReplaceAllPoints(list);
		}
		return datalogDataSet;
	}

	public static DatalogDataSet MaxDatasets(params DatalogDataSet[] datasets)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(datasets);
		DatalogDataSet datalogDataSet;
		if (initializingDataset == null)
		{
			datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			double num = 0.0;
			for (int i = 0; i < datasets.Length; i++)
			{
				if (i == 0)
				{
					num = datasets[i].ConstantValue;
				}
				else if (datasets[i].ConstantValue > num)
				{
					num = datasets[i].ConstantValue;
				}
			}
			datalogDataSet.ConstantValue = num;
		}
		else
		{
			datalogDataSet = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int j = 0; j < initializingDataset.DataPoints.Count; j++)
			{
				double num2 = 0.0;
				for (int k = 0; k < datasets.Length; k++)
				{
					if (k == 0)
					{
						num2 = datasets[k].GetDataPointYValueFromIndex(j);
					}
					else if (datasets[k].GetDataPointYValueFromIndex(j) > num2)
					{
						num2 = datasets[k].GetDataPointYValueFromIndex(j);
					}
				}
				Point item = default;
				Point val = initializingDataset.DataPoints[j];
				item.X = val.X;
				item.Y = num2;
				list.Add(item);
			}
			datalogDataSet.ReplaceAllPoints(list);
		}
		return datalogDataSet;
	}

	public static DatalogDataSet SineDataset(DatalogDataSet dataset1)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Sin(Math.PI / 180.0 * dataset1.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			double num = 1.0;
			if (datalogDataSet2.SelectedUnit == "deg")
			{
				num = Math.PI / 180.0;
			}
			else if (datalogDataSet2.SelectedUnit == "rot")
			{
				num = Math.PI * 2.0;
			}
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Sin(num * dataset1.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet CosineDataset(DatalogDataSet dataset1)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Cos(Math.PI / 180.0 * dataset1.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			double num = 1.0;
			if (datalogDataSet2.SelectedUnit == "deg")
			{
				num = Math.PI / 180.0;
			}
			else if (datalogDataSet2.SelectedUnit == "rot")
			{
				num = Math.PI * 2.0;
			}
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Cos(num * dataset1.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet TangentDataset(DatalogDataSet dataset1)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Tan(Math.PI / 180.0 * dataset1.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			double num = 1.0;
			num = ((!(datalogDataSet2.SelectedUnit == "rot")) ? (Math.PI / 180.0) : (Math.PI * 2.0));
			double num2 = Math.PI / 2.0;
			double num3 = 0.0 - num2;
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				double num4 = num * dataset1.GetDataPointYValueFromIndex(i);
				if (num4 == num2 || num4 == num3)
				{
					num4 = double.NaN;
				}
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Tan(num4);
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	public static DatalogDataSet Atan2Datasets(DatalogDataSet dataset1, DatalogDataSet dataset2)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet initializingDataset = GetInitializingDataset(dataset1, dataset2);
		DatalogDataSet datalogDataSet2;
		if (initializingDataset == null)
		{
			DatalogDataSet datalogDataSet = new DatalogDataSet();
			datalogDataSet.Source = DataSetSource.Constant;
			datalogDataSet.ConstantValue = Math.Atan2(dataset1.ConstantValue, dataset2.ConstantValue);
			datalogDataSet2 = datalogDataSet;
		}
		else
		{
			datalogDataSet2 = new DatalogDataSet(initializingDataset, copyDataPoints: false);
			datalogDataSet2.Source = DataSetSource.Calculated;
			List<Point> list = new List<Point>(initializingDataset.DataPoints.Count);
			for (int i = 0; i < initializingDataset.DataPoints.Count; i++)
			{
				Point item = default;
				Point val = initializingDataset.DataPoints[i];
				item.X = val.X;
				item.Y = Math.Atan2(dataset1.GetDataPointYValueFromIndex(i), dataset2.GetDataPointYValueFromIndex(i));
				list.Add(item);
			}
			datalogDataSet2.ReplaceAllPoints(list);
		}
		return datalogDataSet2;
	}

	private static DatalogDataSet GetInitializingDataset(params DatalogDataSet[] datasets)
	{
		DatalogDataSet datalogDataSet = null;
		foreach (DatalogDataSet datalogDataSet2 in datasets)
		{
			if (datalogDataSet2.Source != DataSetSource.Constant)
			{
				if (datalogDataSet == null)
				{
					datalogDataSet = datalogDataSet2;
				}
				else if (datalogDataSet2.DataPoints.Count < datalogDataSet.DataPoints.Count)
				{
					datalogDataSet = datalogDataSet2;
				}
			}
		}
		return datalogDataSet;
	}
}
