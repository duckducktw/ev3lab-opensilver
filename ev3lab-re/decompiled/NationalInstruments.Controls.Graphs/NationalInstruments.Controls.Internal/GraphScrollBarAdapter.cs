using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal class GraphScrollBarAdapter : IGraphScrollBar
{
	private const double ShowThumb = 1.0;

	private const double HideThumb = -1.0;

	private readonly ScrollBar _bar;

	private readonly Orientation _orientation;

	public ScrollBar Bar => _bar;

	public Orientation Orientation
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _orientation;
		}
	}

	public double Value
	{
		get
		{
			return ((RangeBase)Bar).Value;
		}
		set
		{
			((RangeBase)Bar).Value = value;
		}
	}

	public double ViewportSize
	{
		get
		{
			return Bar.ViewportSize;
		}
		set
		{
			Bar.ViewportSize = value;
		}
	}

	public double LargeChange
	{
		get
		{
			return ((RangeBase)Bar).LargeChange;
		}
		set
		{
			((RangeBase)Bar).LargeChange = value;
		}
	}

	public double SmallChange
	{
		get
		{
			return ((RangeBase)Bar).SmallChange;
		}
		set
		{
			((RangeBase)Bar).SmallChange = value;
		}
	}

	public bool IsBarVisible
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((UIElement)Bar).Visibility == 0;
		}
		set
		{
			((UIElement)Bar).Visibility = ((!value) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	public bool IsThumbVisible
	{
		get
		{
			return ((RangeBase)Bar).Maximum == 1.0;
		}
		set
		{
			((RangeBase)Bar).Maximum = (value ? 1.0 : (-1.0));
		}
	}

	public object Tag
	{
		get
		{
			return ((FrameworkElement)Bar).Tag;
		}
		set
		{
			((FrameworkElement)Bar).Tag = value;
		}
	}

	public GraphScrollBarAdapter(ScrollBar bar, Orientation orientation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_bar = bar;
		_orientation = orientation;
		IsThumbVisible = false;
	}
}
