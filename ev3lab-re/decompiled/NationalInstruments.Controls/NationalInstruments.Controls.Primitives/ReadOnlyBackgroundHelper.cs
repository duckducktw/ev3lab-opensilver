using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class ReadOnlyBackgroundHelper : FrameworkElement
{
	private sealed class Watcher
	{
		private readonly Control _control;

		private readonly DependencyPropertyListener _listener;

		private Binding _lastBinding;

		internal Watcher(Control control)
		{
			_control = control;
			_listener = new DependencyPropertyListener((DependencyObject)(object)control, "Background");
			_listener.Changed += ControlBackgroundChanged;
		}

		internal void ResetBinding()
		{
			ResetBinding(checkBindingExpression: true);
		}

		private void ControlBackgroundChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
		{
			ResetBinding(checkBindingExpression: false);
		}

		private void ResetBinding(bool checkBindingExpression)
		{
			object value = ((DependencyObject)_control).ReadLocalValue(Control.BackgroundProperty);
			if (CanSetBinding(value, checkBindingExpression))
			{
				DualBrush brushes = GetBrushes((UIElement)(object)_control);
				MatchedValueConverter matchedValueConverter = new MatchedValueConverter();
				matchedValueConverter.Matches.Add(new MatchPair
				{
					Value = true,
					Result = brushes.Indicator
				});
				matchedValueConverter.Matches.Add(new MatchPair
				{
					Value = false,
					Result = brushes.Control
				});
				Binding val = _control.CreateBinding("IsReadOnly", (IValueConverter)(object)matchedValueConverter);
				((FrameworkElement)_control).SetBinding(Control.BackgroundProperty, val);
				_lastBinding = val;
			}
		}

		private bool CanSetBinding(object value, bool checkBindingExpression)
		{
			if (DependencyProperty.UnsetValue.Equals(value))
			{
				return true;
			}
			if (checkBindingExpression)
			{
				BindingExpression val = (BindingExpression)((value is BindingExpression) ? value : null);
				if (val != null)
				{
					return object.ReferenceEquals(_lastBinding, val.ParentBinding);
				}
				return false;
			}
			return false;
		}
	}

	public static readonly DependencyProperty BrushesProperty;

	private static readonly DependencyProperty WatcherProperty;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ReadOnlyBackgroundHelper()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		BrushesProperty = DependencyProperty.RegisterAttached("Brushes", typeof(DualBrush), typeof(ReadOnlyBackgroundHelper), new PropertyMetadata((object)default(DualBrush), (PropertyChangedCallback)BrushesChanged));
		WatcherProperty = DependencyProperty.RegisterAttached("Watcher", typeof(Watcher), typeof(ReadOnlyBackgroundHelper), new PropertyMetadata((object)null));
	}

	public static DualBrush GetBrushes(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (DualBrush)((DependencyObject)element).GetValue(BrushesProperty);
	}

	public static void SetBrushes(UIElement element, DualBrush value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(BrushesProperty, (object)value);
	}

	private static Watcher GetWatcher(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (Watcher)((DependencyObject)element).GetValue(WatcherProperty);
	}

	private static void SetWatcher(UIElement element, Watcher value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(WatcherProperty, (object)value);
	}

	private static void BrushesChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		Control val = (Control)(object)((sender is Control) ? sender : null);
		if (val != null)
		{
			Watcher watcher = GetWatcher((UIElement)(object)val);
			if (watcher == null)
			{
				watcher = new Watcher(val);
				SetWatcher((UIElement)(object)val, watcher);
			}
			watcher.ResetBinding();
		}
	}
}
