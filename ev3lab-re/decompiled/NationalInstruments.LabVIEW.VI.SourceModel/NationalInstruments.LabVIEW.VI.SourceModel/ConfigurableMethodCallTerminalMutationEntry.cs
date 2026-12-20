using System;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableMethodCallTerminalMutationEntry
{
	public string VIFileName { get; private set; }

	public bool MutateAllVIs { get; private set; }

	public string OldTerminalName { get; private set; }

	public string NewTerminalName { get; private set; }

	public string NewVIFileName { get; private set; }

	public Version VersionMutationOccurred { get; private set; }

	public IDataType NewTerminalDataType { get; private set; }

	public ConfigurableMethodCallTerminalMutationEntry(string viFileName, bool mutateAllVIs, string oldTerminalName, string newTerminalName, string newVIFileName, Version versionMutationOccurred, IDataType newTerminalDataType)
	{
		if ((string.IsNullOrEmpty(viFileName) && !mutateAllVIs) || string.IsNullOrEmpty(oldTerminalName) || string.IsNullOrEmpty(newTerminalName) || versionMutationOccurred == null)
		{
			throw new ArgumentException("invalid");
		}
		VIFileName = viFileName;
		MutateAllVIs = mutateAllVIs;
		OldTerminalName = oldTerminalName;
		NewTerminalName = newTerminalName;
		VersionMutationOccurred = versionMutationOccurred;
		NewTerminalDataType = newTerminalDataType;
		NewVIFileName = newVIFileName;
	}
}
