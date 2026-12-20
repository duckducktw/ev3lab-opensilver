using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Silverlight.Zip;

public class ZipEntry
{
	[Flags]
	private enum Known : byte
	{
		None = 0,
		Size = 1,
		CompressedSize = 2,
		Crc = 4,
		Time = 8,
		ExternalAttributes = 0x10
	}

	internal int AESKeySize;

	private Known _known;

	private int _externalFileAttributes = -1;

	private ushort _versionMadeBy;

	private readonly string _name;

	private ulong _size;

	private ulong _compressedSize;

	private readonly ushort _versionToExtract;

	private uint _crc;

	private uint _dosTime;

	private CompressionMethod _method = CompressionMethod.Deflated;

	private byte[] _extra;

	private string _comment;

	private int _flags;

	private long _zipFileIndex = -1L;

	private long _offset;

	private bool _forceZip64;

	public bool HasCrc => (_known & Known.Crc) != 0;

	public bool IsCrypted
	{
		get
		{
			return (_flags & 1) != 0;
		}
		set
		{
			if (value)
			{
				_flags |= 1;
			}
			else
			{
				_flags &= -2;
			}
		}
	}

	public bool IsUnicodeText
	{
		get
		{
			return (_flags & 0x800) != 0;
		}
		set
		{
			if (value)
			{
				_flags |= 2048;
			}
			else
			{
				_flags &= -2049;
			}
		}
	}

	internal byte CryptoCheckValue { get; set; }

	public int Flags
	{
		get
		{
			return _flags;
		}
		set
		{
			_flags = value;
		}
	}

	public long ZipFileIndex
	{
		get
		{
			return _zipFileIndex;
		}
		set
		{
			_zipFileIndex = value;
		}
	}

	public long Offset
	{
		get
		{
			return _offset;
		}
		set
		{
			_offset = value;
		}
	}

	public int ExternalFileAttributes
	{
		get
		{
			if ((_known & Known.ExternalAttributes) == 0)
			{
				return -1;
			}
			return _externalFileAttributes;
		}
		set
		{
			_externalFileAttributes = value;
			_known |= Known.ExternalAttributes;
		}
	}

	public int VersionMadeBy => _versionMadeBy & 0xFF;

	public bool IsDOSEntry => HostSystem == 0 || HostSystem == 10;

	public int HostSystem
	{
		get
		{
			return (_versionMadeBy >> 8) & 0xFF;
		}
		set
		{
			_versionMadeBy &= 255;
			_versionMadeBy |= (ushort)((value & 0xFF) << 8);
		}
	}

	public int Version
	{
		get
		{
			if (_versionToExtract != 0)
			{
				return _versionToExtract;
			}
			int result = 10;
			if (AESKeySize > 0)
			{
				result = 51;
			}
			else if (CentralHeaderRequiresZip64)
			{
				result = 45;
			}
			else if (CompressionMethod.Deflated == _method)
			{
				result = 20;
			}
			else if (IsDirectory)
			{
				result = 20;
			}
			else if (IsCrypted)
			{
				result = 20;
			}
			else if (HasDosAttributes(8))
			{
				result = 11;
			}
			return result;
		}
	}

	public bool CanDecompress => Version <= 51 && (Version == 10 || Version == 11 || Version == 20 || Version == 45 || Version == 51) && IsCompressionMethodSupported();

	public bool LocalHeaderRequiresZip64
	{
		get
		{
			bool flag = _forceZip64;
			if (!flag)
			{
				ulong num = _compressedSize;
				if (_versionToExtract == 0 && IsCrypted)
				{
					num += 12;
				}
				flag = (_size >= uint.MaxValue || num >= uint.MaxValue) && (_versionToExtract == 0 || _versionToExtract >= 45);
			}
			return flag;
		}
	}

	public bool CentralHeaderRequiresZip64 => LocalHeaderRequiresZip64 || _offset >= uint.MaxValue;

	public long DosTime
	{
		get
		{
			if ((_known & Known.Time) == 0)
			{
				return 0L;
			}
			return _dosTime;
		}
		set
		{
			_dosTime = (uint)value;
			_known |= Known.Time;
		}
	}

