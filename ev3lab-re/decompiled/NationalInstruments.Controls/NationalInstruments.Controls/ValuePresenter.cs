using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Windows;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(ValuePresenterConverter))]
public abstract class ValuePresenter : DependencyObject, IFreezable
{
	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	private static readonly IGenericMaker<Func<ValuePresenter, object, ValuePresenterArgs, UIElement, UIElement>> _visualizeMaker = GenericMemberUtility.CreateMethodMaker<ValuePresenter, object, ValuePresenterArgs, UIElement, UIElement>(new Expression<Func<UIElement>>[1]
	{
		() => Visualize<object>(null, null, null, (UIElement)null)
	});

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Implemented as part of SL Freezable pattern.")]
	protected virtual void FreezeProperties()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	protected void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}

	public UIElement Visualize<TData>(TData value, ValuePresenterArgs args, UIElement existingVisual)
	{
		args.GuardParam("args").NotNull();
		return VisualizeCore(value, args, existingVisual);
	}

	public UIElement Visualize(object value, ValuePresenterArgs args, UIElement existingVisual)
	{
		args.GuardParam("args").NotNull();
		Func<ValuePresenter, object, ValuePresenterArgs, UIElement, UIElement> func = _visualizeMaker.Make(ConversionUtility.GetType(value));
		return func(this, value, args, existingVisual);
	}

	protected abstract UIElement VisualizeCore<TData>(TData value, ValuePresenterArgs args, UIElement existingVisual);

	private static UIElement Visualize<TData>(ValuePresenter instance, TData value, ValuePresenterArgs args, UIElement existingVisual)
	{
		return instance.VisualizeCore(value, args, existingVisual);
	}
}
