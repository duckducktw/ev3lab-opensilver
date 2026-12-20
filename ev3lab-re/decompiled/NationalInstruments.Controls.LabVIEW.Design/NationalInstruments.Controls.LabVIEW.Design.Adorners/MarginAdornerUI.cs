using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[TemplateVisualState(GroupName = "ActiveStates", Name = "Active")]
[TemplateVisualState(GroupName = "ActiveStates", Name = "Inactive")]
public class MarginAdornerUI : Control
{
	private const string ActiveStatesGroupName = "ActiveStates";

	private const string ActiveStateName = "Active";

	private const string InactiveStateName = "Inactive";

	public static readonly DependencyProperty ActiveProperty = DependencyProperty.Register("Active", typeof(bool), typeof(MarginAdornerUI), new PropertyMetadata((object)false, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is MarginAdornerUI marginAdornerUI)
		{
			marginAdornerUI.GoToState(useTransitions: true);
		}
	})));

	public bool Active
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ActiveProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ActiveProperty, (object)value);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		GoToState(useTransitions: false);
	}

	private void GoToState(bool useTransitions)
	{
		if (Active)
		{
			VisualStateManager.GoToState((Control)(object)this, "Active", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Inactive", useTransitions);
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return base.MeasureOverride(availableSize);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return base.ArrangeOverride(finalSize);
	}

	static MarginAdornerUI()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
	}
}
