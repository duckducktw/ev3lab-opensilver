using System;
using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base;

[PartMetadata("ForRootCatalog", null)]
[Export]
public class VersionProvider : IPartImportsSatisfiedNotification
{
	[Import]
	public IClient Client { get; set; }

	public Version Version { get; set; }

	public Guid EducationGuid { get; set; }

	public Guid RetailGuid { get; set; }

	public Guid FWEducationGuid { get; set; }

	public Guid FWRetailGuid { get; set; }

	public void OnImportsSatisfied()
	{
		string path = Client.AbsolutizePath(Pseudopaths.VersionFilePath);
		using FileStream s = File.OpenRead(path);
		ConfigTokensUtility.GetPropertiesFromStream(this, s);
	}
}
