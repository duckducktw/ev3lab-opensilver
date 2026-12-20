using System;
using System.ComponentModel;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Divelements.SandDock.Primitives;
using Divelements.SandDock.Properties;

namespace Divelements.SandDock;

[TemplateVisualState(GroupName = "WindowStyle", Name = "ToolWindow")]
[TemplateVisualState(GroupName = "WindowState", Name = "Restored")]
[TemplateVisualState(GroupName = "FocusState", Name = "FocusWithout")]
[TemplateVisualState(GroupName = "WindowStyle", Name = "Normal")]
[TemplateVisualState(GroupName = "WindowState", Name = "Maximized")]
[TemplateVisualState(GroupName = "FocusState", Name = "FocusWithin")]
public class Window : ContentControl
{
	private class x98a42f517ae848c8
	{
		public double x96b324f8e95990d7;

		public double x4c310e0b5e53687f;

		public double xb2b7d0db9c0623e1;

		public double x6f3b7be009ef383c;
	}

	private class xf8b5f4a600fbe14f
	{
		public bool x419ba17a5322627b;

		public bool xe360b1885d8d4a41;

		public bool x72d92bd1aff02e37;

		public bool x9bcb07e204e30218;

		public double x642e95859ad9ee54;

		public double x9a5f4bf92c538817;

		public double x96b324f8e95990d7;

		public double x4c310e0b5e53687f;

		public double x95bdd5bb19ddd83c;

		public double xcfa30e06551111e7;

		public WindowHost x1baca26d6ac2138d;
	}

	private enum x9b884e7634bf3683
	{
		xe360b1885d8d4a41,
		x46c964a11610fa46,
		x419ba17a5322627b,
		xbedfa137d9910ba4,
		x9bcb07e204e30218,
		x2ec8395d97ae50dc,
		x72d92bd1aff02e37,
		xc3ae914e60da748f
	}

	private const double x16b6f37a3a46ffc6 = 10.0;

	public static readonly DependencyProperty TitleProperty;

	public static readonly DependencyProperty InitialPositionProperty;

	public static readonly DependencyProperty WindowStyleProperty;

	public static readonly DependencyProperty WindowStateProperty;

	public static readonly DependencyProperty IconProperty;

	private Button x2e60aaa15fd6f539;

	private Button xc559f176ed9e3613;

	private Button x432a2c54cb18b64a;

	private Splitter x9f6e0c398309d076;

	private Splitter xdc8fadfb5db228fd;

	private Splitter xd2d024b95e606f80;

	private Splitter x1899448b049fb7ef;

	private Splitter x63b29132078ca242;

	private Splitter x9bc442f04fecc1ee;

	private ContentPresenter xdb486b191df25082;

	private RowDefinition xfcfe7fbaccc9ff2a;

	private ColumnDefinition x02dd4472e6f50b19;

	private Image x244c406db3e59dad;

	private x98a42f517ae848c8 x3f934ea3756f0256;

	private xf8b5f4a600fbe14f xcbe3d3f6a70b0b8f;

	private Window xbef96e58de3ddaba;

	private bool x3ed6faf24e8139c7;

	private bool xf3370fea544661df = true;

	private bool xf63c8a3eb659488e = true;

	private bool x79f25a531eefa481;

	private bool x6b4f74297b5f1df7;

	private bool xe7e80a900ba67f0b = true;

	private DialogResult xfb457f97ed858a60;

	private bool x5e31909294ddd6e5;

	private Storyboard x7f88faafadce6f95;

	private Control xaeb81c2b81a3530a;

	private DateTime x4c181b0baebff907 = DateTime.MinValue;

	private ResizeMode xe41fca374d04b76e = ResizeMode.CanResize;

	private EventHandler x289bf94a509dd84c;

	private EventHandler<CancelEventArgs> xb451d7f50d849473;

	private EventHandler xb86217187087bf28;

	private Storyboard x9de440a9cd1b1085
	{
		get
		{
			return x7f88faafadce6f95;
		}
		set
		{
			if (value != x7f88faafadce6f95)
			{
				if (x7f88faafadce6f95 != null)
				{
					((Timeline)x7f88faafadce6f95).Completed -= xdd4764b0ef49c84d;
				}
				x7f88faafadce6f95 = value;
				if (x7f88faafadce6f95 != null)
				{
					((Timeline)x7f88faafadce6f95).Completed += xdd4764b0ef49c84d;
					x7f88faafadce6f95.Begin();
				}
			}
		}
	}

