using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Microsoft.Silverlight.Testing.Controls;

internal sealed class InteractionHelper
{
	private const double SequentialClickThresholdInMilliseconds = 500.0;

	private const double SequentialClickThresholdInPixelsSquared = 9.0;

	private IUpdateVisualState _updateVisualState;

	public Control Control { get; private set; }

	public bool IsFocused { get; private set; }

	public bool IsMouseOver { get; private set; }

	public bool IsReadOnly { get; private set; }

	public bool IsPressed { get; private set; }

	private DateTime LastClickTime { get; set; }

	private Point LastClickPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int ClickCount { get; private set; }

	public InteractionHelper(Control control)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		Control = control;
		_updateVisualState = control as IUpdateVisualState;
		((FrameworkElement)control).Loaded += OnLoaded;
		control.IsEnabledChanged += OnIsEnabledChanged;
	}

	private void UpdateVisualState(bool useTransitions)
	{
		if (_updateVisualState != null)
		{
			_updateVisualState.UpdateVisualState(useTransitions);
		}
	}

	public void UpdateVisualStateBase(bool useTransitions)
	{
		if (!Control.IsEnabled)
		{
			VisualStates.GoToState(Control, useTransitions, "Disabled", "Normal");
		}
		else if (IsReadOnly)
		{
			VisualStates.GoToState(Control, useTransitions, "ReadOnly", "Normal");
		}
		else if (IsPressed)
		{
			VisualStates.GoToState(Control, useTransitions, "Pressed", "MouseOver", "Normal");
		}
		else if (IsMouseOver)
		{
			VisualStates.GoToState(Control, useTransitions, "MouseOver", "Normal");
		}
		else
		{
			VisualStates.GoToState(Control, useTransitions, "Normal");
		}
		if (IsFocused)
		{
			VisualStates.GoToState(Control, useTransitions, "Focused", "Unfocused");
		}
		else
		{
			VisualStates.GoToState(Control, useTransitions, "Unfocused");
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		UpdateVisualState(useTransitions: false);
	}

	private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!(bool)e.NewValue)
		{
			IsPressed = false;
			IsMouseOver = false;
			IsFocused = false;
		}
		UpdateVisualState(useTransitions: true);
	}

	public void OnIsReadOnlyChanged(bool value)
	{
		IsReadOnly = value;
		if (!value)
		{
			IsPressed = false;
			IsMouseOver = false;
			IsFocused = false;
		}
		UpdateVisualState(useTransitions: true);
	}

	public void OnApplyTemplateBase()
	{
		UpdateVisualState(useTransitions: false);
	}

	public bool AllowGotFocus(RoutedEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		bool isEnabled = Control.IsEnabled;
		if (isEnabled)
		{
			IsFocused = true;
		}
		return isEnabled;
	}

	public void OnGotFocusBase()
	{
		UpdateVisualState(useTransitions: true);
	}

	public bool AllowLostFocus(RoutedEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		bool isEnabled = Control.IsEnabled;
		if (isEnabled)
		{
			IsFocused = false;
		}
		return isEnabled;
	}

	public void OnLostFocusBase()
	{
		IsPressed = false;
		UpdateVisualState(useTransitions: true);
	}

	public bool AllowMouseEnter(MouseEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		bool isEnabled = Control.IsEnabled;
		if (isEnabled)
		{
			IsMouseOver = true;
		}
		return isEnabled;
	}

	public void OnMouseEnterBase()
	{
		UpdateVisualState(useTransitions: true);
	}

	public bool AllowMouseLeave(MouseEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		bool isEnabled = Control.IsEnabled;
		if (isEnabled)
		{
			IsMouseOver = false;
		}
		return isEnabled;
	}

	public void OnMouseLeaveBase()
	{
		UpdateVisualState(useTransitions: true);
	}

	public bool AllowMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		bool isEnabled = Control.IsEnabled;
		if (isEnabled)
		{
			DateTime utcNow = DateTime.UtcNow;
			Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)Control);
			double totalMilliseconds = (utcNow - LastClickTime).TotalMilliseconds;
			Point lastClickPosition = LastClickPosition;
			double num = position.X - lastClickPosition.X;
			double num2 = position.Y - lastClickPosition.Y;
			double num3 = num * num + num2 * num2;
			if (totalMilliseconds < 500.0 && num3 < 9.0)
			{
				ClickCount++;
			}
			else
			{
				ClickCount = 1;
			}
			LastClickTime = utcNow;
			LastClickPosition = position;
			IsPressed = true;
		}
		else
		{
			ClickCount = 1;
		}
		return isEnabled;
	}

	public void OnMouseLeftButtonDownBase()
	{
		UpdateVisualState(useTransitions: true);
	}

	public bool AllowMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		bool isEnabled = Control.IsEnabled;
		if (isEnabled)
		{
			IsPressed = false;
		}
		return isEnabled;
	}

	public void OnMouseLeftButtonUpBase()
	{
		UpdateVisualState(useTransitions: true);
	}

	public bool AllowKeyDown(KeyEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		return Control.IsEnabled;
	}

	public bool AllowKeyUp(KeyEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		return Control.IsEnabled;
	}
}
