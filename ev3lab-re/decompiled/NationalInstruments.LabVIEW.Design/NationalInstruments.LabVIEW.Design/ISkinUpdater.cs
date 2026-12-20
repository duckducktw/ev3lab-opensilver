using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Design;

public interface ISkinUpdater
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	void AddRequiredSkin(Type t);

	void UpdateSkins(string controlSkin);

	bool HasSkins(string controlSkin, bool forSilverlight);

	IEnumerable<string> GetSkins(string controlSkin, bool forSilverlight);
}
