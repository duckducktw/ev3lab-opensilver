using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class EditableImage
{
	public class EditableImageErrorEventArgs : EventArgs
	{
		private string _errorMessage = string.Empty;

		public string ErrorMessage
		{
			get
			{
				return _errorMessage;
			}
			set
			{
				_errorMessage = value;
			}
		}
	}

	private int _width;

	private int _height;

	private bool _init;

	private byte[] _buffer;

	private int _rowLength;

	public int Width
	{
		get
		{
			return _width;
		}
		set
		{
			if (_init)
			{
				OnImageError("Error: Cannot change Width after the EditableImage has been initialized");
			}
			else if (value <= 0 || value > 2047)
			{
				OnImageError("Error: Width must be between 0 and 2047");
			}
			else
			{
				_width = value;
			}
		}
	}

	public int Height
	{
		get
		{
			return _height;
		}
		set
		{
			if (_init)
			{
				OnImageError("Error: Cannot change Height after the EditableImage has been initialized");
			}
			else if (value <= 0 || value > 2047)
			{
				OnImageError("Error: Height must be between 0 and 2047");
			}
			else
			{
				_height = value;
			}
		}
	}

	public event EventHandler<EditableImageErrorEventArgs> ImageError;

	public EditableImage(WriteableBitmap source)
		: this(((BitmapSource)source).PixelWidth, ((BitmapSource)source).PixelHeight)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Width; i++)
		{
			for (int j = 0; j < Height; j++)
			{
				Color color = PixelGridBase<int>.PArgbInt32ToArgb(source.Pixels[i + j * Width]);
				SetPixel(i, j, color);
			}
		}
	}

	public EditableImage(int width, int height)
	{
		Width = width;
		Height = height;
	}

	public void SetPixel(int col, int row, Color color)
	{
		SetPixel(col, row, color.R, color.G, color.B, color.A);
	}

	public void SetPixel(int col, int row, byte red, byte green, byte blue, byte alpha)
	{
		if (!_init)
		{
			_rowLength = _width * 4 + 1;
			_buffer = new byte[_rowLength * _height];
			for (int i = 0; i < _height; i++)
			{
				_buffer[i * _rowLength] = 0;
			}
			_init = true;
		}
		if (col > _width || col < 0)
		{
			OnImageError("Error: Column must be greater than 0 and less than the Width");
		}
		else if (row > _height || row < 0)
		{
			OnImageError("Error: Row must be greater than 0 and less than the Height");
		}
		int num = _rowLength * row + col * 4 + 1;
		_buffer[num] = red;
		_buffer[num + 1] = green;
		_buffer[num + 2] = blue;
		_buffer[num + 3] = alpha;
	}

	public Color GetPixel(int col, int row)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (col > _width || col < 0)
		{
			OnImageError("Error: Column must be greater than 0 and less than the Width");
		}
		else if (row > _height || row < 0)
		{
			OnImageError("Error: Row must be greater than 0 and less than the Height");
		}
		Color result = default;
		int num = _rowLength * row + col + 1;
		result.R = _buffer[num];
		result.G = _buffer[num + 1];
		result.B = _buffer[num + 2];
		result.A = _buffer[num + 3];
		return result;
	}

	public MemoryStream GetStream()
	{
		if (!_init)
		{
			OnImageError("Error: Image has not been initialized");
			return null;
		}
		return PngEncoder.Encode(_buffer, _width, _height);
	}

	private void OnImageError(string msg)
	{
		if (ImageError != null)
		{
			EditableImageErrorEventArgs e = new EditableImageErrorEventArgs();
			e.ErrorMessage = msg;
			ImageError(this, e);
		}
	}
}
