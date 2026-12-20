using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.PBrick;

public class PBrickCodeStreamReader
{
	private byte[] _imageData;

	private string _versionInfoStr;

	private short _versionInfoNum;

	private short _numberOfObjects;

	private int _globalBytes;

	private List<PBrickObject> _objectHeaders;

	private List<string> _instructionsAsStrings;

	private List<int> _subCallOffsets;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Str", Justification = "TODO")]
	public string VersionInfoStr => _versionInfoStr;

	public short NumberOfObjects => _numberOfObjects;

	public int GlobalBytes => _globalBytes;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<PBrickObject> ObjectHeaders => _objectHeaders;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> InstructionsAsStrings => _instructionsAsStrings;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Img", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public string GetImgHead()
	{
		string empty = string.Empty;
		object obj = empty;
		empty = string.Concat(new object[5] { obj, "Version ", _versionInfoStr, _versionInfoNum, "\n" });
		object obj2 = empty;
		empty = string.Concat(new object[4] { obj2, "# Objects ", _numberOfObjects, "\n" });
		object obj3 = empty;
		return string.Concat(new object[4] { obj3, "Global bytes ", _globalBytes, "\n" });
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "TODO")]
	public PBrickCodeStreamReader(Stream stream)
	{
		long length = stream.Length;
		_imageData = new byte[length];
		_objectHeaders = new List<PBrickObject>();
		_instructionsAsStrings = new List<string>();
		_subCallOffsets = new List<int>();
		stream.Read(_imageData, 0, (int)length);
		MemoryStream input = new MemoryStream(_imageData);
		BinaryReader reader = new BinaryReader(input);
		ReadImgHeader(reader);
		ReadObjectHeaders(reader);
		ReadStuff(reader);
	}

	private void ReadImgHeader(BinaryReader reader)
	{
		_versionInfoStr = new string(reader.ReadChars(4), 0, 4);
		reader.ReadInt32();
		_versionInfoNum = reader.ReadInt16();
		_numberOfObjects = reader.ReadInt16();
		_globalBytes = reader.ReadInt32();
	}

	private void ReadObjectHeaders(BinaryReader reader)
	{
		for (int i = 0; i < _numberOfObjects; i++)
		{
			PBrickObject pBrickObject = new PBrickObject();
			pBrickObject.OffsetToInstructions = reader.ReadInt32();
			pBrickObject.OwnerObjectID = reader.ReadInt16();
			pBrickObject.TriggerCount = reader.ReadByte();
			pBrickObject.NumParameters = reader.ReadByte();
			pBrickObject.LocalBytes = reader.ReadInt32();
			_objectHeaders.Add(pBrickObject);
			if (pBrickObject.OwnerObjectID == 0 && pBrickObject.TriggerCount == 1)
			{
				_subCallOffsets.Add(pBrickObject.OffsetToInstructions);
			}
		}
	}

	private void FormatInstructions(Instruction instruction)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		stringBuilder.AppendFormat("{0,-4}:{1,-12}  ", new object[2]
		{
			instruction.Address,
			instruction.OpCode.ToString()
		});
		bool flag = true;
		foreach (PolyArgument parameter in instruction.Parameters)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.AppendFormat(parameter.ToString(), new object[0]);
		}
		_instructionsAsStrings.Add(stringBuilder.ToString());
	}

	[SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes", Justification = "TODO")]
	private void ReadStuff(BinaryReader reader)
	{
		if (reader.BaseStream.Position != _objectHeaders[0].OffsetToInstructions)
		{
			throw new IOException("PBrick byte code not doing what we expected to do exception");
		}
		while (reader.BaseStream.Position < reader.BaseStream.Length)
		{
			if (_subCallOffsets.Contains((int)reader.BaseStream.Position))
			{
				int count = reader.ReadByte();
				reader.ReadBytes(count);
			}
			Instruction instruction = reader.ReadPBrickInstruction();
			FormatInstructions(instruction);
		}
	}
}
