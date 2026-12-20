using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.X3.ClientInterfaces;

public interface IFileSystemClient
{
	Uri GetUriForFileRead(string path);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Webserver", Justification = "TODO")]
	Uri GetUriForWebserver(string path);

	Stream OpenRead(string path);

	void PromptForStorageName(X3PromptForStorageNameOptions options, X3PromptForStorageNameComplete promptComplete);

	string ComputeInitialDirectory(string initialInitialDirectory);

	string ComputeInitialDirectoryOrGuaranteedFallback(string initialInitialDirectory);

	bool FileExists(string path);

	bool FileExistsCached(string path);

	string AbsolutizePath(string path);
}