	public DateTime DateTime
	{
		get
		{
			uint second = Math.Min(59u, 2 * (_dosTime & 0x1F));
			uint minute = Math.Min(59u, (_dosTime >> 5) & 0x3F);
			uint hour = Math.Min(23u, (_dosTime >> 11) & 0x1F);
			uint month = Math.Max(1u, Math.Min(12u, (_dosTime >> 21) & 0xF));
			uint year = ((_dosTime >> 25) & 0x7F) + 1980;
			int day = Math.Max(1, Math.Min(DateTime.DaysInMonth((int)year, (int)month), (int)((_dosTime >> 16) & 0x1F)));
			return new DateTime((int)year, (int)month, day, (int)hour, (int)minute, (int)second);
		}
		set
		{
			uint num = (uint)value.Year;
			uint num2 = (uint)value.Month;
			uint num3 = (uint)value.Day;
			uint num4 = (uint)value.Hour;
			uint num5 = (uint)value.Minute;
			uint num6 = (uint)value.Second;
			if (num < 1980)
			{
				num = 1980u;
				num2 = 1u;
				num3 = 1u;
				num4 = 0u;
				num5 = 0u;
				num6 = 0u;
			}
			else if (num > 2107)
			{
				num = 2107u;
				num2 = 12u;
				num3 = 31u;
				num4 = 23u;
				num5 = 59u;
				num6 = 59u;
			}
			DosTime = (((num - 1980) & 0x7F) << 25) | (num2 << 21) | (num3 << 16) | (num4 << 11) | (num5 << 5) | (num6 >> 1);
		}
	}

	public string Name => _name;

	public long Size
	{
		get
		{
			return ((_known & Known.Size) != 0) ? ((long)_size) : (-1L);
		}
		set
		{
			_size = (ulong)value;
			_known |= Known.Size;
		}
	}

	public long CompressedSize
	{
		get
		{
			return ((_known & Known.CompressedSize) != 0) ? ((long)_compressedSize) : (-1L);
		}
		set
		{
			_compressedSize = (ulong)value;
			_known |= Known.CompressedSize;
		}
	}

	public long Crc
	{
		get
		{
			return ((_known & Known.Crc) != 0) ? ((long)_crc & 0xFFFFFFFFL) : (-1);
		}
		set
		{
			if ((_crc & -4294967296L) != 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_crc = (uint)value;
			_known |= Known.Crc;
		}
	}

	public CompressionMethod CompressionMethod
	{
		get
		{
			return _method;
		}
		set
		{
			if (!IsCompressionMethodSupported(value))
			{
				throw new NotSupportedException("Compression method not supported");
			}
			_method = value;
		}
	}

	internal CompressionMethod CompressionMethodForHeader => (AESKeySize > 0) ? CompressionMethod.WinZipAES : _method;

	public byte[] ExtraData
	{
		get
		{
			return _extra;
		}
		set
		{
			if (value == null)
			{
				_extra = null;
				return;
			}
			if (value.Length > 65535)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_extra = new byte[value.Length];
			Array.Copy(value, 0, _extra, 0, value.Length);
		}
	}

	internal int AESSaltLen => AESKeySize / 16;

	internal int AESOverheadSize => 12 + AESSaltLen;

	public string Comment
	{
		get
		{
			return _comment;
		}
		set
		{
			if (value != null && value.Length > 65535)
			{
				throw new ArgumentOutOfRangeException("value", "cannot exceed 65535");
			}
			_comment = value;
		}
	}

	public bool IsDirectory
	{
		get
		{
			int length = _name.Length;
			return (length > 0 && (_name[length - 1] == '/' || _name[length - 1] == '\\')) || HasDosAttributes(16);
		}
	}

	public bool IsFile => !IsDirectory && !HasDosAttributes(8);

	public ZipEntry(string name)
		: this(name, 0, 51, CompressionMethod.Deflated)
	{
	}

	internal ZipEntry(string name, int versionRequiredToExtract)
		: this(name, versionRequiredToExtract, 51, CompressionMethod.Deflated)
	{
	}

	internal ZipEntry(string name, int versionRequiredToExtract, int madeByInfo, CompressionMethod method)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (name.Length > 65535)
		{
			throw new ArgumentException("Name is too long", "name");
		}
		if (versionRequiredToExtract != 0 && versionRequiredToExtract < 10)
		{
			throw new ArgumentOutOfRangeException("versionRequiredToExtract");
		}
		DateTime = DateTime.Now;
		_name = name;
		_versionMadeBy = (ushort)madeByInfo;
		_versionToExtract = (ushort)versionRequiredToExtract;
		_method = method;
	}

