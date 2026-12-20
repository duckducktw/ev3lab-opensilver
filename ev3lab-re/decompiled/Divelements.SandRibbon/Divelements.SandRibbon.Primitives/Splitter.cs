using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Divelements.SandRibbon.Primitives;

public class Splitter : ContentControl
{
	internal Point _x9c3c185e7046dc72;

	internal Point _x553716758a1079e0;

	private UIElement x0cded33fea2fa179;

	private DateTime xc7b169586e5e09c2;

	public static readonly DependencyProperty IsDraggingProperty = DependencyProperty.Register("IsDragging", typeof(bool), typeof(Splitter), new PropertyMetadata((PropertyChangedCallback)x1b4e4bd83a4926c9));

	private DragCompletedEventHandler xc7e03924a71e2af6;

	private DragDeltaEventHandler x0e6f08093efeaccd;

	private DragStartedEventHandler x177a57fef3fb6c98;

	[CompilerGenerated]
	private bool x1edce62aace8532a;

	public bool IsDragging
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsDraggingProperty);
		}
		internal set
		{
			((DependencyObject)this).SetValue(IsDraggingProperty, (object)value);
		}
	}

	internal UIElement x1f9e4fc6efbdfe39
	{
		get
		{
			return x0cded33fea2fa179;
		}
		set
		{
			x0cded33fea2fa179 = value;
		}
	}

	internal bool x41b6f11561b31448
	{
		[CompilerGenerated]
		get
		{
			return x1edce62aace8532a;
		}
		[CompilerGenerated]
		set
		{
			x1edce62aace8532a = value;
		}
	}

	public event DragCompletedEventHandler DragCompleted
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragCompletedEventHandler val = xc7e03924a71e2af6;
			DragCompletedEventHandler val2;
			do
			{
				val2 = val;
				DragCompletedEventHandler value2 = (DragCompletedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref xc7e03924a71e2af6, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragCompletedEventHandler val = xc7e03924a71e2af6;
			DragCompletedEventHandler val2;
			do
			{
				val2 = val;
				DragCompletedEventHandler value2 = (DragCompletedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref xc7e03924a71e2af6, value2, val2);
			}
			while (val != val2);
		}
	}

	public event DragDeltaEventHandler DragDelta
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragDeltaEventHandler val = x0e6f08093efeaccd;
			DragDeltaEventHandler val2;
			do
			{
				val2 = val;
				DragDeltaEventHandler value2 = (DragDeltaEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref x0e6f08093efeaccd, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragDeltaEventHandler val = x0e6f08093efeaccd;
			DragDeltaEventHandler val2;
			do
			{
				val2 = val;
				DragDeltaEventHandler value2 = (DragDeltaEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref x0e6f08093efeaccd, value2, val2);
			}
			while (val != val2);
		}
	}

	public event DragStartedEventHandler DragStarted
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragStartedEventHandler val = x177a57fef3fb6c98;
			DragStartedEventHandler val2;
			do
			{
				val2 = val;
				DragStartedEventHandler value2 = (DragStartedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref x177a57fef3fb6c98, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			DragStartedEventHandler val = x177a57fef3fb6c98;
			DragStartedEventHandler val2;
			do
			{
				val2 = val;
				DragStartedEventHandler value2 = (DragStartedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref x177a57fef3fb6c98, value2, val2);
			}
			while (val != val2);
		}
	}

	internal event EventHandler xe7b96db1194cce56;

	internal event EventHandler x513ee044244af56b;

	public Splitter()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(Splitter);
		((UIElement)this).LostMouseCapture += x9d7ceda6e59df8ce;
	}

	private void x9d7ceda6e59df8ce(object xe0292b9ed559da7d, MouseEventArgs xfbf34718e704c6bc)
	{
		CancelDrag();
	}

	public void CancelDrag()
	{
		if (IsDragging)
		{
			IsDragging = false;
			x66f1234d224430e9(x55ccc40af0be5859: true);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
	}

	private void x1a973dde6a2f88f5()
	{
	}

	private static void x1b4e4bd83a4926c9(DependencyObject x73f821c71fe1e676, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		(x73f821c71fe1e676 as Splitter).x1a973dde6a2f88f5();
	}

	protected virtual void OnBeforeDrag(EventArgs e)
	{
		if (xe7b96db1194cce56 != null)
		{
			xe7b96db1194cce56(this, e);
		}
	}

	protected virtual void OnDoubleClick(EventArgs e)
	{
		if (x513ee044244af56b != null)
		{
			x513ee044244af56b(this, e);
		}
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		if (((Control)this).IsEnabled)
		{
			x41b6f11561b31448 = true;
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		if (((Control)this).IsEnabled)
		{
			x41b6f11561b31448 = false;
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		base.OnMouseLeftButtonDown(e);
		if (e.Handled || IsDragging || !((Control)this).IsEnabled)
		{
			return;
		}
		if (DateTime.Now > xc7b169586e5e09c2.AddMilliseconds(500.0))
		{
			e.Handled = true;
			OnBeforeDrag((EventArgs)(object)e);
			((UIElement)this).CaptureMouse();
			IsDragging = true;
			_x9c3c185e7046dc72 = (_x553716758a1079e0 = ((MouseEventArgs)e).GetPosition(x1377b4f1773562cc()));
			bool flag = false;
			try
			{
				if (x177a57fef3fb6c98 != null)
				{
					x177a57fef3fb6c98.Invoke((object)this, new DragStartedEventArgs(_x9c3c185e7046dc72.X, _x9c3c185e7046dc72.Y));
				}
				flag = true;
			}
			finally
			{
				if (!flag)
				{
					CancelDrag();
				}
			}
			xc7b169586e5e09c2 = DateTime.Now;
		}
		else
		{
			OnDoubleClick(EventArgs.Empty);
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		if (!e.Handled && IsDragging && ((Control)this).IsEnabled)
		{
			e.Handled = true;
			IsDragging = false;
			((UIElement)this).ReleaseMouseCapture();
			x66f1234d224430e9(x55ccc40af0be5859: false);
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		base.OnMouseMove(e);
		if (!IsDragging)
		{
			return;
		}
		Point position = e.GetPosition(x1377b4f1773562cc());
		if (position != _x553716758a1079e0)
		{
			DragDeltaEventHandler val = x0e6f08093efeaccd;
			if (val != null)
			{
				val.Invoke((object)this, new DragDeltaEventArgs(position.X - _x553716758a1079e0.X, position.Y - _x553716758a1079e0.Y));
			}
			_x553716758a1079e0 = position;
		}
	}

	private void x66f1234d224430e9(bool x55ccc40af0be5859)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		DragCompletedEventHandler val = xc7e03924a71e2af6;
		if (val != null)
		{
			DragCompletedEventArgs e = new DragCompletedEventArgs(_x553716758a1079e0.X - _x9c3c185e7046dc72.X, _x553716758a1079e0.Y - _x9c3c185e7046dc72.Y, x55ccc40af0be5859);
			val.Invoke((object)this, e);
		}
	}

	private UIElement x1377b4f1773562cc()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		if (x1f9e4fc6efbdfe39 != null)
		{
			return x1f9e4fc6efbdfe39;
		}
		return (UIElement)((FrameworkElement)this).Parent;
	}

	static Splitter()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
