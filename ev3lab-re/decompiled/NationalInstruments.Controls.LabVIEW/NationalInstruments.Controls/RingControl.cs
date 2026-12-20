using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

public class RingControl : RingControlBase<int>, IRingValues
{
	public static readonly DependencyProperty RingInfoProperty = DependencyProperty.Register("RingInfo", typeof(RingDict), typeof(RingControl), new PropertyMetadata((PropertyChangedCallback)RingInfoChangedCallback));

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Needed for side effect of updating menu")]
	public RingDict RingInfo
	{
		get
		{
			return (RingDict)((DependencyObject)this).GetValue(RingInfoProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RingInfoProperty, (object)value);
		}
	}

	public RingControl()
	{
		base.DefaultStyleKey = typeof(RingControl);
	}

	private static void RingInfoChangedCallback(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		RingControl ringControl = (RingControl)(object)obj;
		ringControl.OnRingInfoChanged((RingDict)e.NewValue);
	}

	public void OnRingInfoChanged(RingDict newValue)
	{
		if (newValue != null)
		{
			int num = Index;
			if (num >= newValue.Keys.Count)
			{
				num = ((newValue.Keys.Count > 0) ? (newValue.Keys.Count - 1) : 0);
			}
			RingValues = newValue;
			UpdateMenu(newValue);
			if (num > 0)
			{
				Index = num;
			}
			else if (newValue.Keys.Count > 0)
			{
				OnIndexSet(num);
			}
		}
		else
		{
			RingValues = null;
			UpdateMenu(null);
			Index = -1;
			Value = -1;
		}
	}

	static RingControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
