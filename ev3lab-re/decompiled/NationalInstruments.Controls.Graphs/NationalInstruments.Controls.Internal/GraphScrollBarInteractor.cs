using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal class GraphScrollBarInteractor
{
	private const double SmallDelta = 0.2;

	private static readonly Range<double> _thumbRange = new Range<double>(1E-05, 0.99999);

	private readonly IGraphScrollBarInteractorTarget _target;

	private readonly IGraphScrollBar _bar;

	private double _oldScrollValue;

	private double? _scrollStart;

	public bool IsVisible => BarVisibility != GraphScrollBarVisibility.Hidden;

	private bool IsHorizontal
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)_bar.Orientation == 1;
		}
	}

	private RelativePosition BarPosition
	{
		get
		{
			if (!IsHorizontal)
			{
				return _target.VerticalScrollBarPosition;
			}
			return _target.HorizontalScrollBarPosition;
		}
	}

	private GraphScrollBarVisibility BarVisibility
	{
		get
		{
			if (!IsHorizontal)
			{
				return _target.VerticalScrollBarVisibility;
			}
			return _target.HorizontalScrollBarVisibility;
		}
	}

	public GraphScrollBarInteractor(IGraphScrollBarInteractorTarget target, IGraphScrollBar bar)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_target = target;
		_bar = bar;
		GraphScrollBarVisibility barVisibility = BarVisibility;
		_bar.IsBarVisible = barVisibility == GraphScrollBarVisibility.Visible;
		Orientation orientation = _bar.Orientation;
		RelativePosition barPosition = BarPosition;
		_target.AddBar(_bar, orientation, barPosition);
	}

	public void ReceiveScrollEvent(ScrollEventType eventType, double newValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		switch ((int)eventType)
		{
		case 5:
			if (!_scrollStart.HasValue)
			{
				_scrollStart = _oldScrollValue;
			}
			break;
		case 8:
			if (_scrollStart.HasValue)
			{
				double num = newValue - _scrollStart.Value;
				double panFactor2 = num / _bar.ViewportSize;
				Pan(panFactor2);
				_scrollStart = null;
			}
			break;
		case 0:
		case 1:
		case 2:
		case 3:
		{
			double panFactor;
			if ((int)eventType == 1 && _oldScrollValue >= _thumbRange.Maximum)
			{
				panFactor = 0.2;
			}
			else
			{
				panFactor = (((int)eventType != 0 || !(_oldScrollValue <= _thumbRange.Minimum)) ? ((newValue - _oldScrollValue) / _bar.ViewportSize) : (-0.2));
			}
			Pan(panFactor);
			break;
		}
		case 4:
		case 6:
		case 7:
			break;
		}
	}

	public void UpdateScrollBar(Range<double> dataRange)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(dataRange.Minimum, 0.0);
		double num2 = Math.Max(dataRange.Maximum, 1.0);
		double num3 = num2 - num;
		if (num3 == 1.0)
		{
			_bar.IsThumbVisible = false;
			bool isBarVisible = _bar.IsBarVisible;
			_bar.IsBarVisible = BarVisibility == GraphScrollBarVisibility.Visible;
			if (!_bar.IsBarVisible && isBarVisible)
			{
				_target.RemoveBar(_bar, _bar.Orientation, BarPosition);
			}
			return;
		}
		_bar.IsThumbVisible = true;
		bool isBarVisible2 = _bar.IsBarVisible;
		_bar.IsBarVisible = BarVisibility != GraphScrollBarVisibility.Hidden;
		if (_bar.IsBarVisible && !isBarVisible2)
		{
			_target.AddBar(_bar, _bar.Orientation, BarPosition);
		}
		double num4 = 1.0 / (num3 - 1.0);
		_bar.ViewportSize = num4;
		_bar.LargeChange = num4;
		_bar.SmallChange = num4 * 0.2;
		double num5 = _thumbRange.Clip((0.0 - num) / (num3 - 1.0));
		if (!IsHorizontal)
		{
			num5 = 1.0 - num5;
		}
		_oldScrollValue = num5;
		_bar.Value = num5;
	}

	public void ScrollBarVisibilityChanged(GraphScrollBarVisibility oldValue, GraphScrollBarVisibility newValue)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		_bar.IsBarVisible = newValue switch
		{
			GraphScrollBarVisibility.Auto => _bar.IsThumbVisible, 
			GraphScrollBarVisibility.Visible => true, 
			_ => false, 
		};
		bool flag = oldValue switch
		{
			GraphScrollBarVisibility.Auto => _bar.IsThumbVisible, 
			GraphScrollBarVisibility.Visible => true, 
			_ => false, 
		};
		if (_bar.IsBarVisible && !flag)
		{
			_target.AddBar(_bar, _bar.Orientation, BarPosition);
		}
		else if (!_bar.IsBarVisible && flag)
		{
			_target.RemoveBar(_bar, _bar.Orientation, BarPosition);
		}
	}

	public void ScrollBarPositionChanged(RelativePosition newValue)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		RelativePosition position = ((newValue == RelativePosition.Near) ? RelativePosition.Far : RelativePosition.Near);
		_target.RemoveBar(_bar, _bar.Orientation, position);
		_target.AddBar(_bar, _bar.Orientation, newValue);
		if ((int)_bar.Orientation == 0)
		{
			FlowDirection flowDirection = ((newValue == RelativePosition.Near) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight);
			((FrameworkElement)_bar.Bar).FlowDirection = flowDirection;
		}
	}

	private void Pan(double panFactor)
	{
		double xFactor;
		double yFactor;
		if (IsHorizontal)
		{
			xFactor = panFactor;
			yFactor = 0.0;
		}
		else
		{
			xFactor = 0.0;
			yFactor = 0.0 - panFactor;
		}
		_target.Pan(xFactor, yFactor);
	}
}
