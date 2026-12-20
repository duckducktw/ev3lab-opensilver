using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interactivity;

namespace Expression.Samples.Interactivity;

public class MouseGestureTrigger : TriggerBase<UIElement>
{
	public static readonly DependencyProperty GesturePointListProperty = DependencyProperty.Register("GesturePointListProperty", typeof(string), typeof(MouseGestureTrigger), new PropertyMetadata((object)null, (PropertyChangedCallback)OnGesturePointListChanged));

	private bool dragging;

	private List<Point> movements;

	private List<Point> gesture;

	public double ErrorThreshold { get; set; }

	public string GesturePointList
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(GesturePointListProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GesturePointListProperty, (object)value);
		}
	}

	private FrameworkElement AssociatedElement
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			return (FrameworkElement)AssociatedObject;
		}
	}

	public MouseGestureTrigger()
	{
		ErrorThreshold = 20.0;
	}

	private static void OnGesturePointListChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		MouseGestureTrigger mouseGestureTrigger = (MouseGestureTrigger)(object)obj;
		mouseGestureTrigger.gesture = new List<Point>();
		if (mouseGestureTrigger.GesturePointList == null)
		{
			return;
		}
		string[] array = mouseGestureTrigger.GesturePointList.Split(new char[1] { ';' });
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(new char[1] { ',' });
			try
			{
				mouseGestureTrigger.gesture.Add(new Point(double.Parse(array3[0]), double.Parse(array3[1])));
			}
			catch
			{
			}
		}
		mouseGestureTrigger.NormalizePointList(mouseGestureTrigger.gesture);
	}

	protected override void OnAttached()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		base.OnAttached();
		((UIElement)AssociatedElement).MouseLeftButtonDown += AssociatedElement_MouseLeftButtonDown;
	}

	protected override void OnDetaching()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		base.OnDetaching();
		((UIElement)AssociatedElement).MouseLeftButtonDown -= AssociatedElement_MouseLeftButtonDown;
		if (dragging)
		{
			StopDrag();
		}
	}

	private void AssociatedElement_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		movements = new List<Point>();
		AddPointToMovements(((MouseEventArgs)e).GetPosition((UIElement)(object)AssociatedElement));
		StartDrag();
	}

	private void AssociatedElement_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		StopDrag();
	}

	private void AssociatedElement_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AddPointToMovements(e.GetPosition((UIElement)(object)AssociatedElement));
	}

	private void AssociatedElement_LostMouseCapture(object sender, EventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		dragging = false;
		((UIElement)AssociatedElement).MouseMove -= AssociatedElement_MouseMove;
		((UIElement)AssociatedElement).MouseLeftButtonUp -= AssociatedElement_MouseLeftButtonUp;
		((UIElement)AssociatedElement).LostMouseCapture -= AssociatedElement_LostMouseCapture;
		if (CheckForGestureMatch())
		{
			InvokeActions(null);
		}
	}

	private void NormalizePointList(List<Point> points)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(points.Min((Point x) => x.X), points.Min((Point y) => y.Y));
		Point val2 = new Point(points.Max((Point x) => x.X), points.Max((Point y) => y.Y));
		Size val3 = new Size(val2.X - val.X, val2.Y - val.Y);
		for (int num = 0; num < points.Count; num++)
		{
			Point value = points[num];
			value.X -= val.X;
			value.Y -= val.Y;
			value.X /= val3.Width;
			value.Y /= val3.Height;
			points[num] = value;
		}
	}

	private void AddPointToMovements(Point point)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		movements.Add(point);
	}

	private void StartDrag()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		if (((UIElement)AssociatedElement).CaptureMouse())
		{
			dragging = true;
			((UIElement)AssociatedElement).MouseMove += AssociatedElement_MouseMove;
			((UIElement)AssociatedElement).MouseLeftButtonUp += AssociatedElement_MouseLeftButtonUp;
			((UIElement)AssociatedElement).LostMouseCapture += AssociatedElement_LostMouseCapture;
		}
	}

	private void StopDrag()
	{
		((UIElement)AssociatedElement).ReleaseMouseCapture();
	}

	private double GetDistance(Point p1, Point p2)
	{
		double num = p1.X - p2.X;
		double num2 = p1.Y - p2.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private Point GetParametricValue(List<Point> points, double t)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		double[] array = new double[points.Count];
		double num = 0.0;
		array[0] = 0.0;
		for (int i = 1; i < points.Count; i++)
		{
			array[i] = array[i - 1] + GetDistance(points[i], points[i - 1]);
		}
		num = array[points.Count - 1];
		for (int j = 0; j < points.Count; j++)
		{
			array[j] /= num;
		}
		for (int k = 0; k < points.Count - 1; k++)
		{
			if (t > array[k] && t <= array[k + 1])
			{
				double num2 = t - array[k];
				double num3 = 1.0 - num2;
				Point val = points[k];
				double num4 = num3 * val.X;
				Point val2 = points[k + 1];
				double num5 = num4 + num2 * val2.X;
				double num6 = 1.0 - num2;
				Point val3 = points[k];
				double num7 = num6 * val3.Y;
				Point val4 = points[k + 1];
				double num8 = num7 + num2 * val4.X;
				return new Point(num5, num8);
			}
		}
		return default;
	}

	private bool CheckForGestureMatch()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		NormalizePointList(movements);
		double num = 0.0;
		for (double num2 = 0.0; num2 < 1.0; num2 += 0.01)
		{
			Point parametricValue = GetParametricValue(gesture, num2);
			Point parametricValue2 = GetParametricValue(movements, num2);
			num += GetDistance(parametricValue, parametricValue2);
			if (num > ErrorThreshold)
			{
				return false;
			}
		}
		return true;
	}

	static MouseGestureTrigger()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
	}
}
