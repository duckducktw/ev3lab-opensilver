using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Threading;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

public interface IStorageManager : INotifyPropertyChanged
{
	IStorageType StorageType { get; }

	Project Project { get; }

	bool SynchronousIO { get; set; }

	bool SupportsFileBrowsing { get; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	string SingleFileZipFilename { get; }

	bool HasActiveReadOperations { get; }

	int OpenReadStreamQueueCount { get; }

	void Initialize(Project project);

	StoragePathValidationResult ValidateStoragePath(string storagePath);

	void InitializeStorage(Dispatcher dispatcher, Action<Exception> initializeComplete);

	string CreateRelativeStoragePath(string fullStoragePath);

	string ResolveLocation(string fullStoragePath, string relativePath);

	string MakeFullStoragePath(string storagePath);

	void PromptForStorageName(PromptForStorageNameOptions options, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete);

	void OpenReadStream(string name, Dispatcher dispatcher, OpenStreamComplete openComplete);

	void BeginBatchSave();

	void EndBatchSave(Dispatcher dispatcher, SaveComplete commitComplete);

	Stream BeginSave(Element forWho, string name);

	void EndSave(Stream saveStream, Dispatcher dispatcher, SaveComplete saveComplete, SaveComplete commitComplete);

	void DeleteProjectItem(Envoy item, Dispatcher dispatcher, SaveComplete deleteComplete);

	void ProjectItemRenamed(string oldFullStoragePath, Dispatcher dispatcher, SaveComplete renameComplete);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Error", Justification = "TODO")]
	void HandleError(string caption, Exception error);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "i", Justification = "TODO")]
	bool CanSeeLocation(IStorageManager iStorageManager, string storagePath);

	string GetDirectory(string path);

	string GetFileName(string storagePath);

	bool FileExists(string fileName, string relativePathRoot);
}
