using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace NationalInstruments.Controls.Primitives;

public struct DualBrush(Brush control, Brush indicator) : IEquatable<DualBrush>
{
	private Brush _control = control;

	private Brush _indicator = indicator;

	public Brush Control
	{
		get
		{
			return _control;
		}
		set
		{
			_control = value;
		}
	}

	public Brush Indicator
	{
		get
		{
			return _indicator;
		}
		set
		{
			_indicator = value;
		}
	}

	public bool Equals(DualBrush other)
	{
		if (EqualityComparer<Brush>.Default.Equals(Control, other.Control))
		{
			return EqualityComparer<Brush>.Default.Equals(Indicator, other.Indicator);
		}
		return false;
	}

	public static bool operator ==(DualBrush left, DualBrush right)
	{
		return EqualityComparer<DualBrush>.Default.Equals(left, right);
	}

	public static bool operator !=(DualBrush left, DualBrush right)
	{
		return !EqualityComparer<DualBrush>.Default.Equals(left, right);
	}

	public override bool Equals(object obj)
	{
		if (obj is DualBrush)
		{
			return Equals((DualBrush)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = EqualityComparer<Brush>.Default.GetHashCode(Control);
		return ((hashCode << 5) + hashCode) ^ EqualityComparer<Brush>.Default.GetHashCode(Indicator);
	}
}
