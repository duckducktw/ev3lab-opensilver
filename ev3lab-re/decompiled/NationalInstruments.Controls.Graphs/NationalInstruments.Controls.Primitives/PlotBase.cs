using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class PlotBase : DependencyObject, IPlot
{
	public static readonly DependencyProperty LabelProperty;

	public static readonly DependencyProperty LabelTemplateProperty;

	public static readonly DependencyProperty VisibilityProperty;

	public static readonly DependencyProperty DataIntervalProperty;

	private static readonly DependencyProperty IndexPropertyKey;

	internal static readonly DependencyProperty IndexProperty;

	public int Index
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(IndexProperty);
		}
		protected set
		{
			((DependencyObject)this).SetValue(IndexPropertyKey, (object)value);
		}
	}

	public object Label
	{
		get
		{
			return ((DependencyObject)this).GetValue(LabelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelProperty, value);
		}
	}

	public DataTemplate LabelTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(LabelTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelTemplateProperty, (object)value);
		}
	}

	public Visibility Visibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(VisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(VisibilityProperty, (object)value);
		}
	}

	public double DataInterval
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(DataIntervalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DataIntervalProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through ___Core property.")]
	bool IPlot.AdjustHorizontalScale => AdjustHorizontalScaleCore;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through ___Core property.")]
	bool IPlot.AdjustVerticalScale => AdjustVerticalScaleCore;

	protected abstract bool AdjustHorizontalScaleCore { get; }

	protected abstract bool AdjustVerticalScaleCore { get; }

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PlotBase()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		LabelProperty = DependencyProperty.Register("Label", typeof(object), typeof(PlotBase), new PropertyMetadata((object)null));
		LabelTemplateProperty = DependencyProperty.Register("LabelTemplate", typeof(DataTemplate), typeof(PlotBase), new PropertyMetadata((object)null));
		VisibilityProperty = DependencyProperty.Register("Visibility", typeof(Visibility), typeof(PlotBase), new PropertyMetadata((object)(Visibility)0));
		DataIntervalProperty = DependencyProperty.Register("Visibility", typeof(double), typeof(PlotBase), new PropertyMetadata((object)0.0));
		IndexPropertyKey = DependencyProperty.Register("Index", typeof(int), typeof(PlotBase), new PropertyMetadata((object)(-1)));
		IndexProperty = IndexPropertyKey;
	}

	public override string ToString()
	{
		string format = ((Label == null) ? "{0}: Index={1}" : "{0}: Label={2}");
		return format.FormatWithCurrentCulture(((object)this).GetType().GetDisplayName(), Index, Label);
	}
}
