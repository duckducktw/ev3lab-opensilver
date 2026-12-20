using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
public class RxeCodeStreamReader
{
	private const int NotAClump = 255;

	private byte[] _imageData;

	private byte[] _dataSpace;

	private byte[] _dynamicData;

	private string _headerString;

	private ushort _dsTocCount;

	private ushort _iniitalSize;

	private ushort _staticSize;

	private ushort _defaultDataSize;

	private ushort _dynamicDefaultOffset;

	private ushort _dynamicDefaultSize;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ushort _memoryMangerHead;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ushort _memoryManagerTail;

	private ushort _dopeVectorOffset;

	private ushort _clumpCount;

	private ushort _codeWordCount;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ushort _dataspaceTocOffest;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ushort _dataspaceOffset;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ushort _clumpsOffset;

	private ushort _codeOffset;

	private List<string> _dataSpaceDescriptions;

	private List<DataSpaceTocRecord> _dataspaceToc;

	private List<DopeVector> _dopestOfVectors;

	private List<ClumpRecord> _clumps;

	public int CodeOffset => _codeOffset;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<string> DataSpaceDescriptions
	{
		get
		{
			return _dataSpaceDescriptions;
		}
		set
		{
			_dataSpaceDescriptions = value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dataspace", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<DataSpaceTocRecord> DataspaceToc => _dataspaceToc;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<DopeVector> DopeVectors => _dopestOfVectors;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<ClumpRecord> Clumps => _clumps;

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public string GetFileHeaderInfo()
	{
		string empty = string.Empty;
		object obj = empty;
		empty = string.Concat(new object[4] { obj, "Count ", _dsTocCount, "\n" });
		object obj2 = empty;
		empty = string.Concat(new object[4] { obj2, "initial Size ", _iniitalSize, "\n" });
		object obj3 = empty;
		empty = string.Concat(new object[4] { obj3, "static Size ", _staticSize, "\n" });
		object obj4 = empty;
		empty = string.Concat(new object[4] { obj4, "default DataSize ", _defaultDataSize, "\n" });
		object obj5 = empty;
		empty = string.Concat(new object[4] { obj5, "dynamic DefaultOffset ", _dynamicDefaultOffset, "\n" });
		object obj6 = empty;
		empty = string.Concat(new object[4] { obj6, "dynamic DefaultSize ", _dynamicDefaultSize, "\n" });
		object obj7 = empty;
		return string.Concat(new object[4] { obj7, "dopeVectorOffset ", _dopeVectorOffset, "\n" });
	}

	public byte[] GetBinaryBuffer()
	{
		return _imageData;
	}

	private static int RoundUpToMod2(int value)
	{
		return value + value % 2;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Disposeobjectsbeforelosingscope", Justification = "TODO")]
	public RxeCodeStreamReader(Stream stream)
	{
		long length = stream.Length;
		_imageData = new byte[length];
		stream.Read(_imageData, 0, (int)length);
		MemoryStream input = new MemoryStream(_imageData);
		BinaryReader b = new BinaryReader(input);
		ReadFileHeaderFields(b);
		Console.WriteLine("Heaader: {0}", _headerString);
	}

	private void ReadFileHeaderFields(BinaryReader b)
	{
		char[] value = b.ReadChars(16);
		_headerString = new string(value, 0, 13);
		_dsTocCount = b.ReadUInt16();
		_iniitalSize = b.ReadUInt16();
		_staticSize = b.ReadUInt16();
		_defaultDataSize = b.ReadUInt16();
		_dynamicDefaultOffset = b.ReadUInt16();
		_dynamicDefaultSize = b.ReadUInt16();
		_memoryMangerHead = b.ReadUInt16();
		_memoryManagerTail = b.ReadUInt16();
		_dopeVectorOffset = b.ReadUInt16();
		_clumpCount = b.ReadUInt16();
		_codeWordCount = b.ReadUInt16();
		_dataspaceTocOffest = (ushort)b.BaseStream.Position;
		ReadDataSpaceTOC(b);
		_dataspaceOffset = (ushort)b.BaseStream.Position;
		_dataSpace = new byte[_defaultDataSize];
		b.Read(_dataSpace, 0, _defaultDataSize);
		b.SkipToMod2();
		_clumpsOffset = (ushort)b.BaseStream.Position;
		ReadClumps(b);
		_codeOffset = (ushort)b.BaseStream.Position;
		if (_codeOffset + _codeWordCount * 2 == _imageData.Length)
		{
			Console.WriteLine("All OK");
		}
	}

	private void ReadClumps(BinaryReader b)
	{
		_clumps = new List<ClumpRecord>(_clumpCount);
		for (int i = 0; i < _clumpCount; i++)
		{
			_clumps.Add(new ClumpRecord(b));
		}
		foreach (ClumpRecord clump in _clumps)
		{
			clump.ReadDependentList(b);
		}
		b.SkipToMod2();
	}

	private void ReadDataSpaceTOC(BinaryReader b)
	{
		_dataspaceToc = new List<DataSpaceTocRecord>();
		ushort staticSize = _staticSize;
		ushort num = (ushort)(_defaultDataSize - staticSize);
		Console.WriteLine(" s {0}, d{1}", staticSize, num);
		for (int i = 0; i < _dsTocCount; i++)
		{
			_dataspaceToc.Add(new DataSpaceTocRecord(b, i));
		}
		_dataspaceToc.GetEnumerator();
		_dataspaceToc.AsEnumerable();
	}

	private void CheckDataSpaceDefaults()
	{
		int num = 0;
		int num2 = 1;
		bool flag = false;
		foreach (DataSpaceTocRecord item in DataspaceToc)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				if (item.Flags != 0)
				{
					continue;
				}
				int nxtType = (int)item.NxtType;
				if (nxtType == 1 || nxtType == 2)
				{
					num++;
					continue;
				}
				if (nxtType >= 5)
				{
					switch (nxtType)
					{
					case 7:
						break;
					case 5:
					case 6:
					case 9:
						num += 4;
						continue;
					default:
						continue;
					}
				}
				if (nxtType == 7)
				{
					num2++;
					flag = true;
				}
				num += 2;
			}
		}
		LogicException.Assert(num == _dynamicDefaultOffset, "Static Size Mismatch");
		LogicException.Assert(_defaultDataSize - num == _dynamicDefaultSize, "Dynamic Size Mismatch");
		_dynamicData = new byte[_dynamicDefaultSize];
		for (int i = num; i < _defaultDataSize; i++)
		{
			_dynamicData[i - num] = _dataSpace[i];
		}
		int num3 = _dynamicDefaultSize - num2 * 10;
		ushort[] array = new ushort[num2 * 5];
		int num4 = 0;
		for (int j = 0; j < num2 * 5; j++)
		{
			array[j] = BitConverter.ToUInt16(_dynamicData, num3 + num4);
			num4 += 2;
		}
		List<DopeVector> list = new List<DopeVector>();
		int num5 = 0;
		while (num5 < num2 * 5)
		{
			DopeVector dopeVector = new DopeVector();
			dopeVector.Offset = array[num5++];
			dopeVector.ElementSize = array[num5++];
			dopeVector.ElementCount = array[num5++];
			dopeVector.Unused = array[num5++];
			dopeVector.LinkIndex = array[num5++];
			list.Add(dopeVector);
		}
		_dopestOfVectors = list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void BuildDataDescriptions()
	{
	}
}
