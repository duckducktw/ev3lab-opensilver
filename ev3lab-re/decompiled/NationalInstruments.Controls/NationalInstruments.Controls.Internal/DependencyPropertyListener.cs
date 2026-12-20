using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

[UsesWeakReferences]
internal sealed class DependencyPropertyListener : DependencyObject
{
	private readonly DependencyObject _privateBackingFieldForProperty_Source;

	private readonly string _privateBackingFieldForProperty_PropertyName;

	private bool _privateBackingFieldForProperty_OnlyReferenceChanges;

	private static readonly DependencyProperty TargetProperty;

	private EventHandler<DependencyPropertyListenerChangedEventArgs> _privateBackingFieldForEvent_Changed;

	public DependencyObject Source => _privateBackingFieldForProperty_Source;

	public string PropertyName => _privateBackingFieldForProperty_PropertyName;

	public bool OnlyReferenceChanges
	{
		get
		{
			return _privateBackingFieldForProperty_OnlyReferenceChanges;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_privateBackingFieldForProperty_OnlyReferenceChanges, value))
			{
				_privateBackingFieldForProperty_OnlyReferenceChanges = value;
			}
		}
	}

	private object Target
	{
		get
		{
			return ((DependencyObject)this).GetValue(TargetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetProperty, value);
		}
	}

	public event EventHandler<DependencyPropertyListenerChangedEventArgs> Changed
	{
		add
		{
			_privateBackingFieldForEvent_Changed = (EventHandler<DependencyPropertyListenerChangedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_Changed, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Changed = (EventHandler<DependencyPropertyListenerChangedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_Changed, value);
		}
	}

	public DependencyPropertyListener(DependencyObject source, string propertyName, IValueConverter converter)
		: this(source, propertyName)
	{
		Binding val = source.CreateBinding(propertyName, converter);
		BindingOperations.SetBinding((DependencyObject)(object)this, TargetProperty, (BindingBase)(object)val);
	}

	public DependencyPropertyListener(DependencyObject source, DependencyProperty property)
		: this(source, property.GetName(((object)source).GetType()))
	{
	}

	private void InitializeInstance()
	{
		Binding val = Source.CreateBinding(PropertyName);
		BindingOperations.SetBinding((DependencyObject)(object)this, TargetProperty, (BindingBase)(object)val);
	}

	private static void TargetChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		DependencyPropertyListener dependencyPropertyListener = sender.AssertType<DependencyPropertyListener>(new string[0]);
		if (!dependencyPropertyListener.OnlyReferenceChanges || !object.ReferenceEquals(e.OldValue, e.NewValue))
		{
			dependencyPropertyListener.OnChanged(new DependencyPropertyListenerChangedEventArgs(dependencyPropertyListener.Source, dependencyPropertyListener.PropertyName, e));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static DependencyPropertyListener()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		TargetProperty = DependencyProperty.Register("Target", typeof(object), typeof(DependencyPropertyListener), new PropertyMetadata((object)null, (PropertyChangedCallback)TargetChanged));
	}

	public DependencyPropertyListener(DependencyObject source, string propertyName)
	{
		_privateBackingFieldForProperty_Source = source;
		_privateBackingFieldForProperty_PropertyName = propertyName;
		InitializeInstance();
	}

	private void OnChanged(DependencyPropertyListenerChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<DependencyPropertyListenerChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Changed, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
