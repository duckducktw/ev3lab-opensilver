using System;
using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design;

public sealed class ArcSweepDataModel : PropertyIdentifierDataModel
{
	private enum AngleType
	{
		Start,
		Sweep
	}

	private sealed class ArcSweepDataModelCreator : PropertyIdentifierDataModelCreator
	{
		protected override PropertyIdentifierDataModel ConstructDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, bool startTransaction)
		{
			return new ArcSweepDataModel(models, property, propertyType, startTransaction);
		}
	}

	private const string StartAngleName = "StartAngle";

	private const string SweepAngleName = "SweepAngle";

	private static readonly ArcSweepDataModelCreator _creator = new ArcSweepDataModelCreator();

	public double? StartAngle
	{
		get
		{
			return GetAngleFromValue(AngleType.Start);
		}
		set
		{
			SetAngle(AngleType.Start, value);
		}
	}

	public double? SweepAngle
	{
		get
		{
			return GetAngleFromValue(AngleType.Sweep);
		}
		set
		{
			SetAngle(AngleType.Sweep, value);
		}
	}

	public new object Value
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public new static PropertyIdentifierDataModelCreator GetCreator()
	{
		return _creator;
	}

	protected override void RaisePropertiesChangedCore()
	{
		base.RaisePropertiesChangedCore();
		RaisePropertyChanged("StartAngle");
		RaisePropertyChanged("SweepAngle");
	}

	private static bool IsStartAngle(AngleType angleType)
	{
		return angleType == AngleType.Start;
	}

	private void SetAngle(AngleType angleType, double? value)
	{
		if (value.HasValue && value != GetAngleFromValue(angleType))
		{
			string propertyDisplayName = (IsStartAngle(angleType) ? "StartAngle" : "SweepAngle");
			SetValueOnAllElementsAndNotify(propertyDisplayName, Tuple.Create(angleType, value.Value));
		}
	}

	protected override void SetValueOnOneElement(XamlElement model, object value)
	{
		Tuple<AngleType, double> tuple = (Tuple<AngleType, double>)value;
		ArcSweep currentArc = (ArcSweep)GetValueOnOneElement(model);
		ArcSweep value2 = CreateArc(currentArc, tuple.Item1, tuple.Item2);
		base.SetValueOnOneElement(model, value2);
	}

	private static ArcSweep CreateArc(ArcSweep currentArc, AngleType angleType, double angleValue)
	{
		if (IsStartAngle(angleType))
		{
			ArcSweep arcSweep = new ArcSweep();
			arcSweep.StartAngle = angleValue;
			arcSweep.SweepAngle = currentArc.SweepAngle;
			return arcSweep;
		}
		ArcSweep arcSweep2 = new ArcSweep();
		arcSweep2.StartAngle = currentArc.StartAngle;
		arcSweep2.SweepAngle = angleValue;
		return arcSweep2;
	}

	private double? GetAngleFromValue(AngleType angleType)
	{
		if (!IsMixed)
		{
			object value = base.Value;
			if (value != null)
			{
				return GetAngleFromArc((ArcSweep)value, angleType);
			}
			return null;
		}
		double? result = null;
		foreach (ArcSweep distinctValue in DistinctValues)
		{
			if (!result.HasValue)
			{
				result = GetAngleFromArc(distinctValue, angleType);
			}
			else if (GetAngleFromArc(distinctValue, angleType) != result.Value)
			{
				return null;
			}
		}
		return result;
	}

	private static double GetAngleFromArc(ArcSweep arc, AngleType angleType)
	{
		if (arc == null)
		{
			return 0.0;
		}
		if (!IsStartAngle(angleType))
		{
			return arc.SweepAngle;
		}
		return arc.StartAngle;
	}

	private ArcSweepDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, bool startTransaction)
		: base(models, property, propertyType, null, startTransaction, startTransaction)
	{
	}
}
