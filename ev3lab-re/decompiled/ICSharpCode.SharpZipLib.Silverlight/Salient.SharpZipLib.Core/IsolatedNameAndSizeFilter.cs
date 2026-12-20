using System;
using System.IO;

namespace Salient.SharpZipLib.Core;

[Obsolete("Use ExtendedPathFilter instead")]
public class IsolatedNameAndSizeFilter : IsolatedPathFilter
{
	private long maxSize_ = long.MaxValue;

	private long minSize_;

	public long MaxSize
	{
		get
		{
			return maxSize_;
		}
		set
		{
			if (value < 0 || minSize_ > value)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			maxSize_ = value;
		}
	}

	public long MinSize
	{
		get
		{
			return minSize_;
		}
		set
		{
			if (value < 0 || maxSize_ < value)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			minSize_ = value;
		}
	}

	public IsolatedNameAndSizeFilter(string filter, long minSize, long maxSize)
		: base(filter)
	{
		MinSize = minSize;
		MaxSize = maxSize;
	}

	public override bool IsMatch(string name)
	{
		bool flag = base.IsMatch(name);
		if (flag)
		{
			FileInfo fileInfo = new FileInfo(name);
			long length = fileInfo.Length;
			flag = MinSize <= length && MaxSize >= length;
		}
		return flag;
	}
}
