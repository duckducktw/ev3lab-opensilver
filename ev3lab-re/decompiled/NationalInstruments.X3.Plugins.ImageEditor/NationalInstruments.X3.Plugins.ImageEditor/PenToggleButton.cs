using System.Windows;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class PenToggleButton : PopupToggleButton
{
	public static readonly DependencyProperty PenSizeProperty = DependencyProperty.Register("PenSize", typeof(PenSize), typeof(PenToggleButton), new PropertyMetadata((object)PenSize.Small));

	public PenSize PenSize
	{
		get
		{
			return (PenSize)((DependencyObject)this).GetValue(PenSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PenSizeProperty, (object)value);
		}
	}

	static PenToggleButton()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
	}
}
