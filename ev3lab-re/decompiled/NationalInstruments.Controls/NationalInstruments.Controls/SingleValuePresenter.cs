using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

public class SingleValuePresenter : ContentPresenter
{
	public static readonly DependencyProperty ValuePresenterProperty;

	public static readonly DependencyProperty ValueProperty;

	public ValuePresenter ValuePresenter
	{
		get
		{
			return (ValuePresenter)((DependencyObject)this).GetValue(ValuePresenterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValuePresenterProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Property is distinct from DependencyObject.GetValue member.")]
	public object Value
	{
		get
		{
			return ((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, value);
		}
	}

	internal UIElement PresentedValue
	{
		get
		{
			object content = ((ContentPresenter)this).Content;
			return (UIElement)((content is UIElement) ? content : null);
		}
		set
		{
			((ContentPresenter)this).Content = value;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static SingleValuePresenter()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(SingleValuePresenter), new PropertyMetadata((object)null, (PropertyChangedCallback)OnPropertyChanged));
		ValuePresenterProperty = DependencyProperty.Register("ValuePresenter", typeof(ValuePresenter), typeof(SingleValuePresenter), new PropertyMetadata((object)null, (PropertyChangedCallback)ValuePresenterChangedShim));
	}

	private static void ValuePresenterChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SingleValuePresenter singleValuePresenter = (SingleValuePresenter)(object)d;
		object objA = ((DependencyObject)singleValuePresenter).ReadLocalValue(ValuePresenterProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(singleValuePresenter.ValuePresenterSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(singleValuePresenter.ValuePresenterSubpropertyChanged_SL, subscribe: true);
		singleValuePresenter.OnValuePresenterChanged();
	}

	private void ValuePresenterSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnValuePresenterChanged();
	}

	private void Present()
	{
		ValuePresenter valuePresenter = ValuePresenter;
		object value = Value;
		if (valuePresenter != null && value != null)
		{
			UIElement presentedValue = PresentedValue;
			ValuePresenterArgs args = new ValuePresenterArgs(CultureInfo.CurrentCulture);
			UIElement val = ValuePresenter.Visualize(value, args, presentedValue);
			if (!object.ReferenceEquals(val, presentedValue))
			{
				PresentedValue = val;
			}
		}
	}

	private static void OnPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		SingleValuePresenter singleValuePresenter = (SingleValuePresenter)(object)sender;
		singleValuePresenter.Present();
	}

	private void OnValuePresenterChanged()
	{
		Present();
	}
}
