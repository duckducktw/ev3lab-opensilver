using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

public class MouseEventTrigger : TargetedTriggerBase<FrameworkElement>
{
	public static readonly DependencyProperty DoubleClickTimeProperty = DependencyProperty.Register("DoubleClickTime", typeof(TimeSpan), typeof(MouseEventTrigger), new PropertyMetadata((object)TimeSpan.FromSeconds(0.5)));

	public static readonly DependencyProperty ClickCountProperty = DependencyProperty.Register("ClickCount", typeof(int), typeof(MouseEventTrigger), new PropertyMetadata((object)2));

	public static readonly DependencyProperty ProcessHandledEventsProperty = DependencyProperty.Register("ProcessHandledEvents", typeof(bool), typeof(MouseEventTrigger), new PropertyMetadata((object)false));

	public static readonly DependencyProperty ModifiersProperty = DependencyProperty.Register("Modifiers", typeof(ModifierKeys), typeof(MouseEventTrigger), new PropertyMetadata((object)(ModifierKeys)0));

	public static readonly DependencyProperty ClickModeProperty = DependencyProperty.Register("ClickMode", typeof(ClickMode), typeof(MouseEventTrigger), new PropertyMetadata((object)(ClickMode)1));

	private DateTime? lastMouseDownTime = null;

	private Point lastMouseDownLocation;

	private int currentClickCount;

	public TimeSpan DoubleClickTime
	{
		get
		{
			return (TimeSpan)((DependencyObject)this).GetValue(DoubleClickTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DoubleClickTimeProperty, (object)value);
		}
	}

	public bool ProcessHandledEvents
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ProcessHandledEventsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ProcessHandledEventsProperty, (object)value);
		}
	}

	public int ClickCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ClickCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ClickCountProperty, (object)value);
		}
	}

	public ModifierKeys Modifiers
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (ModifierKeys)((DependencyObject)this).GetValue(ModifiersProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ModifiersProperty, (object)value);
		}
	}

	public ClickMode ClickMode
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (ClickMode)((DependencyObject)this).GetValue(ClickModeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ClickModeProperty, (object)value);
		}
	}

	protected virtual bool ShouldProcessHandledEvents
	{
		get
		{
			if (((DependencyObject)this).ReadLocalValue(ProcessHandledEventsProperty) == DependencyProperty.UnsetValue)
			{
				return typeof(ButtonBase).IsAssignableFrom(((object)Source).GetType());
			}
			return ProcessHandledEvents;
		}
	}

	protected override void OnSourceAttached()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		base.OnSourceAttached();
		ClickMode clickMode = ClickMode;
		switch ((int)clickMode)
		{
		case 2:
			((UIElement)Source).MouseEnter += HandleMouseEnter;
			break;
		case 1:
			((UIElement)Source).AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleMouseDown), ShouldProcessHandledEvents);
			break;
		case 0:
			((UIElement)Source).AddHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(HandleMouseDown), ShouldProcessHandledEvents);
			break;
		}
	}

	protected override void OnSourceDetaching()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		base.OnSourceDetaching();
		ClickMode clickMode = ClickMode;
		switch ((int)clickMode)
		{
		case 2:
			((UIElement)Source).MouseEnter -= HandleMouseEnter;
			break;
		case 1:
			((UIElement)Source).RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleMouseDown));
			break;
		case 0:
			((UIElement)Source).RemoveHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(HandleMouseDown));
			break;
		}
	}

	private void HandleMouseDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (Keyboard.Modifiers != Modifiers)
		{
			return;
		}
		if (lastMouseDownTime.HasValue)
		{
			DateTime now = DateTime.Now;
			DateTime? dateTime = lastMouseDownTime;
			if (!(now - dateTime > DoubleClickTime) && !(((MouseEventArgs)e).GetPosition((UIElement)(object)Source) != lastMouseDownLocation))
			{
				currentClickCount++;
				goto IL_00c7;
			}
		}
		lastMouseDownTime = DateTime.Now;
		lastMouseDownLocation = ((MouseEventArgs)e).GetPosition((UIElement)(object)Source);
		currentClickCount = 1;
		goto IL_00c7;
		IL_00c7:
		if (currentClickCount == ClickCount)
		{
			InvokeActions(e);
		}
		e.Handled = true;
	}

	private void HandleMouseEnter(object sender, MouseEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (Keyboard.Modifiers != Modifiers)
		{
			return;
		}
		if (lastMouseDownTime.HasValue)
		{
			DateTime now = DateTime.Now;
			DateTime? dateTime = lastMouseDownTime;
			if (!(now - dateTime > DoubleClickTime))
			{
				currentClickCount++;
				goto IL_009c;
			}
		}
		lastMouseDownTime = DateTime.Now;
		currentClickCount = 1;
		goto IL_009c;
		IL_009c:
		if (currentClickCount == ClickCount)
		{
			InvokeActions(e);
		}
	}

	static MouseEventTrigger()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
	}
}
