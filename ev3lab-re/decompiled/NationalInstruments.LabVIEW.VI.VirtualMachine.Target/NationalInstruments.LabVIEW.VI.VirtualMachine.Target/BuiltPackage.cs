using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class BuiltPackage : IBuiltPackage
{
	private BuiltPackageIdentity _identity;

	private byte[] _packageContents;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> FileNames { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<byte[]> FileBuffers { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public string TopViName { get; private set; }

	public string RootPath { get; set; }

	public Dictionary<string, SymbolInfo> SymbolOffsets { get; private set; }

	public IBuiltPackageIdentity BuiltPackageIdentity => _identity;

	public BuiltPackage(byte[] contents, string executableName, string topLevelVIName, Dictionary<string, SymbolInfo> offsetMap)
	{
		FileNames = new List<string>();
		FileBuffers = new List<byte[]>();
		_packageContents = contents;
		_identity = new BuiltPackageIdentity(executableName);
		TopViName = topLevelVIName;
		SymbolOffsets = offsetMap;
	}

	public void AddFile(string name, byte[] contents)
	{
		FileNames.Add(name);
		FileBuffers.Add(contents);
	}

	public byte[] GetBinary()
	{
		return _packageContents;
	}

	public IEnumerable<IBuiltPackageIdentity> GetDependencies()
	{
		return null;
	}
}
