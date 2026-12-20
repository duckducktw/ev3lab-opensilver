using System;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.Core;

public class UIPosition
{
	public static readonly UIPosition InvalidPosition = new UIPosition(null, new Point(double.NaN, double.NaN));

	private UIElement _reference;

	private Point _position;

	private MouseEventArgs _eventArgs;

	public static bool AssertOnFallingBackToMousePosition { get; set; }

	public MouseEventArgs EventArgs => _eventArgs;

	public MouseEventArgs EventsArgs => _eventArgs;

	public UIPosition()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		_reference = (UIElement)(FrameworkElement)Application.Current.RootVisual;
		_position = Mouse.GetPosition(_reference);
	}

	public UIPosition(FrameworkElement reference, MouseEventArgs args)
	{
		_eventArgs = args;
	}

	public UIPosition(FrameworkElement reference, NationalInstruments.Core.Platform.Restricted.DragEventArgs args)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		_reference = (UIElement)(object)reference;
		_position = args.GetPosition(_reference);
	}

	public UIPosition(FrameworkElement reference)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		_reference = (UIElement)(object)reference;
		_position = Mouse.GetPosition((UIElement)(object)reference);
	}

	public UIPosition(UIElement reference, Point position)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_reference = reference;
		_position = position;
	}

	public Point GetPosition(UIElement reference)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_eventArgs != null)
		{
			_eventArgs.TryGetPosition(reference, out var pos);
			return pos;
		}
		if (_reference != null)
		{
			if (_reference == reference)
			{
				return _position;
			}
			try
			{
				return _reference.TranslatePoint(_position, reference);
			}
			catch (ArgumentException)
			{
			}
		}
		if (AssertOnFallingBackToMousePosition)
		{
			throw new InvalidOperationException("Falling back on Mouse.GetPosition() with AssertOnFallingBackToMousePosition set");
		}
		return Mouse.GetPosition(reference);
	}

	public UIPosition AddOffset(Point offset)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return new UIPosition(_reference, GetPosition(_reference).Offseted(offset.X, offset.Y));
	}

	public UIPosition AddOffset(UIElement reference, Point offset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return new UIPosition(reference, GetPosition(reference).Offseted(offset.X, offset.Y));
	}

	static UIPosition()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
	}
}
