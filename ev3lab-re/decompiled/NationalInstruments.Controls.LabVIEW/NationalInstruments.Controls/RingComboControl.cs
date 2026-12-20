using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

public class RingComboControl : RingComboBase<int>, IRingValues
{
	public static readonly DependencyProperty RingInfoProperty = DependencyProperty.Register("RingInfo", typeof(RingDict), typeof(RingComboControl), new PropertyMetadata((PropertyChangedCallback)RingInfoChangedCallback));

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

	public RingComboControl()
	{
		base.DefaultStyleKey = typeof(RingComboControl);
	}

	private static void RingInfoChangedCallback(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		RingComboControl ringComboControl = (RingComboControl)(object)obj;
		ringComboControl.OnRingInfoChanged((RingDict)e.NewValue);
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
				if (num != Index)
				{
					Index = num;
				}
				else
				{
					OnIndexChanged(num);
				}
			}
			else if (newValue.Keys.Count > 0)
			{
				OnIndexChanged(num);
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

	static RingComboControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
