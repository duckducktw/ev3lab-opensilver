#define SL3_0
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class ErrorBubble : ContentControl
{
	public static readonly DependencyProperty QuoteLocationProperty;

	private EventHandler _privateBackingFieldForEvent_Reset;

	private bool _privateBackingFieldForProperty_QuoteLocation_RevertingDependencyPropertyChange_SL;

	private static readonly System.Windows.Input.RoutedCommand _resetRoutedCommand;

	public HorizontalLocation QuoteLocation
	{
		get
		{
			return (HorizontalLocation)((DependencyObject)this).GetValue(QuoteLocationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(QuoteLocationProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO: make this a static member once SL is able to reference it the correct way")]
	public System.Windows.Input.RoutedCommand ResetCommand => _resetRoutedCommand;

	public event EventHandler Reset
	{
		add
		{
			_privateBackingFieldForEvent_Reset = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_Reset, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Reset = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_Reset, value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ErrorBubble()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		_resetRoutedCommand = new RoutedCommand("Reset", typeof(ErrorBubble));
		QuoteLocationProperty = DependencyProperty.Register("QuoteLocation", typeof(HorizontalLocation), typeof(ErrorBubble), new PropertyMetadata((object)HorizontalLocation.Left, (PropertyChangedCallback)QuoteLocationChangedShim));
		InitializeType();
	}

	public ErrorBubble()
	{
		base.DefaultStyleKey = typeof(ErrorBubble);
		InitializeInstance();
	}

	private static void QuoteLocationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ErrorBubble errorBubble = (ErrorBubble)(object)d;
		if (!errorBubble._privateBackingFieldForProperty_QuoteLocation_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<HorizontalLocation>(newValue))
			{
				errorBubble._privateBackingFieldForProperty_QuoteLocation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)errorBubble).SetValue(QuoteLocationProperty, e.OldValue);
				errorBubble._privateBackingFieldForProperty_QuoteLocation_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'QuoteLocation'.", newValue);
			}
		}
	}

	protected virtual void OnReset(EventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Reset, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	private static void InitializeType()
	{
		CommandBinding commandBinding = new CommandBinding(_resetRoutedCommand, ExecuteResetCommand);
		typeof(ErrorBubble).RegisterClassCommandBindings(commandBinding);
	}

	private void InitializeInstance()
	{
		((Control)(object)this).EnableSilverlightClassCommandBindings();
	}

	private static void ExecuteResetCommand(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
	{
		ErrorBubble errorBubble = sender.AssertType<ErrorBubble>(new string[0]);
		errorBubble.OnReset(EventArgs.Empty);
	}
}
