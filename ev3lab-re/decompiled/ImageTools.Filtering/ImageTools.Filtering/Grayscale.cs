using System;
using System.Diagnostics.Contracts;
using System.Windows.Media;

namespace ImageTools.Filtering;

public abstract class Grayscale : IImageFilter
{
	private double _cr;

	private double _cg;

	private double _cb;

	protected Grayscale(double redCoefficient, double greenCoefficient, double blueCoefficient)
	{
		_cr = redCoefficient;
		_cg = greenCoefficient;
		_cb = blueCoefficient;
	}

	[ContractVerification(false)]
	public void Apply(ImageBase target, ImageBase source, Rectangle rectangle)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		__ContractsRuntime.Requires<ArgumentNullException>(target != null, "Target image cannot be null.", "target != null");
		__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
		byte b = 0;
		for (int i = rectangle.Y; i < rectangle.Bottom; i++)
		{
			for (int j = rectangle.X; j < rectangle.Right; j++)
			{
				Color value = source[j, i];
				b = (value.G = (value.R = (byte)((double)(int)value.R * _cr + (double)(int)value.G * _cg + (double)(int)value.B * _cb)));
				value.B = b;
				target[j, i] = value;
			}
		}
	}
}
