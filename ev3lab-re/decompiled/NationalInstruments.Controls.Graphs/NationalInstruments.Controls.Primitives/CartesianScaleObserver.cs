using System.Windows.Controls;
using System;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class CartesianScaleObserver : ScaleObserver
{
	private static readonly string[] _componentProperties = new string[3]
	{
		Axis<double>.OrientationProperty.GetName(typeof(Axis<double>)),
		Axis<double>.LocationProperty.GetName(typeof(Axis<double>)),
		NationalInstruments.Controls.Primitives.Scale.VisibilityProperty.GetName(typeof(Axis<double>))
	};

	private Orientation? _actualOrientation;

	public Orientation? ActualOrientation
	{
		get
		{
			return _actualOrientation;
		}
		internal set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (_actualOrientation != value)
			{
				_actualOrientation = value;
				OnObserverPropertyChanged("ActualOrientation");
			}
		}
	}

	public CartesianScaleObserver(IQueryableGraph parent, IScale component)
		: base(parent, component, _componentProperties)
	{
		ICartesianAxis item = component as ICartesianAxis;
		_actualOrientation = item.GetValueOrDefault((Func<ICartesianAxis, Orientation?>)((ICartesianAxis a) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return a.Orientation;
		}));
	}
}
