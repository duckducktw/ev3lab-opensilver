using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public sealed class TemplateValuePresenter : ValuePresenter
{
	public static readonly DependencyProperty TemplateProperty;

	private bool _privateBackingFieldForProperty_Template_RevertingDependencyPropertyChange_SL;

	public DataTemplate Template
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(TemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TemplateProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static TemplateValuePresenter()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		TemplateProperty = DependencyProperty.Register("Template", typeof(DataTemplate), typeof(TemplateValuePresenter), new PropertyMetadata((object)null, (PropertyChangedCallback)TemplateChangedShim));
	}

	private static void TemplateChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TemplateValuePresenter templateValuePresenter = (TemplateValuePresenter)(object)d;
		if (!templateValuePresenter._privateBackingFieldForProperty_Template_RevertingDependencyPropertyChange_SL)
		{
			if (templateValuePresenter.IsFrozen)
			{
				templateValuePresenter._privateBackingFieldForProperty_Template_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)templateValuePresenter).SetValue(TemplateProperty, e.OldValue);
				templateValuePresenter._privateBackingFieldForProperty_Template_RevertingDependencyPropertyChange_SL = false;
				templateValuePresenter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", templateValuePresenter);
			}
			templateValuePresenter.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}

	public TemplateValuePresenter()
	{
	}

	public TemplateValuePresenter(DataTemplate template)
	{
		Template = template;
	}

	protected override UIElement VisualizeCore<TData>(TData value, ValuePresenterArgs args, UIElement existingVisual)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		ContentPresenter val = (ContentPresenter)(((object)((existingVisual is ContentPresenter) ? existingVisual : null)) ?? ((object)new ContentPresenter()));
		val.Content = value;
		DataTemplate template = Template;
		if (!object.ReferenceEquals(val.ContentTemplate, template))
		{
			val.ContentTemplate = template;
		}
		return (UIElement)(object)val;
	}
}
