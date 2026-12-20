using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

internal class AxisOptionsInteractor
{
	private AxisOptions _editor;

	private static PropertyIdentifier _scaleKindPropIdentifier = new PropertyIdentifier("ScaleKind");

	private static PropertyIdentifier _majDivisionPropIdentifier = new PropertyIdentifier("MajorDivisions");

	private static PropertyIdentifier _majGridLinesPropIdentifier = new PropertyIdentifier("MajorGridLines");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _locationPropIdentifier = new PropertyIdentifier("Location");

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static PropertyIdentifier _strokePropertyIdentifier = new PropertyIdentifier("Stroke");

	private static PropertyIdentifier _tickBrushPropIdentifier = new PropertyIdentifier("TickBrush");

	private static PropertyIdentifier _plotsPropIdentifier = new PropertyIdentifier("Plots");

	private static PropertyIdentifier _countPropIdentifier = new PropertyIdentifier("Count");

	private static PropertyIdentifier _tickSizePropIdentifier = new PropertyIdentifier("TickSize");

	public int LogMinDivisor => 1000;

	public AxisOptionsInteractor(AxisOptions editor)
	{
		_editor = editor;
	}

	public void ChangeAdjuster(RangeAdjuster adjuster, bool intializing)
	{
		if (adjuster != null && !intializing)
		{
			_editor.AxisModel.SetValueProperty(_adjusterPropIdentifier, adjuster);
		}
	}

	public void ChangeLocation(RelativeLocation location)
	{
		_editor.AxisModel.SetValueProperty(_locationPropIdentifier, location);
	}

	public void ChangeMapping(RangeScaleKind scaleKind, double minVal, double maxVal, bool initializing)
	{
		double num = 0.0;
		double maximum = 0.0;
		Range<double> range;
		if (scaleKind == RangeScaleKind.Linear)
		{
			range = new Range<double>(minVal, maxVal);
		}
		else
		{
			if (minVal > 0.0)
			{
				num = minVal;
			}
			else if (maxVal > 0.0)
			{
				num = maxVal / (double)LogMinDivisor;
			}
			else
			{
				num = 1.0;
				maximum = 100.0;
			}
			if (maxVal > 0.0)
			{
				maximum = maxVal;
			}
			range = new Range<double>(num, maximum);
		}
		if (!initializing)
		{
			_editor.AxisModel.SetValueProperty(_rangePropIdentifier, range);
			_editor.AxisModel.SetValueProperty(_scaleKindPropIdentifier, scaleKind);
		}
	}

	public void ChangeRange(double min, double max, bool initializing)
	{
		if (min < max && !initializing)
		{
			Range<double> range = new Range<double>(min, max);
			_editor.AxisModel.SetValueProperty(_rangePropIdentifier, range);
		}
	}

	public void ChangeMajorTickCount(int tickCount, bool initializing)
	{
		if (_editor.AxisModel != null && !initializing)
		{
			XamlElement referenceProperty = _editor.AxisModel.GetReferenceProperty(_majDivisionPropIdentifier, createIfNotExists: true);
			referenceProperty.SetValueProperty(_countPropIdentifier, tickCount);
		}
	}

	public void ChangeMajorTickWidth(double tickWidth, bool initializing)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (_editor.AxisModel != null && _editor.MajorDivisionsModel != null && !initializing)
		{
			XamlElement referenceProperty = _editor.AxisModel.GetReferenceProperty(_majDivisionPropIdentifier, createIfNotExists: true);
			Size val = (Size)_editor.MajorDivisionsModel.GetValueProperty(_tickSizePropIdentifier);
			Size val2 = new Size(tickWidth, val.Height);
			referenceProperty.SetValueProperty(_tickSizePropIdentifier, val2);
		}
	}

	public void ChangeMajorTickLength(double tickLength, bool initializing)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (_editor.AxisModel != null && _editor.MajorDivisionsModel != null && !initializing)
		{
			XamlElement referenceProperty = _editor.AxisModel.GetReferenceProperty(_majDivisionPropIdentifier, createIfNotExists: true);
			Size val = (Size)_editor.MajorDivisionsModel.GetValueProperty(_tickSizePropIdentifier);
			Size val2 = new Size(val.Width, tickLength);
			referenceProperty.SetValueProperty(_tickSizePropIdentifier, val2);
		}
	}
}
