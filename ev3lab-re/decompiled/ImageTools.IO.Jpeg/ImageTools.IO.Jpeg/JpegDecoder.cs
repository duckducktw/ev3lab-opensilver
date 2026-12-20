using System.Globalization;
using System.IO;
using FluxJpeg.Core;
using FluxJpeg.Core.Decoder;
using ImageTools.Helpers;

namespace ImageTools.IO.Jpeg;

public class JpegDecoder : IImageDecoder
{
	public int HeaderSize => 11;

	public bool IsSupportedFileExtension(string extension)
	{
		Guard.NotNullOrEmpty(extension, "extension");
		string text = extension.ToUpper(CultureInfo.CurrentCulture);
		return text == "JPG" || text == "JPEG" || text == "JFIF";
	}

	public bool IsSupportedFileFormat(byte[] header)
	{
		Guard.NotNull(header, "header");
		bool result = false;
		if (header.Length >= 11)
		{
			bool flag = IsJpeg(header);
			bool flag2 = IsExif(header);
			result = flag || flag2;
		}
		return result;
	}

	private bool IsExif(byte[] header)
	{
		return header[6] == 69 && header[7] == 120 && header[8] == 105 && header[9] == 102 && header[10] == 0;
	}

	private static bool IsJpeg(byte[] header)
	{
		return header[6] == 74 && header[7] == 70 && header[8] == 73 && header[9] == 70 && header[10] == 0;
	}

	public void Decode(ExtendedImage image, Stream stream)
	{
		Guard.NotNull(image, "image");
		Guard.NotNull(stream, "stream");
		FluxJpeg.Core.Decoder.JpegDecoder jpegDecoder = new FluxJpeg.Core.Decoder.JpegDecoder(stream);
		DecodedJpeg decodedJpeg = jpegDecoder.Decode();
		decodedJpeg.Image.ChangeColorSpace(ColorSpace.RGB);
		int width = decodedJpeg.Image.Width;
		int height = decodedJpeg.Image.Height;
		byte[] array = new byte[width * height * 4];
		byte[][,] raster = decodedJpeg.Image.Raster;
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				int num = (i * width + j) * 4;
				array[num] = raster[0][j, i];
				array[num + 1] = raster[1][j, i];
				array[num + 2] = raster[2][j, i];
				array[num + 3] = byte.MaxValue;
			}
		}
		image.DensityX = decodedJpeg.Image.DensityX;
		image.DensityY = decodedJpeg.Image.DensityY;
		image.SetPixels(width, height, array);
	}
}
