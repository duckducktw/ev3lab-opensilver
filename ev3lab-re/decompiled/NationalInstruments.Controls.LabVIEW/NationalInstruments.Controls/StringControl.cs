using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[DefaultProperty("Text")]
public class StringControl : TextBox
{
	private const int ClickThreshold = 400;

	private const double ClickDistanceThreshold = 3.0;

	private string _preEditText;

	private int _clickCount;

	private DateTime _lastMouseDownTime;

	private Point _startClickCountPos;

	private DependencyPropertyListener _selectionBackgroundListener;

	public static readonly DependencyProperty SelectionBrushProperty;

	public static readonly DependencyProperty SelectOnFocusProperty;

	[Category("Appearance")]
	public Brush SelectionBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(SelectionBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectionBrushProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool SelectOnFocus
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(SelectOnFocusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectOnFocusProperty, (object)value);
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		if (SelectOnFocus)
		{
			((TextBox)this).SelectAll();
		}
		_preEditText = ((TextBox)this).Text;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if ((int)e.Key == 8)
		{
			((TextBox)this).Text = _preEditText;
		}
		else if ((int)e.Key == 3 && !((TextBox)this).AcceptsReturn)
		{
			BindingExpression bindingExpression = ((FrameworkElement)this).GetBindingExpression(TextBox.TextProperty);
			if (bindingExpression != null)
			{
				bindingExpression.UpdateSource();
			}
			_preEditText = ((TextBox)this).Text;
		}
		base.OnKeyDown(e);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonDown(e);
		bool flag = true;
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
		if (_clickCount != 0)
		{
			DateTime now = DateTime.Now;
			if ((now - _lastMouseDownTime).TotalMilliseconds < 400.0 && Distance(_startClickCountPos, position) < 3.0)
			{
				flag = false;
				_clickCount++;
			}
		}
		if (flag)
		{
			_startClickCountPos = position;
			_clickCount = 1;
		}
		if (_clickCount == 3)
		{
			((TextBox)this).SelectAll();
			_clickCount = 0;
		}
		_lastMouseDownTime = DateTime.Now;
	}

	private static double Distance(Point a, Point b)
	{
		return Math.Sqrt(Math.Pow(a.X - b.X, 2.0) + Math.Pow(a.Y - b.Y, 2.0));
	}

	private void InitializeInstance()
	{
		_selectionBackgroundListener = new DependencyPropertyListener((DependencyObject)(object)this, "SelectionBackground");
		_selectionBackgroundListener.Changed += OnSelectionBackgroundChanged;
		SelectionBrush = ((TextBox)this).SelectionBackground;
	}

	private void OnSelectionBackgroundChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		if (!object.ReferenceEquals(SelectionBrush, ((TextBox)this).SelectionBackground))
		{
			SelectionBrush = ((TextBox)this).SelectionBackground;
		}
	}

	private void OnSelectionBrushChanged()
	{
		if (!object.ReferenceEquals(SelectionBrush, ((TextBox)this).SelectionBackground))
		{
			((TextBox)this).SelectionBackground = SelectionBrush;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static StringControl()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		SelectionBrushProperty = DependencyProperty.Register("SelectionBrush", typeof(Brush), typeof(StringControl), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
		{
			if (sender is StringControl stringControl)
			{
				stringControl.OnSelectionBrushChanged();
			}
		})));
		SelectOnFocusProperty = DependencyProperty.Register("SelectOnFocus", typeof(bool), typeof(StringControl), new PropertyMetadata((object)false));
	}

	public StringControl()
	{
		base.DefaultStyleKey = typeof(StringControl);
		InitializeInstance();
	}
}
