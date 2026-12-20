using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public interface IDocumentManager : INotifyPropertyChanged
{
	ObservableCollection<Document> OpenDocuments { get; }

	Project ActiveProject { get; }

	SourceFile ActiveProjectFile { get; }

	string OpenDocumentFilter { get; }

	IEnumerable<RoutedCommand> OpenProjectCommands { get; }

	void OpenProject(bool promptToCloseExisting, IStorageType storageType, string projectStorageName, Action<bool, Exception> openComplete);

	void CloseProject(bool promptToSave, Action<bool> closeComplete);

	void NewProject(bool promptToCloseExisting, IStorageType storageType, Action<bool> createComplete);

	bool ImportProjectFromZip(Stream zipStream);

	bool TryImportFile(string name, Stream stream, Envoy parent, bool openEditor);

	Document BindDocument(SourceFile sourceFile);

	Document BindDocument(Envoy envoy);

	Document GetAlreadyBoundDocument(Envoy envoy);

	void RemoveFromProject(Envoy envoy);

	bool IsOpen(Document document);

	void CloseDocument(Document document, bool promptToSave, Action<bool> closeComplete);

	void CloseAll(bool promptToSave, Action<bool> closeComplete);

	void PromptToSaveOnClose(Document document, bool prompt, SaveComplete saveComplete);

	void SaveDocument(Document document, string storagePath, SaveComplete saveComplete);

	void SaveAll(Action<bool> saveComplete);

	void SaveProject(SaveComplete saveComplete);

	void EditDocument(Document document, bool activateExisting);

	IHostedDocumentEditor CreateHostedEditor(Document document);

	void EditDocument(Document document, Type initialEditorType, bool activateExisting);

	Document CreateNewDocument(string documentType, Envoy parent);

	Document CreateNewDocument(string documentType, Envoy parent, bool persistent);

	Document GetDocumentByName(string documentName);

	void DeleteSourceFileReference(SourceFileReference document, bool prompt, SaveComplete deleteComplete);

	void ExportProjectToZipStream(Stream resultStream, Action<bool> exportComplete);

	ImageSource GetIconForSourceFileReference(SourceFileReference document, DocumentTypeIconKind kind);

	ImageSource GetIconForDocument(Document document, DocumentTypeIconKind kind);

	ImageSource GetIconForDocumentType(string modelDefinitionType, DocumentTypeIconKind kind);

	IDocumentTypeInfo GetDocumentTypeInfo(string modelDefinitionType);

	IDocumentTypeInfo GetDocumentTypeInfo(Envoy envoy);

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	string GetDocumentTypeFilenameFilter(string modelDefinitionType, string overridingModelDefinitionType);

	ICommand GetCreateNewCommand(string modelDefinitionType);
}
