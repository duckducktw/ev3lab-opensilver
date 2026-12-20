using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public class FadeRamp : ColorRamp
{
	public static readonly DependencyProperty FadeColorProperty;

	private bool _privateBackingFieldForProperty_FadeColor_RevertingDependencyPropertyChange_SL;

	public Color FadeColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(FadeColorProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(FadeColorProperty, (object)value);
		}
	}

	public override void GetColorData(int[] colorData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Color fadeColor = FadeColor;
		int num = (fadeColor.R << 16) + (fadeColor.G << 8) + fadeColor.B;
		for (int i = 0; i < colorData.Length; i++)
		{
			colorData[i] = ((colorData.Length - i) * fadeColor.A / colorData.Length << 24) + num;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static FadeRamp()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		FadeColorProperty = DependencyProperty.Register("FadeColor", typeof(Color), typeof(FadeRamp), new PropertyMetadata((object)Colors.Black, (PropertyChangedCallback)FadeColorChangedShim));
	}

	private static void FadeColorChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FadeRamp fadeRamp = (FadeRamp)(object)d;
		if (!fadeRamp._privateBackingFieldForProperty_FadeColor_RevertingDependencyPropertyChange_SL)
		{
			if (fadeRamp.IsFrozen)
			{
				fadeRamp._privateBackingFieldForProperty_FadeColor_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)fadeRamp).SetValue(FadeColorProperty, e.OldValue);
				fadeRamp._privateBackingFieldForProperty_FadeColor_RevertingDependencyPropertyChange_SL = false;
				fadeRamp.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", fadeRamp);
			}
			fadeRamp.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}
}
