using System;

namespace FluxJpeg.Core;

internal class Image
{
	private delegate void ConvertColor(ref byte c1, ref byte c2, ref byte c3);

	private ColorModel _cm;

	private byte[][,] _raster;

	private int width;

	private int height;

	public byte[][,] Raster => _raster;

	public ColorModel ColorModel => _cm;

	public double DensityX { get; set; }

	public double DensityY { get; set; }

	public int ComponentCount => _raster.Length;

	public int Width => width;

	public int Height => height;

	public Image ChangeColorSpace(ColorSpace cs)
	{
		if (_cm.ColorSpace == cs)
		{
			return this;
		}
		byte[] array = new byte[3];
		byte[] array2 = new byte[3];
		if (_cm.ColorSpace == ColorSpace.RGB && cs == ColorSpace.YCbCr)
		{
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					YCbCr.fromRGB(ref _raster[0][i, j], ref _raster[1][i, j], ref _raster[2][i, j]);
				}
			}
			_cm.ColorSpace = ColorSpace.YCbCr;
		}
		else if (_cm.ColorSpace == ColorSpace.YCbCr && cs == ColorSpace.RGB)
		{
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					YCbCr.toRGB(ref _raster[0][i, j], ref _raster[1][i, j], ref _raster[2][i, j]);
				}
			}
			_cm.ColorSpace = ColorSpace.RGB;
		}
		else if (_cm.ColorSpace == ColorSpace.Gray && cs == ColorSpace.YCbCr)
		{
			byte[,] array3 = new byte[width, height];
			byte[,] array4 = new byte[width, height];
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					array3[i, j] = 128;
					array4[i, j] = 128;
				}
			}
			_raster = new byte[3][,]
			{
				_raster[0],
				array3,
				array4
			};
			_cm.ColorSpace = ColorSpace.YCbCr;
		}
		else
		{
			if (_cm.ColorSpace != ColorSpace.Gray || cs != ColorSpace.RGB)
			{
				throw new Exception("Colorspace conversion not supported.");
			}
			ChangeColorSpace(ColorSpace.YCbCr);
			ChangeColorSpace(ColorSpace.RGB);
		}
		return this;
	}

	public Image(ColorModel cm, byte[][,] raster)
	{
		width = raster[0].GetLength(0);
		height = raster[0].GetLength(1);
		_cm = cm;
		_raster = raster;
	}

	public static byte[][,] CreateRaster(int width, int height, int bands)
	{
		byte[][,] array = new byte[bands][,];
		for (int i = 0; i < bands; i++)
		{
			array[i] = new byte[width, height];
		}
		return array;
	}
}
