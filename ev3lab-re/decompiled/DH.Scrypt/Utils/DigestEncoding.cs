namespace Utils;

internal static class DigestEncoding
{
	internal static byte[] SHA1()
	{
		return new byte[15]
		{
			48, 33, 48, 9, 6, 5, 43, 14, 3, 2,
			26, 5, 0, 4, 20
		};
	}

	internal static byte[] SHA256()
	{
		return new byte[19]
		{
			48, 49, 48, 13, 6, 9, 96, 134, 72, 1,
			101, 3, 4, 2, 1, 5, 0, 4, 32
		};
	}

	internal static byte[] SHA384()
	{
		return new byte[19]
		{
			48, 65, 48, 13, 6, 9, 96, 134, 72, 1,
			101, 3, 4, 2, 2, 5, 0, 4, 48
		};
	}

	internal static byte[] SHA512()
	{
		return new byte[19]
		{
			48, 81, 48, 13, 6, 9, 96, 134, 72, 1,
			101, 3, 4, 2, 3, 5, 0, 4, 64
		};
	}

	internal static byte[] MD2()
	{
		return new byte[18]
		{
			48, 32, 48, 12, 6, 8, 42, 134, 72, 134,
			247, 13, 2, 2, 5, 0, 4, 16
		};
	}

	internal static byte[] MD5()
	{
		return new byte[18]
		{
			48, 32, 48, 12, 6, 8, 42, 134, 72, 134,
			247, 13, 2, 5, 5, 0, 4, 16
		};
	}
}