	public ImageSource Icon
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(IconProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IconProperty, (object)value);
		}
	}

	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TitleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

	public WindowStyle WindowStyle
	{
		get
		{
			return (WindowStyle)((DependencyObject)this).GetValue(WindowStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WindowStyleProperty, (object)value);
		}
	}

	public WindowState WindowState
	{
		get
		{
			return (WindowState)((DependencyObject)this).GetValue(WindowStateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WindowStateProperty, (object)value);
		}
	}

	public InitialWindowPosition InitialPosition
	{
		get
		{
			return (InitialWindowPosition)((DependencyObject)this).GetValue(InitialPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InitialPositionProperty, (object)value);
		}
	}

	public bool IsActive
	{
		get
		{
			return x6b4f74297b5f1df7;
		}
		private set
		{
			if (value != x6b4f74297b5f1df7)
			{
				x6b4f74297b5f1df7 = value;
				xa1ecbf9bb9a474ee();
				if (IsActive)
				{
					x63491667e252563e();
					OnActivated(EventArgs.Empty);
				}
			}
		}
	}

	internal DateTime xfc9137b6a9651dc4 => x4c181b0baebff907;

	public Window ParentWindow
	{
		get
		{
			return xbef96e58de3ddaba;
		}
		set
		{
			if (value == this)
			{
				throw new ArgumentException("value");
			}
			xbef96e58de3ddaba = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Control FocusControl
	{
		get
		{
			return xaeb81c2b81a3530a;
		}
		set
		{
			xaeb81c2b81a3530a = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public DialogResult DialogResult
	{
		get
		{
			return xfb457f97ed858a60;
		}
		set
		{
			if (value != xfb457f97ed858a60)
			{
				xfb457f97ed858a60 = value;
				if (IsOpen && IsModal && value != DialogResult.None)
				{
					Close();
				}
			}
		}
	}

	[DefaultValue(true)]
	public bool ShowMinMaxButtons
	{
		get
		{
			return xe7e80a900ba67f0b;
		}
		set
		{
			if (value != xe7e80a900ba67f0b)
			{
				xe7e80a900ba67f0b = value;
				x23fa1b2795d04f57();
			}
		}
	}

	public bool IsModal
	{
		get
		{
			return x3ed6faf24e8139c7;
		}
		internal set
		{
			x3ed6faf24e8139c7 = value;
		}
	}

	public bool IsOpen
	{
		get
		{
			return x79f25a531eefa481;
		}
		private set
		{
			x79f25a531eefa481 = value;
		}
	}

	[DefaultValue(true)]
	public bool AllowMove
	{
		get
		{
			return xf3370fea544661df;
		}
		set
		{
			xf3370fea544661df = value;
		}
	}

	[DefaultValue(typeof(ResizeMode), "CanResize")]
	public ResizeMode ResizeMode
	{
		get
		{
			return xe41fca374d04b76e;
		}
		set
		{
			if (value != xe41fca374d04b76e)
			{
				xe41fca374d04b76e = value;
				x964d1ff0e41c4aeb();
				x23fa1b2795d04f57();
			}
		}
	}

	[DefaultValue(true)]
	public bool ShowActivated
	{
		get
		{
			return xf63c8a3eb659488e;
		}
		set
		{
			xf63c8a3eb659488e = value;
		}
	}

	public event EventHandler Closed
	{
		add
		{
			EventHandler eventHandler = x289bf94a509dd84c;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x289bf94a509dd84c, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = x289bf94a509dd84c;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x289bf94a509dd84c, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CancelEventArgs> Closing
	{
		add
		{
			EventHandler<CancelEventArgs> eventHandler = xb451d7f50d849473;
			EventHandler<CancelEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CancelEventArgs> value2 = (EventHandler<CancelEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xb451d7f50d849473, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<CancelEventArgs> eventHandler = xb451d7f50d849473;
			EventHandler<CancelEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CancelEventArgs> value2 = (EventHandler<CancelEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xb451d7f50d849473, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler Activated
	{
		add
		{
			EventHandler eventHandler = xb86217187087bf28;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xb86217187087bf28, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = xb86217187087bf28;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref xb86217187087bf28, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static Window()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(Window), new PropertyMetadata((object)string.Empty));
		InitialPositionProperty = DependencyProperty.Register("InitialPosition", typeof(InitialWindowPosition), typeof(Window), new PropertyMetadata((object)InitialWindowPosition.Manual));
		WindowStyleProperty = DependencyProperty.Register("WindowStyle", typeof(WindowStyle), typeof(Window), new PropertyMetadata((object)WindowStyle.Normal, (PropertyChangedCallback)x8b12c4c26875e44f));
		WindowStateProperty = DependencyProperty.Register("WindowState", typeof(WindowState), typeof(Window), new PropertyMetadata((object)WindowState.Restored, (PropertyChangedCallback)x3c3c4302396e3cb3));
		IconProperty = DependencyProperty.Register("Icon", typeof(ImageSource), typeof(Window), new PropertyMetadata((object)null, (PropertyChangedCallback)x9357732ef826efc2));
	}

	public Window()
	{
		base.DefaultStyleKey = typeof(Window);
		((Control)this).TabNavigation = (KeyboardNavigationMode)0;
	}

	public Window(string title, UIElement content)
		: this()
	{
		Title = title;
		((ContentControl)this).Content = content;
	}

	protected internal virtual void OnLocationChanged()
	{
	}

	protected internal virtual void OnSizeChanged()
	{
	}

	public override void OnApplyTemplate()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected Obj, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected Obj, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected Obj, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected Obj, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (false)
		{
			goto IL_000c;
		}
		goto IL_03a1;
		IL_000c:
		((ButtonBase)x432a2c54cb18b64a).Click += x0721451d67e7e353;
		goto IL_0023;
		IL_0023:
		if (xdc8fadfb5db228fd != null)
		{
			xdc8fadfb5db228fd.x513ee044244af56b += xdf4d17b56940cb9c;
		}
		if (x9f6e0c398309d076 != null)
		{
			x9f6e0c398309d076.DragStarted += xb4986de99517a7a1;
			x9f6e0c398309d076.DragDelta += x6c43f0cfe976c745;
			x9f6e0c398309d076.DragCompleted += x4facab2a87157d43;
			x9f6e0c398309d076.xe7b96db1194cce56 += xac8608a008546e1c;
			if (false)
			{
				goto IL_01e8;
			}
			x9f6e0c398309d076.x513ee044244af56b += x8e2984c2189abd29;
		}
		x07e7970fb0e62223(new Splitter[4] { xd2d024b95e606f80, x1899448b049fb7ef, x63b29132078ca242, x9bc442f04fecc1ee });
		x964d1ff0e41c4aeb();
		x70259b55dbf09c13();
		x23fa1b2795d04f57();
		xa1ecbf9bb9a474ee();
		x4cfdf6327cb258bd();
		x4001c8c538a9ed46();
		x89267b9226986751();
		x94abc8b54e17fcf4();
		if (false)
		{
			goto IL_03a1;
		}
		return;
		IL_0233:
		((ButtonBase)x432a2c54cb18b64a).Click -= x0721451d67e7e353;
		goto IL_024a;
		IL_01ff:
		if (xc559f176ed9e3613 != null)
		{
			((ButtonBase)xc559f176ed9e3613).Click += xd656d4edc47b5df9;
		}
		goto IL_021e;
		IL_024a:
		if (xdc8fadfb5db228fd != null)
		{
			xdc8fadfb5db228fd.x513ee044244af56b -= xdf4d17b56940cb9c;
		}
		if (x9f6e0c398309d076 != null)
		{
			x9f6e0c398309d076.DragStarted -= xb4986de99517a7a1;
			if (false)
			{
				goto IL_021e;
			}
			x9f6e0c398309d076.DragDelta -= x6c43f0cfe976c745;
			x9f6e0c398309d076.DragCompleted -= x4facab2a87157d43;
			x9f6e0c398309d076.xe7b96db1194cce56 -= xac8608a008546e1c;
			x9f6e0c398309d076.x513ee044244af56b -= x8e2984c2189abd29;
		}
		x70a80b9808dd3e66(new Splitter[4] { xd2d024b95e606f80, x1899448b049fb7ef, x63b29132078ca242, x9bc442f04fecc1ee });
		DependencyObject templateChild = base.GetTemplateChild("CloseButton");
		x2e60aaa15fd6f539 = (Button)(object)((templateChild is Button) ? templateChild : null);
		x9f6e0c398309d076 = base.GetTemplateChild("MoveSplitter") as Splitter;
		xd2d024b95e606f80 = base.GetTemplateChild("RightEdgeSplitter") as Splitter;
		x1899448b049fb7ef = base.GetTemplateChild("LeftEdgeSplitter") as Splitter;
		x63b29132078ca242 = base.GetTemplateChild("TopEdgeSplitter") as Splitter;
		x9bc442f04fecc1ee = base.GetTemplateChild("BottomEdgeSplitter") as Splitter;
		DependencyObject templateChild2 = base.GetTemplateChild("ContentPresenter");
		xdb486b191df25082 = (ContentPresenter)(object)((templateChild2 is ContentPresenter) ? templateChild2 : null);
		DependencyObject templateChild3 = base.GetTemplateChild("ContentRow");
		xfcfe7fbaccc9ff2a = (RowDefinition)(object)((templateChild3 is RowDefinition) ? templateChild3 : null);
		DependencyObject templateChild4 = base.GetTemplateChild("ContentColumn");
		x02dd4472e6f50b19 = (ColumnDefinition)(object)((templateChild4 is ColumnDefinition) ? templateChild4 : null);
		DependencyObject templateChild5 = base.GetTemplateChild("SystemIcon");
		x244c406db3e59dad = (Image)(object)((templateChild5 is Image) ? templateChild5 : null);
		DependencyObject templateChild6 = base.GetTemplateChild("MinimizeButton");
		xc559f176ed9e3613 = (Button)(object)((templateChild6 is Button) ? templateChild6 : null);
		DependencyObject templateChild7 = base.GetTemplateChild("MaximizeButton");
		x432a2c54cb18b64a = (Button)(object)((templateChild7 is Button) ? templateChild7 : null);
		xdc8fadfb5db228fd = base.GetTemplateChild("SystemIconSplitter") as Splitter;
		if (x2e60aaa15fd6f539 != null)
		{
			goto IL_01e8;
		}
		goto IL_01ff;
		IL_01e8:
		((ButtonBase)x2e60aaa15fd6f539).Click += x2d69679d5d0c03de;
		goto IL_01ff;
		IL_021e:
		if (x432a2c54cb18b64a == null)
		{
			goto IL_0023;
		}
		if (4 == 0)
		{
			goto IL_0233;
		}
		if (0 == 0)
		{
			goto IL_000c;
		}
		goto IL_038f;
		IL_03a1:
		if (x2e60aaa15fd6f539 != null)
		{
			((ButtonBase)x2e60aaa15fd6f539).Click -= x2d69679d5d0c03de;
		}
		if (xc559f176ed9e3613 != null)
		{
			((ButtonBase)xc559f176ed9e3613).Click -= xd656d4edc47b5df9;
		}
		goto IL_038f;
		IL_038f:
		if (x432a2c54cb18b64a != null)
		{
			goto IL_0233;
		}
		goto IL_024a;
	}

	private void x94abc8b54e17fcf4()
	{
		if (x432a2c54cb18b64a != null)
		{
			if (WindowState == WindowState.Maximized)
			{
				ToolTipService.SetToolTip((DependencyObject)(object)x432a2c54cb18b64a, (object)"Restore");
			}
			else
			{
				ToolTipService.SetToolTip((DependencyObject)(object)x432a2c54cb18b64a, (object)"Maximize");
			}
		}
		if (xc559f176ed9e3613 != null)
		{
			if (WindowState == WindowState.Minimized)
			{
				ToolTipService.SetToolTip((DependencyObject)(object)xc559f176ed9e3613, (object)"Restore");
			}
			else
			{
				ToolTipService.SetToolTip((DependencyObject)(object)xc559f176ed9e3613, (object)"Minimize");
			}
		}
	}

	private void xdf4d17b56940cb9c(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		Close();
	}

	private void x23fa1b2795d04f57()
	{
		if (ShowMinMaxButtons && WindowStyle == WindowStyle.Normal && (ResizeMode == ResizeMode.CanResize || ResizeMode == ResizeMode.CanMinimize))
		{
			if (xc559f176ed9e3613 != null)
			{
				((UIElement)xc559f176ed9e3613).Visibility = (Visibility)0;
			}
			if (x432a2c54cb18b64a != null)
			{
				((UIElement)x432a2c54cb18b64a).Visibility = (Visibility)0;
				((Control)x432a2c54cb18b64a).IsEnabled = ResizeMode == ResizeMode.CanResize;
			}
		}
		else
		{
			if (xc559f176ed9e3613 != null)
			{
				((UIElement)xc559f176ed9e3613).Visibility = (Visibility)1;
			}
			if (x432a2c54cb18b64a != null)
			{
				((UIElement)x432a2c54cb18b64a).Visibility = (Visibility)1;
			}
		}
	}

	private void x0721451d67e7e353(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (WindowState == WindowState.Maximized)
		{
			WindowState = WindowState.Restored;
		}
		else
		{
			WindowState = WindowState.Maximized;
		}
		BringToFront();
		Activate();
	}

	private void xd656d4edc47b5df9(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (WindowState == WindowState.Minimized)
		{
			WindowState = WindowState.Restored;
			BringToFront();
			Activate();
		}
		else
		{
			WindowState = WindowState.Minimized;
		}
	}

	private void x89267b9226986751()
	{
		if (x244c406db3e59dad != null)
		{
			if (WindowStyle == WindowStyle.Normal && Icon != null)
			{
				((UIElement)x244c406db3e59dad).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)x244c406db3e59dad).Visibility = (Visibility)1;
			}
		}
	}

	private void x8e2984c2189abd29(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		if (ShowMinMaxButtons && WindowStyle == WindowStyle.Normal && (ResizeMode == ResizeMode.CanResize || ResizeMode == ResizeMode.CanMinimize))
		{
			if (WindowState == WindowState.Restored && ResizeMode == ResizeMode.CanResize)
			{
				WindowState = WindowState.Maximized;
			}
			else
			{
				WindowState = WindowState.Restored;
			}
		}
	}

	private void x4001c8c538a9ed46()
	{
		VisualStateManager.GoToState((Control)(object)this, WindowState.ToString(), false);
	}

	private void x964d1ff0e41c4aeb()
	{
		bool flag = ResizeMode == ResizeMode.CanResize && WindowState == WindowState.Restored;
		if (xd2d024b95e606f80 != null)
		{
			((FrameworkElement)xd2d024b95e606f80).Cursor = (flag ? Cursors.SizeWE : Cursors.Arrow);
		}
		if (x1899448b049fb7ef != null)
		{
			((FrameworkElement)x1899448b049fb7ef).Cursor = (flag ? Cursors.SizeWE : Cursors.Arrow);
		}
		if (x63b29132078ca242 != null)
		{
			((FrameworkElement)x63b29132078ca242).Cursor = (flag ? Cursors.SizeNS : Cursors.Arrow);
		}
		if (x9bc442f04fecc1ee != null)
		{
			((FrameworkElement)x9bc442f04fecc1ee).Cursor = (flag ? Cursors.SizeNS : Cursors.Arrow);
		}
	}

	private void x4cfdf6327cb258bd()
	{
		VisualStateManager.GoToState((Control)(object)this, WindowStyle.ToString(), false);
	}

	private void xa1ecbf9bb9a474ee()
	{
		VisualStateManager.GoToState((Control)(object)this, IsActive ? "FocusWithin" : "FocusWithout", false);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((int)e.Key == 8 && IsModal)
		{
			DialogResult = DialogResult.Cancel;
			e.Handled = true;
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		BringToFront();
		Activate();
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		IsActive = xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)this);
		BringToFront();
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		IsActive = xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)this);
	}

	private void x2d69679d5d0c03de(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		Close();
	}

	internal void x68223efdffcb6c90()
	{
		x70259b55dbf09c13();
	}

	private void x70259b55dbf09c13()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (x02dd4472e6f50b19 == null || xfcfe7fbaccc9ff2a == null)
		{
			return;
		}
		Size restoredSize = WindowHost.GetRestoredSize(this);
		if (WindowState == WindowState.Restored && !restoredSize.IsEmpty)
		{
			if (double.IsNaN(restoredSize.Width))
			{
				x02dd4472e6f50b19.Width = default;
			}
			else
			{
				x02dd4472e6f50b19.Width = new GridLength(restoredSize.Width);
			}
			if (double.IsNaN(restoredSize.Height))
			{
				xfcfe7fbaccc9ff2a.Height = default;
			}
			else
			{
				xfcfe7fbaccc9ff2a.Height = new GridLength(restoredSize.Height);
			}
		}
		else if (WindowState == WindowState.Minimized)
		{
			x02dd4472e6f50b19.Width = new GridLength(150.0);
			xfcfe7fbaccc9ff2a.Height = new GridLength(0.0);
		}
		else
		{
			x02dd4472e6f50b19.Width = new GridLength(1.0, (GridUnitType)2);
			xfcfe7fbaccc9ff2a.Height = new GridLength(1.0, (GridUnitType)2);
		}
	}

	private void x632180be64244e2e()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		if (WindowState == WindowState.Restored && (double.IsNaN(WindowHost.GetX((UIElement)(object)this)) || double.IsNaN(WindowHost.GetY((UIElement)(object)this))) && VisualTreeHelper.GetParent((DependencyObject)(object)this) is WindowHost windowHost)
		{
			Point val = ((UIElement)this).TransformToVisual((UIElement)(object)windowHost).Transform(new Point(0.0, 0.0));
			WindowHost.SetX((UIElement)(object)this, val.X);
			WindowHost.SetY((UIElement)(object)this, val.Y);
		}
		if (xdb486b191df25082 == null)
		{
			return;
		}
		Size restoredSize = WindowHost.GetRestoredSize(this);
		if (restoredSize.IsEmpty)
		{
			WindowHost.SetRestoredSize(this, ((UIElement)xdb486b191df25082).RenderSize);
		}
		Size restoredSize2 = WindowHost.GetRestoredSize(this);
		if (double.IsNaN(restoredSize2.Width) || double.IsNaN(restoredSize2.Height))
		{
			if (double.IsNaN(restoredSize2.Width))
			{
				Size renderSize = ((UIElement)xdb486b191df25082).RenderSize;
				restoredSize2.Width = renderSize.Width;
			}
			if (double.IsNaN(restoredSize2.Height))
			{
				Size renderSize2 = ((UIElement)xdb486b191df25082).RenderSize;
				restoredSize2.Height = renderSize2.Height;
			}
			WindowHost.SetRestoredSize(this, restoredSize2);
		}
	}

	private void x70a80b9808dd3e66(Splitter[] x366d4cf7098f9c63)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		foreach (Splitter splitter in x366d4cf7098f9c63)
		{
			if (splitter != null)
			{
				((UIElement)splitter).MouseMove -= xe0a4762f981efdbf;
				splitter.DragStarted -= xec962ed8a2a581ff;
				splitter.DragDelta -= xf38f8781427b75a9;
				splitter.DragCompleted -= x9166876af6e0ff19;
				splitter.xe7b96db1194cce56 -= x2267224e7ae9d8bd;
			}
		}
	}

	private void x07e7970fb0e62223(Splitter[] x366d4cf7098f9c63)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		foreach (Splitter splitter in x366d4cf7098f9c63)
		{
			if (splitter != null)
			{
				((UIElement)splitter).MouseMove += xe0a4762f981efdbf;
				splitter.DragStarted += xec962ed8a2a581ff;
				splitter.DragDelta += xf38f8781427b75a9;
				splitter.DragCompleted += x9166876af6e0ff19;
				splitter.xe7b96db1194cce56 += x2267224e7ae9d8bd;
			}
		}
	}

	private void xe0a4762f981efdbf(object xe0292b9ed559da7d, MouseEventArgs xfbf34718e704c6bc)
	{
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		Splitter splitter = (Splitter)xe0292b9ed559da7d;
		bool flag = ResizeMode == ResizeMode.CanResize && WindowState == WindowState.Restored;
		double y = default;
		double num = default;
		double num2 = default;
		double x = default;
		if ((uint)y + (uint)num >= 0)
		{
			num = Math.Min(((FrameworkElement)this).ActualHeight / 3.0, 15.0);
			num2 = Math.Min(((FrameworkElement)this).ActualWidth / 3.0, 15.0);
			Point position = xfbf34718e704c6bc.GetPosition((UIElement)(object)splitter);
			x = position.X;
			Point position2 = xfbf34718e704c6bc.GetPosition((UIElement)(object)splitter);
			y = position2.Y;
		}
		if (xe0292b9ed559da7d == xd2d024b95e606f80 && flag)
		{
			if (y >= 0.0 && y <= num)
			{
				((FrameworkElement)splitter).Cursor = x17dd4a705ef6cb0a("SizeNESW", Cursors.SizeWE);
			}
			else if (y >= ((FrameworkElement)xd2d024b95e606f80).ActualHeight - num && y <= ((FrameworkElement)xd2d024b95e606f80).ActualHeight)
			{
				((FrameworkElement)splitter).Cursor = x17dd4a705ef6cb0a("SizeNWSE", Cursors.SizeWE);
				if ((uint)num > uint.MaxValue)
				{
					return;
				}
			}
			else
			{
				((FrameworkElement)splitter).Cursor = Cursors.SizeWE;
			}
		}
		if (xe0292b9ed559da7d == x1899448b049fb7ef && flag)
		{
			if (y >= 0.0 && y <= num)
			{
				((FrameworkElement)splitter).Cursor = x17dd4a705ef6cb0a("SizeNWSE", Cursors.SizeWE);
			}
			else if (!(y >= ((FrameworkElement)x1899448b049fb7ef).ActualHeight - num) || !(y <= ((FrameworkElement)x1899448b049fb7ef).ActualHeight))
			{
				((FrameworkElement)splitter).Cursor = Cursors.SizeWE;
			}
			else
			{
				((FrameworkElement)splitter).Cursor = x17dd4a705ef6cb0a("SizeNESW", Cursors.SizeWE);
			}
		}
		if (xe0292b9ed559da7d == x63b29132078ca242 && flag)
		{
			if (x >= 0.0 && x <= num2)
			{
				((FrameworkElement)splitter).Cursor = x17dd4a705ef6cb0a("SizeNWSE", Cursors.SizeNS);
			}
			else if (x >= ((FrameworkElement)x63b29132078ca242).ActualWidth - num2 && x <= ((FrameworkElement)x63b29132078ca242).ActualWidth)
			{
				((FrameworkElement)splitter).Cursor = x17dd4a705ef6cb0a("SizeNESW", Cursors.SizeNS);
			}
			else
			{
				((FrameworkElement)splitter).Cursor = Cursors.SizeNS;
			}
		}
		if (xe0292b9ed559da7d == x9bc442f04fecc1ee && flag)
		{
			if (x >= 0.0 && x <= num2)
			{
				((FrameworkElement)splitter).Cursor = x17dd4a705ef6cb0a("SizeNESW", Cursors.SizeNS);
			}
			else if (x >= ((FrameworkElement)x9bc442f04fecc1ee).ActualWidth - num2 && x <= ((FrameworkElement)x9bc442f04fecc1ee).ActualWidth)
			{
				((FrameworkElement)splitter).Cursor = x17dd4a705ef6cb0a("SizeNWSE", Cursors.SizeNS);
			}
			else
			{
				((FrameworkElement)splitter).Cursor = Cursors.SizeNS;
			}
		}
	}

	private Cursor x17dd4a705ef6cb0a(string xc15bd84e01929885, Cursor xe110b2734fd23f8c)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		PropertyInfo property = typeof(Cursors).GetProperty(xc15bd84e01929885, BindingFlags.Static | BindingFlags.Public);
		if ((object)property != null)
		{
			return (Cursor)property.GetValue(null, null);
		}
		return xe110b2734fd23f8c;
	}

	private void x2267224e7ae9d8bd(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		Splitter splitter = (Splitter)xe0292b9ed559da7d;
		DependencyObject parent = ((FrameworkElement)this).Parent;
		splitter.x1f9e4fc6efbdfe39 = (UIElement)(object)((parent is UIElement) ? parent : null);
		BringToFront();
		Activate();
		if (ResizeMode == ResizeMode.CanResize && WindowState == WindowState.Restored)
		{
			x632180be64244e2e();
		}
	}

	private void x9166876af6e0ff19(object xe0292b9ed559da7d, DragCompletedEventArgs xfbf34718e704c6bc)
	{
		xcbe3d3f6a70b0b8f = null;
	}

	private void xf38f8781427b75a9(object xe0292b9ed559da7d, DragDeltaEventArgs xfbf34718e704c6bc)
	{
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (xcbe3d3f6a70b0b8f == null)
		{
			return;
		}
		double num2 = default;
		double num = default;
		if ((uint)num + (uint)num2 > uint.MaxValue)
		{
			goto IL_0026;
		}
		xcbe3d3f6a70b0b8f.x642e95859ad9ee54 += xfbf34718e704c6bc.HorizontalChange;
		xcbe3d3f6a70b0b8f.x9a5f4bf92c538817 += xfbf34718e704c6bc.VerticalChange;
		double num4 = default;
		double num3 = default;
		if (3 != 0)
		{
			num2 = 0.0;
			num3 = 0.0;
			num4 = 0.0;
			num = 0.0;
			if (xcbe3d3f6a70b0b8f.x419ba17a5322627b)
			{
				num4 = xcbe3d3f6a70b0b8f.x642e95859ad9ee54;
				double val = num4;
				Size renderSize = ((UIElement)xcbe3d3f6a70b0b8f.x1baca26d6ac2138d).RenderSize;
				num4 = Math.Min(val, renderSize.Width - xcbe3d3f6a70b0b8f.x95bdd5bb19ddd83c);
				num4 = Math.Max(num4, 100.0 - xcbe3d3f6a70b0b8f.x95bdd5bb19ddd83c);
			}
			if (xcbe3d3f6a70b0b8f.x72d92bd1aff02e37)
			{
				num2 = xcbe3d3f6a70b0b8f.x642e95859ad9ee54;
				double val2 = num2;
				double x95bdd5bb19ddd83c = xcbe3d3f6a70b0b8f.x95bdd5bb19ddd83c;
				Size renderSize2 = ((UIElement)xcbe3d3f6a70b0b8f.x1baca26d6ac2138d).RenderSize;
				num2 = Math.Max(val2, x95bdd5bb19ddd83c - renderSize2.Width);
				num2 = Math.Min(num2, xcbe3d3f6a70b0b8f.x95bdd5bb19ddd83c - 100.0);
				num4 = 0.0 - num2;
			}
			if (xcbe3d3f6a70b0b8f.xe360b1885d8d4a41)
			{
				num3 = xcbe3d3f6a70b0b8f.x9a5f4bf92c538817;
				double val3 = num3;
				double xcfa30e06551111e = xcbe3d3f6a70b0b8f.xcfa30e06551111e7;
				Size renderSize3 = ((UIElement)xcbe3d3f6a70b0b8f.x1baca26d6ac2138d).RenderSize;
				num3 = Math.Max(val3, xcfa30e06551111e - renderSize3.Height);
				num3 = Math.Min(num3, xcbe3d3f6a70b0b8f.xcfa30e06551111e7 - 100.0);
				num = 0.0 - num3;
			}
			if (!xcbe3d3f6a70b0b8f.x9bcb07e204e30218)
			{
				goto IL_015c;
			}
			num = xcbe3d3f6a70b0b8f.x9a5f4bf92c538817;
			double val4 = num;
			Size renderSize4 = ((UIElement)xcbe3d3f6a70b0b8f.x1baca26d6ac2138d).RenderSize;
			num = Math.Min(val4, renderSize4.Height - xcbe3d3f6a70b0b8f.xcfa30e06551111e7);
		}
		num = Math.Max(num, 100.0 - xcbe3d3f6a70b0b8f.xcfa30e06551111e7);
		goto IL_015c;
		IL_015c:
		WindowHost.SetX((UIElement)(object)this, xcbe3d3f6a70b0b8f.x96b324f8e95990d7 + num2);
		WindowHost.SetY((UIElement)(object)this, xcbe3d3f6a70b0b8f.x4c310e0b5e53687f + num3);
		Size value = new Size(xcbe3d3f6a70b0b8f.x95bdd5bb19ddd83c + num4, xcbe3d3f6a70b0b8f.xcfa30e06551111e7 + num);
		WindowHost.SetRestoredSize(this, value);
		if (num4 == 0.0)
		{
			if ((uint)num2 + (uint)num < 0)
			{
				return;
			}
			goto IL_0026;
		}
		goto IL_0035;
		IL_0035:
		OnSizeChanged();
		return;
		IL_0026:
		if (num == 0.0)
		{
			return;
		}
		goto IL_0035;
	}

	private void xec962ed8a2a581ff(object xe0292b9ed559da7d, DragStartedEventArgs xfbf34718e704c6bc)
	{
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		if (ResizeMode != ResizeMode.CanResize)
		{
			return;
		}
		while (WindowState == WindowState.Restored)
		{
			xcbe3d3f6a70b0b8f = new xf8b5f4a600fbe14f();
			xcbe3d3f6a70b0b8f.x96b324f8e95990d7 = WindowHost.GetX((UIElement)(object)this);
			xcbe3d3f6a70b0b8f.x4c310e0b5e53687f = WindowHost.GetY((UIElement)(object)this);
			xf8b5f4a600fbe14f xf8b5f4a600fbe14f2 = xcbe3d3f6a70b0b8f;
			Size restoredSize = WindowHost.GetRestoredSize(this);
			xf8b5f4a600fbe14f2.x95bdd5bb19ddd83c = restoredSize.Width;
			xf8b5f4a600fbe14f xf8b5f4a600fbe14f3 = xcbe3d3f6a70b0b8f;
			Size restoredSize2 = WindowHost.GetRestoredSize(this);
			xf8b5f4a600fbe14f3.xcfa30e06551111e7 = restoredSize2.Height;
			xcbe3d3f6a70b0b8f.x1baca26d6ac2138d = VisualTreeHelper.GetParent((DependencyObject)(object)this) as WindowHost;
			UIElement val = (UIElement)xe0292b9ed559da7d;
			DependencyObject parent = ((FrameworkElement)this).Parent;
			GeneralTransform val2 = val.TransformToVisual((UIElement)(object)((parent is UIElement) ? parent : null));
			MatrixTransform val3 = (MatrixTransform)(object)((val2 is MatrixTransform) ? val2 : null);
			double horizontalOffset = xfbf34718e704c6bc.HorizontalOffset;
			Matrix matrix = val3.Matrix;
			double num = horizontalOffset - matrix.OffsetX;
			double verticalOffset = xfbf34718e704c6bc.VerticalOffset;
			Matrix matrix2 = val3.Matrix;
			double num2 = verticalOffset - matrix2.OffsetY;
			double num3 = Math.Min(((FrameworkElement)this).ActualHeight / 3.0, 15.0);
			double num4 = Math.Min(((FrameworkElement)this).ActualWidth / 3.0, 15.0);
			if (xe0292b9ed559da7d == xd2d024b95e606f80)
			{
				xcbe3d3f6a70b0b8f.x419ba17a5322627b = true;
				if (num2 >= 0.0 && num2 <= num3)
				{
					xcbe3d3f6a70b0b8f.xe360b1885d8d4a41 = true;
				}
				if (num2 >= ((FrameworkElement)xd2d024b95e606f80).ActualHeight - num3 && num2 <= ((FrameworkElement)xd2d024b95e606f80).ActualHeight)
				{
					xcbe3d3f6a70b0b8f.x9bcb07e204e30218 = true;
				}
			}
			if (xe0292b9ed559da7d == x1899448b049fb7ef)
			{
				xcbe3d3f6a70b0b8f.x72d92bd1aff02e37 = true;
				if (num2 >= 0.0)
				{
					goto IL_010f;
				}
				goto IL_011f;
			}
			goto IL_0149;
			IL_011f:
			if (num2 >= ((FrameworkElement)x1899448b049fb7ef).ActualHeight - num3 && num2 <= ((FrameworkElement)x1899448b049fb7ef).ActualHeight)
			{
				xcbe3d3f6a70b0b8f.x9bcb07e204e30218 = true;
			}
			goto IL_0149;
			IL_0149:
			if (xe0292b9ed559da7d == x63b29132078ca242)
			{
				xcbe3d3f6a70b0b8f.xe360b1885d8d4a41 = true;
				if (num >= 0.0 && num <= num4)
				{
					xcbe3d3f6a70b0b8f.x72d92bd1aff02e37 = true;
				}
				if (num >= ((FrameworkElement)x63b29132078ca242).ActualWidth - num4 && num <= ((FrameworkElement)x63b29132078ca242).ActualWidth)
				{
					xcbe3d3f6a70b0b8f.x419ba17a5322627b = true;
					if ((uint)num2 > uint.MaxValue)
					{
						goto IL_010f;
					}
					if ((uint)num < 0)
					{
						continue;
					}
				}
			}
			if (xe0292b9ed559da7d == x9bc442f04fecc1ee)
			{
				xcbe3d3f6a70b0b8f.x9bcb07e204e30218 = true;
				if (num >= 0.0 && num <= num4)
				{
					xcbe3d3f6a70b0b8f.x72d92bd1aff02e37 = true;
				}
				if (num >= ((FrameworkElement)x9bc442f04fecc1ee).ActualWidth - num4 && num <= ((FrameworkElement)x9bc442f04fecc1ee).ActualWidth)
				{
					xcbe3d3f6a70b0b8f.x419ba17a5322627b = true;
					if ((uint)num3 - (uint)num4 < 0)
					{
						continue;
					}
					break;
				}
				break;
			}
			break;
			IL_010f:
			if (num2 <= num3)
			{
				xcbe3d3f6a70b0b8f.xe360b1885d8d4a41 = true;
			}
			goto IL_011f;
		}
	}

	private void xac8608a008546e1c(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		BringToFront();
		Activate();
		Splitter splitter = x9f6e0c398309d076;
		DependencyObject parent = ((FrameworkElement)this).Parent;
		splitter.x1f9e4fc6efbdfe39 = (UIElement)(object)((parent is UIElement) ? parent : null);
		if (AllowMove && WindowState == WindowState.Restored)
		{
			x632180be64244e2e();
		}
	}

	private void x4facab2a87157d43(object xe0292b9ed559da7d, DragCompletedEventArgs xfbf34718e704c6bc)
	{
		x3f934ea3756f0256 = null;
	}

	private void x6c43f0cfe976c745(object xe0292b9ed559da7d, DragDeltaEventArgs xfbf34718e704c6bc)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (x3f934ea3756f0256 != null)
		{
			x3f934ea3756f0256.xb2b7d0db9c0623e1 += xfbf34718e704c6bc.HorizontalChange;
			x3f934ea3756f0256.x6f3b7be009ef383c += xfbf34718e704c6bc.VerticalChange;
			double num = x3f934ea3756f0256.x96b324f8e95990d7 + x3f934ea3756f0256.xb2b7d0db9c0623e1;
			double num2 = x3f934ea3756f0256.x4c310e0b5e53687f + x3f934ea3756f0256.x6f3b7be009ef383c;
			if (WindowState == WindowState.Restored)
			{
				WindowHost.SetX((UIElement)(object)this, num);
				WindowHost.SetY((UIElement)(object)this, num2);
			}
			else
			{
				WindowHost.SetMinimizedPosition(this, new Point(num, num2));
			}
		}
	}

	private void xb4986de99517a7a1(object xe0292b9ed559da7d, DragStartedEventArgs xfbf34718e704c6bc)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (AllowMove && WindowState != WindowState.Maximized)
		{
			x3f934ea3756f0256 = new x98a42f517ae848c8();
			if (WindowState == WindowState.Restored)
			{
				x3f934ea3756f0256.x96b324f8e95990d7 = WindowHost.GetX((UIElement)(object)this);
				x3f934ea3756f0256.x4c310e0b5e53687f = WindowHost.GetY((UIElement)(object)this);
				return;
			}
			x98a42f517ae848c8 x98a42f517ae848c9 = x3f934ea3756f0256;
			Point minimizedPosition = WindowHost.GetMinimizedPosition(this);
			x98a42f517ae848c9.x96b324f8e95990d7 = minimizedPosition.X;
			x98a42f517ae848c8 x98a42f517ae848c10 = x3f934ea3756f0256;
			Point minimizedPosition2 = WindowHost.GetMinimizedPosition(this);
			x98a42f517ae848c10.x4c310e0b5e53687f = minimizedPosition2.Y;
		}
	}

	public static Window GetWindow(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		for (UIElement val = element; val != null; val = x22fef03aae9e0800(val))
		{
			if (val is Window result)
			{
				return result;
			}
		}
		return null;
	}

	private static UIElement x22fef03aae9e0800(UIElement x4bbc2c453c470189)
	{
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)x4bbc2c453c470189);
		UIElement val = (UIElement)(object)((parent is UIElement) ? parent : null);
		if (val != null)
		{
			return val;
		}
		FrameworkElement val2 = (FrameworkElement)(object)((x4bbc2c453c470189 is FrameworkElement) ? x4bbc2c453c470189 : null);
		if (val2 != null)
		{
			DependencyObject parent2 = val2.Parent;
			UIElement val3 = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
			if (val3 != null)
			{
				return val3;
			}
		}
		return null;
	}

	private void x9efbcc28836ca9d2()
	{
		_ = WindowHost.Default;
	}

	public void Activate()
	{
		if (!xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)this))
		{
			Control val = ((FocusControl != null) ? FocusControl : xd679d9fc970c8f10.xe168d5971a933ae9((UIElement)(object)this));
			if (val != null)
			{
				val.Focus();
			}
		}
		x63491667e252563e();
	}

	private void x63491667e252563e()
	{
		x4c181b0baebff907 = DateTime.Now;
	}

	public void BringToFront()
	{
		if (VisualTreeHelper.GetParent((DependencyObject)(object)this) is WindowHost windowHost)
		{
			windowHost.BringToFront((UIElement)(object)this);
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (x9de440a9cd1b1085 == null)
		{
			IsOpen = true;
		}
		return base.MeasureOverride(availableSize);
	}

	public void Show()
	{
		x9efbcc28836ca9d2();
		Show(WindowHost.x830068c534b5c431);
	}

	public void Show(WindowHost canvas)
	{
		x6dc86d3780717abd(canvas, x623e8def95342717: false);
	}

	public void ShowModal()
	{
		x9efbcc28836ca9d2();
		ShowModal(WindowHost.x830068c534b5c431);
	}

	public void ShowModal(WindowHost canvas)
	{
		x6dc86d3780717abd(canvas, x623e8def95342717: true);
	}

	private void x6dc86d3780717abd(WindowHost x08ce8f4769eb3234, bool x623e8def95342717)
	{
		if (x08ce8f4769eb3234 == null)
		{
			throw new ArgumentNullException("canvas");
		}
		x7c7305acb40ab388();
		if (VisualTreeHelper.GetParent((DependencyObject)(object)this) != null)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionAlreadyParented);
		}
		if (x623e8def95342717)
		{
			DialogResult = DialogResult.None;
			ShowMinMaxButtons = false;
			x08ce8f4769eb3234.xc802d697ccf6fe7f(this);
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)x08ce8f4769eb3234).Children).Add((UIElement)(object)this);
		BringToFront();
		((UIElement)x08ce8f4769eb3234).UpdateLayout();
		if (ShowActivated)
		{
			Activate();
		}
		if (x08ce8f4769eb3234.AnimateWindows)
		{
			x6fd23f8bad2f3ced(x9930949be010a204: true);
		}
		if (x623e8def95342717)
		{
			x08ce8f4769eb3234.x5a2dd6235b274862(this);
		}
		IsOpen = true;
	}

	public bool Close()
	{
		if (x5e31909294ddd6e5)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionNotReentrant);
		}
		x5e31909294ddd6e5 = true;
		try
		{
			if (!(VisualTreeHelper.GetParent((DependencyObject)(object)this) is WindowHost windowHost))
			{
				throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionNoParentWindowHost);
			}
			windowHost.x87de34a82125ae04(this);
			CancelEventArgs e = new CancelEventArgs();
			OnClosing(e);
			if (e.Cancel)
			{
				return false;
			}
			if (IsModal)
			{
				windowHost.x28d177ae642a4e30();
			}
			if (xd679d9fc970c8f10.xec431804a61c0c05((UIElement)(object)this))
			{
				Window window = windowHost.xc8501cdbcd13208c(this);
				if (window != null)
				{
					window.Activate();
					Canvas.SetZIndex((UIElement)(object)this, Canvas.GetZIndex((UIElement)(object)window) + 10);
				}
			}
			if (windowHost.AnimateWindows)
			{
				x6fd23f8bad2f3ced(x9930949be010a204: false);
			}
			else
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)windowHost).Children).Remove((UIElement)(object)this);
			}
			IsOpen = false;
			OnClosed(EventArgs.Empty);
		}
		finally
		{
			x5e31909294ddd6e5 = false;
		}
		return true;
	}

	private void xdd4764b0ef49c84d(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x7c7305acb40ab388();
	}

	private void x7c7305acb40ab388()
	{
		if (x9de440a9cd1b1085 != null)
		{
			x9de440a9cd1b1085 = null;
			if (VisualTreeHelper.GetParent((DependencyObject)(object)this) is WindowHost windowHost)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)windowHost).Children).Remove((UIElement)(object)this);
			}
			((UIElement)this).IsHitTestVisible = true;
		}
	}

	private void x6fd23f8bad2f3ced(bool x9930949be010a204)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected Obj, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		Storyboard val = new Storyboard();
		ScaleTransform val6 = default;
		DoubleAnimation val12 = default;
		if (((x9930949be010a204 ? 1u : 0u) | 0xFFFFFFFEu) != 0)
		{
			do
			{
				DoubleAnimation val2 = new DoubleAnimation();
				val2.From = ((!x9930949be010a204) ? 1 : 0);
				val2.To = (x9930949be010a204 ? 1 : 0);
				((Timeline)val2).Duration = (TimeSpan.FromMilliseconds(200.0));
				DoubleAnimation val3 = val2;
				Storyboard.SetTarget((Timeline)(object)val3, (DependencyObject)(object)this);
				Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath(UIElement.OpacityProperty));
				if (x9930949be010a204)
				{
					BackEase val4 = new BackEase();
					((EasingFunctionBase)val4).EasingMode = (EasingMode)0;
					val3.EasingFunction = (IEasingFunction)(object)val4;
				}
				((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val3);
				ScaleTransform val5 = new ScaleTransform();
				Size renderSize = ((UIElement)this).RenderSize;
				val5.CenterX = renderSize.Width / 2.0;
				Size renderSize2 = ((UIElement)this).RenderSize;
				val5.CenterY = renderSize2.Height / 2.0;
				val6 = (ScaleTransform)(object)(((UIElement)this).RenderTransform = (Transform)(object)val5);
				DoubleAnimation val8 = new DoubleAnimation();
				if (false)
				{
					return;
				}
				val8.From = (x9930949be010a204 ? 0.7 : 1.0);
				val8.To = (x9930949be010a204 ? 1.0 : 0.7);
				((Timeline)val8).Duration = (TimeSpan.FromMilliseconds(200.0));
				DoubleAnimation val9 = val8;
				Storyboard.SetTarget((Timeline)(object)val9, (DependencyObject)(object)val6);
				Storyboard.SetTargetProperty((Timeline)(object)val9, new PropertyPath(ScaleTransform.ScaleXProperty));
				if (x9930949be010a204)
				{
					BackEase val10 = new BackEase();
					((EasingFunctionBase)val10).EasingMode = (EasingMode)0;
					val9.EasingFunction = (IEasingFunction)(object)val10;
				}
				((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val9);
				DoubleAnimation val11 = new DoubleAnimation();
				val11.From = (x9930949be010a204 ? 0.8 : 1.0);
				val11.To = (x9930949be010a204 ? 1.0 : 0.8);
				((Timeline)val11).Duration = (TimeSpan.FromMilliseconds(200.0));
				val12 = val11;
			}
			while (255 == 0);
		}
		Storyboard.SetTarget((Timeline)(object)val12, (DependencyObject)(object)val6);
		Storyboard.SetTargetProperty((Timeline)(object)val12, new PropertyPath(ScaleTransform.ScaleYProperty));
		((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val12);
		if (x9930949be010a204)
		{
			DoubleAnimation val13 = val12;
			BackEase val14 = new BackEase();
			((EasingFunctionBase)val14).EasingMode = (EasingMode)0;
			val13.EasingFunction = (IEasingFunction)(object)val14;
		}
		if (!x9930949be010a204)
		{
			((UIElement)this).IsHitTestVisible = false;
		}
		if (x9930949be010a204)
		{
			val.Begin();
		}
		else
		{
			x9de440a9cd1b1085 = val;
		}
	}

	protected virtual void OnClosed(EventArgs e)
	{
		if (x289bf94a509dd84c != null)
		{
			x289bf94a509dd84c(this, e);
		}
	}

	protected virtual void OnClosing(CancelEventArgs e)
	{
		if (xb451d7f50d849473 != null)
		{
			xb451d7f50d849473(this, e);
		}
	}

	protected virtual void OnActivated(EventArgs e)
	{
		if (xb86217187087bf28 != null)
		{
			xb86217187087bf28(this, e);
		}
	}

	private static void x9357732ef826efc2(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Window window = (Window)(object)x4bbc2c453c470189;
		window.x89267b9226986751();
	}

	private static void x8b12c4c26875e44f(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Window window = (Window)(object)x4bbc2c453c470189;
		window.x4cfdf6327cb258bd();
		window.x89267b9226986751();
		window.x23fa1b2795d04f57();
	}

	private static void x3c3c4302396e3cb3(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Window window = (Window)(object)x4bbc2c453c470189;
		window.x964d1ff0e41c4aeb();
		window.x4001c8c538a9ed46();
		window.x94abc8b54e17fcf4();
		window.x70259b55dbf09c13();
	}
}
