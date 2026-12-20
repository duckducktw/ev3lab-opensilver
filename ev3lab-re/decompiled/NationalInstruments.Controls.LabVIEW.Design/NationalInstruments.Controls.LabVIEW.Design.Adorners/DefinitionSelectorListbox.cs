using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class DefinitionSelectorListbox : ListBox
{
	private Dictionary<DependencyObject, ScaledSizeProvider> _sizeBinders = new Dictionary<DependencyObject, ScaledSizeProvider>();

	public static readonly DependencyProperty ScaleFactorProperty = DependencyProperty.Register("ScaleFactor", typeof(double), typeof(DefinitionSelectorListbox), new PropertyMetadata((object)1.0));

	public double ScaleFactor
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleFactorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleFactorProperty, (object)value);
		}
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		base.PrepareContainerForItemOverride(element, item);
		FrameworkElement val = (FrameworkElement)(object)((element is FrameworkElement) ? element : null);
		if (val != null)
		{
			if (item is RowDefinitionViewModel row)
			{
				ScaledSizeProvider scaledSizeProvider = new ScaledSizeProvider(this, row);
				_sizeBinders[element] = scaledSizeProvider;
				Binding val2 = new Binding("ScaledSize");
				val2.Source = scaledSizeProvider;
				BindingOperations.SetBinding(element, FrameworkElement.HeightProperty, (BindingBase)(object)val2);
			}
			else if (item is ColumnDefinitionViewModel column)
			{
				ScaledSizeProvider scaledSizeProvider2 = new ScaledSizeProvider(this, column);
				_sizeBinders[element] = scaledSizeProvider2;
				Binding val3 = new Binding("ScaledSize");
				val3.Source = scaledSizeProvider2;
				BindingOperations.SetBinding(element, FrameworkElement.WidthProperty, (BindingBase)(object)val3);
			}
		}
	}

	protected override void ClearContainerForItemOverride(DependencyObject element, object item)
	{
		_sizeBinders.Remove(element);
		base.ClearContainerForItemOverride(element, item);
	}

	static DefinitionSelectorListbox()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
