using System;
using ICSharpCode.SharpZipLib.Silverlight.Core;
using ICSharpCode.SharpZipLib.Silverlight.Zip;

namespace Salient.SharpZipLib.Zip;

public class IsolatedZipEntryFactory : IEntryFactory
{
	public enum TimeSetting
	{
		LastWriteTime,
		LastWriteTimeUtc,
		CreateTime,
		CreateTimeUtc,
		LastAccessTime,
		LastAccessTimeUtc,
		Fixed
	}

	private INameTransform nameTransform_;

	private DateTime fixedDateTime_ = DateTime.Now;

	private TimeSetting timeSetting_;

	private bool isUnicodeText_;

	private int getAttributes_ = -1;

	private int setAttributes_;

	public INameTransform NameTransform
	{
		get
		{
			return nameTransform_;
		}
		set
		{
			if (value == null)
			{
				nameTransform_ = new ZipNameTransform();
			}
			else
			{
				nameTransform_ = value;
			}
		}
	}

	public TimeSetting Setting
	{
		get
		{
			return timeSetting_;
		}
		set
		{
			timeSetting_ = value;
		}
	}

	public DateTime FixedDateTime
	{
		get
		{
			return fixedDateTime_;
		}
		set
		{
			if (value.Year < 1970)
			{
				throw new ArgumentException("Value is too old to be valid", "value");
			}
			fixedDateTime_ = value;
		}
	}

	public int GetAttributes
	{
		get
		{
			return getAttributes_;
		}
		set
		{
			getAttributes_ = value;
		}
	}

	public int SetAttributes
	{
		get
		{
			return setAttributes_;
		}
		set
		{
			setAttributes_ = value;
		}
	}

	public bool IsUnicodeText
	{
		get
		{
			return isUnicodeText_;
		}
		set
		{
			isUnicodeText_ = value;
		}
	}

	public IsolatedZipEntryFactory()
	{
		nameTransform_ = new ZipNameTransform();
	}

	public IsolatedZipEntryFactory(TimeSetting timeSetting)
	{
		timeSetting_ = timeSetting;
		nameTransform_ = new ZipNameTransform();
	}

	public IsolatedZipEntryFactory(DateTime time)
	{
		timeSetting_ = TimeSetting.Fixed;
		FixedDateTime = time;
		nameTransform_ = new ZipNameTransform();
	}

	public ZipEntry MakeFileEntry(string fileName)
	{
		return MakeFileEntry(fileName, ignored: true);
	}

	public ZipEntry MakeFileEntry(string fileName, bool ignored)
	{
		ZipEntry zipEntry = new ZipEntry(nameTransform_.TransformFile(fileName));
		zipEntry.IsUnicodeText = isUnicodeText_;
		if (timeSetting_ == TimeSetting.Fixed)
		{
			zipEntry.DateTime = fixedDateTime_;
		}
		if (setAttributes_ != 0)
		{
			zipEntry.ExternalFileAttributes = setAttributes_;
		}
		return zipEntry;
	}

	public ZipEntry MakeDirectoryEntry(string directoryName)
	{
		return MakeDirectoryEntry(directoryName, ignored: true);
	}

	public ZipEntry MakeDirectoryEntry(string directoryName, bool ignored)
	{
		ZipEntry zipEntry = new ZipEntry(nameTransform_.TransformDirectory(directoryName));
		zipEntry.IsUnicodeText = isUnicodeText_;
		zipEntry.Size = 0L;
		ZipEntry zipEntry2 = zipEntry;
		if (timeSetting_ == TimeSetting.Fixed)
		{
			zipEntry2.DateTime = fixedDateTime_;
		}
		int externalFileAttributes = setAttributes_ | 0x10;
		zipEntry2.ExternalFileAttributes = externalFileAttributes;
		return zipEntry2;
	}
}
