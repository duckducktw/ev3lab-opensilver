using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Internal;

internal sealed class GraphChildDragHelper
{
	internal delegate Point GetTargetScreenStart(Point mouseScreenStart, object context);

	internal delegate void OnDragMove(Point targetScreenCurrent, object context);

	internal delegate void OnDragComplete();

	public struct Vector
	{
		private double _x;

		private double _y;

		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Exists for compatibility with WPF type.")]
		public double X
		{
			get
			{
				return _x;
			}
			set
			{
				_x = value;
			}
		}

		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Exists for compatibility with WPF type.")]
		public double Y
		{
			get
			{
				return _y;
			}
			set
			{
				_y = value;
			}
		}

		public Vector(double x, double y)
		{
			_x = x;
			_y = y;
		}
	}

	private readonly GetTargetScreenStart _getTargetScreenStart;

	private readonly OnDragMove _onDragMove;

	private readonly OnDragComplete _onDragComplete;

	private IVectorRenderTarget _target;

	private FrameworkElement _element;

	private object _context;

	private Point _mouseStart;

	private Vector _targetOffset;

	internal IVectorRenderTarget Target
	{
		get
		{
			return _target;
		}
		set
		{
			if (!object.ReferenceEquals(_target, value))
			{
				_target = value;
				CancelDrag();
			}
		}
	}

	private bool IsDragging => _element != null;

	internal GraphChildDragHelper(GetTargetScreenStart getTargetScreenStart, OnDragMove onDragMove, object context)
	{
		_context = context;
		_getTargetScreenStart = getTargetScreenStart;
		_onDragMove = onDragMove;
	}

	internal GraphChildDragHelper(GetTargetScreenStart getTargetScreenStart, OnDragMove onDragMove, OnDragComplete onDragComplete, object context)
	{
		_context = context;
		_getTargetScreenStart = getTargetScreenStart;
		_onDragMove = onDragMove;
		_onDragComplete = onDragComplete;
	}

	internal RenderTargetOption[] GetMouseCallbacks()
	{
		MouseEventHandler throttledMouseMove = Throttle.MouseEvent(MouseMove);
		return new RenderTargetOption[4]
		{
			RenderTargetOption.CreateEvent(RenderTargetOptionsEvent.MouseLeftButtonDown, (object sender, EventArgs e) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected Obj, but got Unknown
				MouseLeftButtonDown(sender, (MouseButtonEventArgs)e);
			}),
			RenderTargetOption.CreateEvent(RenderTargetOptionsEvent.MouseLeftButtonUp, (object sender, EventArgs e) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected Obj, but got Unknown
				MouseLeftButtonUp(sender, (MouseButtonEventArgs)e);
			}),
			RenderTargetOption.CreateEvent(RenderTargetOptionsEvent.LostMouseCapture, (object sender, EventArgs e) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected Obj, but got Unknown
				LostMouseCapture(sender, (MouseEventArgs)e);
			}),
			RenderTargetOption.CreateEvent(RenderTargetOptionsEvent.MouseMove, (object sender, EventArgs e) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				throttledMouseMove.Invoke(sender, (MouseEventArgs)e);
			})
		};
	}

	internal void CancelDrag()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (IsDragging)
		{
			FrameworkElement element = _element;
			_element = null;
			ReleaseMouse(element);
			Point targetScreenCurrent = Add(_mouseStart, _targetOffset);
			_onDragMove(targetScreenCurrent, _context);
		}
	}

	private void MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDragging && Target != null)
		{
			FrameworkElement val = (FrameworkElement)sender;
			ReleaseMouse(val);
			if (((UIElement)val).CaptureMouse())
			{
				_mouseStart = ((MouseEventArgs)e).GetPosition((UIElement)(object)Target.Owner);
				Point point = _getTargetScreenStart(_mouseStart, _context);
				_targetOffset = Subtract(point, _mouseStart);
				_element = val;
				e.Handled = true;
			}
		}
	}

	private void MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (IsDragging)
		{
			Point position = e.GetPosition((UIElement)(object)Target.Owner);
			Point targetScreenCurrent = Add(position, _targetOffset);
			_onDragMove(targetScreenCurrent, _context);
		}
	}

	private void MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (IsDragging)
		{
			FrameworkElement element = _element;
			_element = null;
			e.Handled = true;
			ReleaseMouse(element);
			if (_onDragComplete != null)
			{
				_onDragComplete();
			}
		}
	}

	private void LostMouseCapture(object sender, MouseEventArgs e)
	{
		CancelDrag();
	}

	private static void ReleaseMouse(FrameworkElement element)
	{
		((UIElement)element).ReleaseMouseCapture();
	}

	public static Point Add(Point point, Vector vector)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(point.X + vector.X, point.Y + vector.Y);
	}

	public static Vector Subtract(Point point1, Point point2)
	{
		return new Vector(point1.X - point2.X, point1.Y - point2.Y);
	}
}
