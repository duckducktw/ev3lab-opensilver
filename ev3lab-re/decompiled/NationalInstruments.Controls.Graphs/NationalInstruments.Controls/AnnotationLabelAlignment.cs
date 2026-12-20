using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(AnnotationAlignmentConverter))]
public class AnnotationLabelAlignment
{
	public BoundsAlignment Alignment { get; private set; }

	public double XOffset { get; private set; }

	public double YOffset { get; private set; }

	public AnnotationLabelAlignment(BoundsAlignment boundsAlignment, double xOffset, double yOffset)
	{
		Alignment = boundsAlignment;
		XOffset = xOffset;
		YOffset = yOffset;
	}

	public override string ToString()
	{
		if (XOffset == 0.0 && YOffset == 0.0)
		{
			return Alignment.ToString();
		}
		return Alignment.ToString() + ": " + XOffset.ToString(CultureInfo.CurrentCulture) + ", " + YOffset.ToString(CultureInfo.CurrentCulture);
	}
}
