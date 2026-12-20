namespace System.Windows.Media.Imaging;

public struct BitmapContext : IDisposable
{
	private readonly WriteableBitmap writeableBitmap;

	private readonly ReadWriteMode mode;

	public WriteableBitmap WriteableBitmap => writeableBitmap;

	public int Width => ((BitmapSource)writeableBitmap).PixelWidth;

	public int Height => ((BitmapSource)writeableBitmap).PixelHeight;

	public int[] Pixels => writeableBitmap.Pixels;

	public int Length => writeableBitmap.Pixels.Length;

	public BitmapContext(WriteableBitmap writeableBitmap)
		: this(writeableBitmap, ReadWriteMode.ReadWrite)
	{
	}

	public BitmapContext(WriteableBitmap writeableBitmap, ReadWriteMode mode)
	{
		this.writeableBitmap = writeableBitmap;
		this.mode = mode;
	}

	public static void BlockCopy(BitmapContext src, int srcOffset, BitmapContext dest, int destOffset, int count)
	{
		Buffer.BlockCopy(src.Pixels, srcOffset, dest.Pixels, destOffset, count);
	}

	public static void BlockCopy(Array src, int srcOffset, BitmapContext dest, int destOffset, int count)
	{
		Buffer.BlockCopy(src, srcOffset, dest.Pixels, destOffset, count);
	}

	public static void BlockCopy(BitmapContext src, int srcOffset, Array dest, int destOffset, int count)
	{
		Buffer.BlockCopy(src.Pixels, srcOffset, dest, destOffset, count);
	}

	public void Clear()
	{
		int[] pixels = writeableBitmap.Pixels;
		Array.Clear(pixels, 0, pixels.Length);
	}

	public void Dispose()
	{
	}
}