	[Obsolete("Use Clone instead")]
	public ZipEntry(ZipEntry entry)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		_known = entry._known;
		_name = entry._name;
		_size = entry._size;
		_compressedSize = entry._compressedSize;
		_crc = entry._crc;
		_dosTime = entry._dosTime;
		_method = entry._method;
		_comment = entry._comment;
		_versionToExtract = entry._versionToExtract;
		_versionMadeBy = entry._versionMadeBy;
		_externalFileAttributes = entry._externalFileAttributes;
		_flags = entry._flags;
		_zipFileIndex = entry._zipFileIndex;
		_offset = entry._offset;
		_forceZip64 = entry._forceZip64;
		if (entry._extra != null)
		{
			_extra = new byte[entry._extra.Length];
			Array.Copy(entry._extra, 0, _extra, 0, entry._extra.Length);
		}
	}

	private bool HasDosAttributes(int attributes)
	{
		bool result = false;
		if ((_known & Known.ExternalAttributes) != 0 && (HostSystem == 0 || HostSystem == 10) && (ExternalFileAttributes & attributes) == attributes)
		{
			result = true;
		}
		return result;
	}

	public void ForceZip64()
	{
		_forceZip64 = true;
	}

	public bool IsZip64Forced()
	{
		return _forceZip64;
	}

	internal void ProcessExtraData(bool localHeader)
	{
		ZipExtraData zipExtraData = new ZipExtraData(_extra);
		if (zipExtraData.Find(1))
		{
			_forceZip64 = true;
			if (zipExtraData.ValueLength < 4)
			{
				throw new ZipException("Extra data extended Zip64 information length is invalid");
			}
			if (localHeader || _size == uint.MaxValue)
			{
				_size = (ulong)zipExtraData.ReadLong();
			}
			if (localHeader || _compressedSize == uint.MaxValue)
			{
				_compressedSize = (ulong)zipExtraData.ReadLong();
			}
			if (!localHeader && _offset == uint.MaxValue)
			{
				_offset = zipExtraData.ReadLong();
			}
		}
		else if ((_versionToExtract & 0xFF) >= 45 && (_size == uint.MaxValue || _compressedSize == uint.MaxValue))
		{
			throw new ZipException("Zip64 Extended information required but is missing.");
		}
		if (zipExtraData.Find(10))
		{
			if (zipExtraData.ValueLength < 4)
			{
				throw new ZipException("NTFS Extra data invalid");
			}
			zipExtraData.ReadInt();
			while (zipExtraData.UnreadCount >= 4)
			{
				int num = zipExtraData.ReadShort();
				int num2 = zipExtraData.ReadShort();
				if (num == 1)
				{
					if (num2 >= 24)
					{
						long fileTime = zipExtraData.ReadLong();
						zipExtraData.ReadLong();
						zipExtraData.ReadLong();
						DateTime = DateTime.FromFileTime(fileTime);
					}
					break;
				}
				zipExtraData.Skip(num2);
			}
		}
		else if (zipExtraData.Find(21589))
		{
			int valueLength = zipExtraData.ValueLength;
			int num3 = zipExtraData.ReadByte();
			if ((num3 & 1) != 0 && valueLength >= 5)
			{
				int seconds = zipExtraData.ReadInt();
				DateTime = (new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds, 0)).ToLocalTime();
			}
		}
		if (_method == CompressionMethod.WinZipAES)
		{
			throw new ZipException("AES unsupported");
		}
	}

	public bool IsCompressionMethodSupported()
	{
		return IsCompressionMethodSupported(CompressionMethod);
	}

	public object Clone()
	{
		ZipEntry zipEntry = (ZipEntry)MemberwiseClone();
		if (_extra != null)
		{
			zipEntry._extra = new byte[_extra.Length];
			Array.Copy(_extra, 0, zipEntry._extra, 0, _extra.Length);
		}
		return zipEntry;
	}

	public override string ToString()
	{
		return _name;
	}

	public static bool IsCompressionMethodSupported(CompressionMethod method)
	{
		return method == CompressionMethod.Deflated || method == CompressionMethod.Stored;
	}

	public static string CleanName(string name)
	{
		if (name == null)
		{
			return string.Empty;
		}
		if (Path.IsPathRooted(name))
		{
			name = name.Substring(Path.GetPathRoot(name).Length);
		}
		name = name.Replace("\\", "/");
		while (name.Length > 0 && name[0] == '/')
		{
			name = name.Remove(0, 1);
		}
		return name;
	}
}
