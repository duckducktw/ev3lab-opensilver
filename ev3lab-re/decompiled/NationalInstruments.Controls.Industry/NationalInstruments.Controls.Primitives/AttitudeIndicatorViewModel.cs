using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class AttitudeIndicatorViewModel : DependencyObject
{
	public static readonly DependencyProperty SourceProperty;

	private static readonly DependencyProperty ForegroundProperty;

	private static readonly DependencyProperty UpperForegroundProperty;

	private static readonly DependencyProperty ActualUpperForegroundPropertyKey;

	internal static readonly DependencyProperty ActualUpperForegroundProperty;

	public Brush ActualUpperForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ActualUpperForegroundProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualUpperForegroundPropertyKey, (object)value);
		}
	}

	private Brush Foreground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ForegroundProperty, (object)value);
		}
	}

	private Brush UpperForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(UpperForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UpperForegroundProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static AttitudeIndicatorViewModel()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		SourceProperty = DependencyProperty.RegisterAttached("Source", typeof(AttitudeIndicator), typeof(AttitudeIndicatorViewModel), new PropertyMetadata((object)null, (PropertyChangedCallback)SourceChanged));
		ForegroundProperty = DependencyProperty.Register("Foreground", typeof(Brush), typeof(AttitudeIndicatorViewModel), new PropertyMetadata((object)null, (PropertyChangedCallback)OnParentPropertyChanged));
		UpperForegroundProperty = DependencyProperty.Register("UpperForeground", typeof(Brush), typeof(AttitudeIndicatorViewModel), new PropertyMetadata((object)null, (PropertyChangedCallback)OnParentPropertyChanged));
		ActualUpperForegroundPropertyKey = DependencyProperty.Register("ActualUpperForeground", typeof(Brush), typeof(AttitudeIndicatorViewModel), new PropertyMetadata((object)null));
		ActualUpperForegroundProperty = ActualUpperForegroundPropertyKey;
	}

	public static AttitudeIndicator GetSource(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (AttitudeIndicator)((DependencyObject)element).GetValue(SourceProperty);
	}

	public static void SetSource(UIElement element, AttitudeIndicator value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(SourceProperty, (object)value);
	}

	private static void SourceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		FrameworkElement val = (FrameworkElement)(object)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			AttitudeIndicator attitudeIndicator = (AttitudeIndicator)args.NewValue;
			val.DataContext = ((attitudeIndicator != null) ? new AttitudeIndicatorViewModel(attitudeIndicator) : null);
		}
	}

	private AttitudeIndicatorViewModel(AttitudeIndicator parent)
	{
		BindingOperations.SetBinding((DependencyObject)(object)this, UpperForegroundProperty, (BindingBase)(object)parent.CreateBinding("UpperForeground"));
		BindingOperations.SetBinding((DependencyObject)(object)this, ForegroundProperty, (BindingBase)(object)parent.CreateBinding("Foreground"));
		UpdateFinalForeground();
	}

	private void UpdateFinalForeground()
	{
		ActualUpperForeground = UpperForeground ?? Foreground;
	}

	private static void OnParentPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		((AttitudeIndicatorViewModel)(object)sender).UpdateFinalForeground();
	}
}
