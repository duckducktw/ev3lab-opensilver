using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using ImageTools.Helpers;
using ImageTools.IO;

namespace ImageTools;

[DebuggerDisplay("Image: {PixelWidth}x{PixelHeight}")]
[ContractVerification(false)]
public sealed class ExtendedImage : ImageBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1
	{
		public Rectangle bounds;
	}

	public const double DefaultDensityX = 75.0;

	public const double DefaultDensityY = 75.0;

	private readonly object _lockObject;

	private ImageFrameCollection _frames;

	private ImagePropertyCollection _properties;

	private Uri _uriSource;

	public bool IsLoading { get; private set; }

	public double DensityX { get; set; }

	public double DensityY { get; set; }

	public double InchWidth
	{
		get
		{
			double num = DensityX;
			if (num <= 0.0)
			{
				num = 75.0;
			}
			return (double)PixelWidth / num;
		}
	}

	public double InchHeight
	{
		get
		{
			double num = DensityY;
			if (num <= 0.0)
			{
				num = 75.0;
			}
			return (double)PixelHeight / num;
		}
	}

	public bool IsAnimated => _frames.Count > 0;

	public ImageFrameCollection Frames => _frames;

	public ImagePropertyCollection Properties => _properties;

	public Uri UriSource
	{
		get
		{
			return _uriSource;
		}
		set
		{
			lock (_lockObject)
			{
				_uriSource = value;
				if (UriSource != null)
				{
					LoadAsync(UriSource);
				}
			}
		}
	}

	public event OpenReadCompletedEventHandler DownloadCompleted;

	public event DownloadProgressChangedEventHandler DownloadProgress;

	public event EventHandler LoadingCompleted;

	public event EventHandler<UnhandledExceptionEventArgs> LoadingFailed;

	public static ExtendedImage ApplyFilters(ExtendedImage source, params IImageFilter[] filters)
	{
		_003C_003Ec__DisplayClass1 obj = new _003C_003Ec__DisplayClass1();
		if (__ContractsRuntime.insideContractEvaluation <= 4)
		{
			try
			{
				__ContractsRuntime.insideContractEvaluation++;
				__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
				__ContractsRuntime.Requires<ArgumentException>(source.IsFilled, "Source image has not been loaded.", "source.IsFilled");
				__ContractsRuntime.Requires<ArgumentNullException>(filters != null, "Filters cannot be null.", "filters != null");
			}
			finally
			{
				__ContractsRuntime.insideContractEvaluation--;
			}
		}
		Rectangle bounds = source.Bounds;
		IImageFilter filter;
		for (int i = 0; i < filters.Length; i++)
		{
			filter = filters[i];
			source = PerformAction(source, clone: true, (ImageBase sourceImage, ImageBase targetImage) =>
			{
				filter.Apply(targetImage, sourceImage, bounds);
			});
		}
		return source;
	}

	public static ExtendedImage ApplyFilters(ExtendedImage source, Rectangle rectangle, params IImageFilter[] filters)
	{
		Rectangle rectangle2 = rectangle;
		if (__ContractsRuntime.insideContractEvaluation <= 4)
		{
			try
			{
				__ContractsRuntime.insideContractEvaluation++;
				__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
				__ContractsRuntime.Requires<ArgumentException>(source.IsFilled, "Source image has not been loaded.", "source.IsFilled");
				__ContractsRuntime.Requires<ArgumentNullException>(filters != null, "Filters cannot be null.", "filters != null");
			}
			finally
			{
				__ContractsRuntime.insideContractEvaluation--;
			}
		}
		Rectangle rectangle3 = rectangle;
		IImageFilter filter;
		for (int i = 0; i < filters.Length; i++)
		{
			filter = filters[i];
			source = PerformAction(source, clone: true, (ImageBase sourceImage, ImageBase targetImage) =>
			{
				filter.Apply(targetImage, sourceImage, rectangle3);
			});
		}
		return source;
	}

	public static ExtendedImage Crop(ExtendedImage source, Rectangle bounds)
	{
		Rectangle bounds2 = bounds;
		if (__ContractsRuntime.insideContractEvaluation <= 4)
		{
			try
			{
				__ContractsRuntime.insideContractEvaluation++;
				__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
				__ContractsRuntime.Requires<ArgumentException>(source.IsFilled, "Source image has not been loaded.", "source.IsFilled");
			}
			finally
			{
				__ContractsRuntime.insideContractEvaluation--;
			}
		}
		Rectangle bounds3 = bounds;
		return PerformAction(source, clone: false, (ImageBase sourceImage, ImageBase targetImage) =>
		{
			ImageBase.Crop(sourceImage, targetImage, bounds3);
		});
	}

	public static ExtendedImage Transform(ExtendedImage source, RotationType rotationType, FlippingType flippingType)
	{
		RotationType rotationType2 = rotationType;
		FlippingType flippingType2 = flippingType;
		if (__ContractsRuntime.insideContractEvaluation <= 4)
		{
			try
			{
				__ContractsRuntime.insideContractEvaluation++;
				__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
				__ContractsRuntime.Requires<ArgumentException>(source.IsFilled, "Source image has not been loaded.", "source.IsFilled");
			}
			finally
			{
				__ContractsRuntime.insideContractEvaluation--;
			}
		}
		RotationType rotationType3 = rotationType;
		FlippingType flippingType3 = flippingType;
		return PerformAction(source, clone: false, (ImageBase sourceImage, ImageBase targetImage) =>
		{
			ImageBase.Transform(sourceImage, targetImage, rotationType3, flippingType3);
		});
	}

	public static ExtendedImage Resize(ExtendedImage source, int width, int height, IImageResizer resizer)
	{
		int width2 = width;
		int height2 = height;
		IImageResizer resizer2 = resizer;
		if (__ContractsRuntime.insideContractEvaluation <= 4)
		{
			try
			{
				__ContractsRuntime.insideContractEvaluation++;
				__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
				__ContractsRuntime.Requires<ArgumentException>(source.IsFilled, "Source image has not been loaded.", "source.IsFilled");
				__ContractsRuntime.Requires<ArgumentNullException>(resizer2 != null, "Image Resizer cannot be null.", "resizer != null");
			}
			finally
			{
				__ContractsRuntime.insideContractEvaluation--;
			}
		}
		int width3 = width;
		int height3 = height;
		IImageResizer resizer3 = resizer;
		return PerformAction(source, clone: false, (ImageBase sourceImage, ImageBase targetImage) =>
		{
			resizer3.Resize(sourceImage, targetImage, width3, height3);
		});
	}

	public static ExtendedImage Resize(ExtendedImage source, int size, IImageResizer resizer)
	{
		IImageResizer resizer2 = resizer;
		if (__ContractsRuntime.insideContractEvaluation <= 4)
		{
			try
			{
				__ContractsRuntime.insideContractEvaluation++;
				__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
				__ContractsRuntime.Requires<ArgumentException>(source.IsFilled, "Source image has not been loaded.", "source.IsFilled");
				__ContractsRuntime.Requires<ArgumentNullException>(resizer2 != null, "Image Resizer cannot be null.", "resizer != null");
			}
			finally
			{
				__ContractsRuntime.insideContractEvaluation--;
			}
		}
		IImageResizer resizer3 = resizer;
		int width = 0;
		int height = 0;
		float num = (float)source.PixelWidth / (float)source.PixelHeight;
		if (source.PixelWidth > source.PixelHeight && num > 0f)
		{
			width = size;
			height = (int)((float)width / num);
		}
		else
		{
			height = size;
			width = (int)((float)height * num);
		}
		return PerformAction(source, clone: false, (ImageBase sourceImage, ImageBase targetImage) =>
		{
			resizer3.Resize(sourceImage, targetImage, width, height);
		});
	}

	[ContractVerification(false)]
	private static ExtendedImage PerformAction(ExtendedImage source, bool clone, Action<ImageBase, ImageBase> action)
	{
		VerifyHasLoaded(source);
		ExtendedImage extendedImage = (clone ? new ExtendedImage(source) : new ExtendedImage());
		action(source, extendedImage);
		foreach (ImageFrame frame in source.Frames)
		{
			ImageFrame imageFrame = new ImageFrame();
			action(frame, imageFrame);
			if (!clone)
			{
				extendedImage.Frames.Add(imageFrame);
			}
		}
		return extendedImage;
	}

	private static void VerifyHasLoaded(ExtendedImage image)
	{
		if (!image.IsFilled)
		{
			throw new InvalidOperationException("Image has not been loaded");
		}
		foreach (ImageFrame frame in image.Frames)
		{
			if (frame != null && frame.IsFilled)
			{
				throw new InvalidOperationException("Not all frames has been loaded yet.");
			}
		}
	}

	private void OnDownloadCompleted(OpenReadCompletedEventArgs e)
	{
		DownloadCompleted?.Invoke(this, e);
	}

	private void OnDownloadProgress(DownloadProgressChangedEventArgs e)
	{
		DownloadProgress?.Invoke(this, e);
	}

	private void OnLoadingCompleted(EventArgs e)
	{
		LoadingCompleted?.Invoke(this, e);
	}

	private void OnLoadingFailed(UnhandledExceptionEventArgs e)
	{
		LoadingFailed?.Invoke(this, e);
	}

	public ExtendedImage(int width, int height) : base(width, height)
	{
		__ContractsRuntime.Requires<ArgumentException>(width >= 0, "Width must be greater or equals than zero.", "width >= 0");
		__ContractsRuntime.Requires<ArgumentException>(height >= 0, "Height must be greater or equals than zero.", "height >= 0");
		_lockObject = new object();
		_frames = new ImageFrameCollection();
		_properties = new ImagePropertyCollection();
		DensityX = 75.0;
		DensityY = 75.0;
	}

	public ExtendedImage(ExtendedImage other) : base(other)
	{
		__ContractsRuntime.Requires<ArgumentNullException>(other != null, "Other image cannot be null.", "other != null");
		__ContractsRuntime.Requires<ArgumentException>(other.IsFilled, "Other image has not been loaded.", "other.IsFilled");
		_lockObject = new object();
		_frames = new ImageFrameCollection();
		_properties = new ImagePropertyCollection();
		foreach (ImageFrame frame in other.Frames)
		{
			if (frame != null)
			{
				if (!frame.IsFilled)
				{
					throw new ArgumentException("The image contains a frame that has not been loaded yet.");
				}
				Frames.Add(new ImageFrame(frame));
			}
		}
		DensityX = 75.0;
		DensityY = 75.0;
	}

	public ExtendedImage()
	{
		_lockObject = new object();
		_frames = new ImageFrameCollection();
		_properties = new ImagePropertyCollection();
		// base._002Ector(); (removed)
		DensityX = 75.0;
		DensityY = 75.0;
	}

	public void SetSource(Stream stream)
	{
		__ContractsRuntime.Requires<ArgumentNullException>(stream != null, "Stream cannot be null.", "stream != null");
		if (_uriSource == null)
		{
			LoadAsync(stream);
		}
	}

	private void Load(Stream stream)
	{
		try
		{
			if (!stream.CanRead)
			{
				throw new NotSupportedException("Cannot read from the stream.");
			}
			if (!stream.CanSeek)
			{
				throw new NotSupportedException("The stream does not support seeking.");
			}
			ReadOnlyCollection<IImageDecoder> availableDecoders = Decoders.GetAvailableDecoders();
			if (availableDecoders.Count > 0)
			{
				int num = availableDecoders.Max((IImageDecoder x) => x.HeaderSize);
				if (num > 0)
				{
					byte[] header = new byte[num];
					stream.Read(header, 0, num);
					stream.Position = 0L;
					IImageDecoder imageDecoder = availableDecoders.FirstOrDefault((IImageDecoder x) => x.IsSupportedFileFormat(header));
					if (imageDecoder != null)
					{
						imageDecoder.Decode(this, stream);
						IsLoading = false;
					}
				}
			}
			if (!IsLoading)
			{
				return;
			}
			IsLoading = false;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Image cannot be loaded. Available decoders:");
			foreach (IImageDecoder item in availableDecoders)
			{
				stringBuilder.AppendLine("-" + item);
			}
			throw new UnsupportedImageFormatException(stringBuilder.ToString());
		}
		finally
		{
			stream.Dispose();
		}
	}

	private void LoadAsync(Stream stream)
	{
		Stream stream2 = stream;
		if (__ContractsRuntime.insideContractEvaluation <= 4)
		{
			try
			{
				__ContractsRuntime.insideContractEvaluation++;
				__ContractsRuntime.Requires<InvalidOperationException>(stream2.CanSeek, null, "stream.CanSeek");
			}
			finally
			{
				__ContractsRuntime.insideContractEvaluation--;
			}
		}
		Stream stream3 = stream;
		IsLoading = true;
		ThreadPool.QueueUserWorkItem((object objectState) =>
		{
			try
			{
				Load(stream3);
				OnLoadingCompleted(EventArgs.Empty);
			}
			catch (Exception exception)
			{
				OnLoadingFailed(new UnhandledExceptionEventArgs(exception, isTerminating: false));
			}
		});
	}

	private void LoadAsync(Uri uri)
	{
		try
		{
			bool flag = false;
			if (!uri.IsAbsoluteUri)
			{
				string text = uri.ToString();
				text = text.Replace("\\", "/");
				if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(1);
				}
				Stream localResourceStream = Extensions.GetLocalResourceStream(new Uri(text, UriKind.Relative));
				if (localResourceStream != null)
				{
					LoadAsync(localResourceStream);
					flag = true;
				}
			}
			if (!flag)
			{
				IsLoading = true;
				WebClient webClient = new WebClient();
				webClient.DownloadProgressChanged += webClient_DownloadProgressChanged;
				webClient.OpenReadCompleted += webClient_OpenReadCompleted;
				webClient.OpenReadAsync(uri);
			}
		}
		catch (ArgumentException exception)
		{
			OnLoadingFailed(new UnhandledExceptionEventArgs(exception, isTerminating: false));
		}
		catch (InvalidOperationException exception2)
		{
			OnLoadingFailed(new UnhandledExceptionEventArgs(exception2, isTerminating: false));
		}
	}

	private void webClient_OpenReadCompleted(object sender, OpenReadCompletedEventArgs e)
	{
		try
		{
			if (e.Error == null)
			{
				Stream result = e.Result;
				if (result != null)
				{
					LoadAsync(result);
				}
			}
			else
			{
				OnLoadingFailed(new UnhandledExceptionEventArgs(e.Error, isTerminating: false));
			}
			OnDownloadCompleted(e);
		}
		catch (WebException exception)
		{
			OnLoadingFailed(new UnhandledExceptionEventArgs(exception, isTerminating: false));
		}
	}

	private void webClient_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
	{
		OnDownloadProgress(e);
	}

	public ExtendedImage Clone()
	{
		return new ExtendedImage(this);
	}
}
