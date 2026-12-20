using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Shell;

public abstract class SourceFileDocument : Document, IPersistableDocument
{
	private ITransactionManager _transactionManager;

	public SourceFileReference SourceFileReference => (SourceFileReference)Envoy;

	public SourceFile SourceFile
	{
		get
		{
			if (SourceFileReference.ReferencedFileLoaded)
			{
				return SourceFileReference.ReferencedFile;
			}
			return null;
		}
	}

	public virtual string DirtyDocumentName
	{
		get
		{
			string text = DocumentName;
			if (SourceFile != null && SourceFile.TransactionManager.IsDirty)
			{
				text += " *";
			}
			return text;
		}
	}

	public string FileName => SourceFileReference.StoragePath;

	public virtual DocumentEditControl ActiveEditControl
	{
		get
		{
			try
			{
				DocumentEditControl activeDocumentEditor = Host.CompositionContainer.GetExportedValue<IUserInterface>().ActiveDocumentEditor;
				if (activeDocumentEditor == null)
				{
					return null;
				}
				if (Editors.Contains(activeDocumentEditor))
				{
					return activeDocumentEditor;
				}
			}
			catch (ObjectDisposedException)
			{
			}
			return null;
		}
	}

	public bool CanWriteToStorage
	{
		get
		{
			bool result = false;
			if (SourceFile != null && SourceFile.TransactionManager != null)
			{
				result = !SourceFile.TransactionManager.IsTransactionStarted;
			}
			return result;
		}
	}

	IReferencedFileProjectItem IPersistableDocument.Envoy => SourceFileReference;

	public string StoragePath
	{
		get
		{
			return SourceFileReference.FullStoragePath;
		}
		set
		{
			SourceFileReference.FullStoragePath = value;
		}
	}

	public bool IsDirty => SourceFile.TransactionManager.IsDirty;

	public bool NewlyImported => SourceFileReference.NewlyImported;

	public bool Persistent => SourceFileReference.Persistent;

	protected SourceFileDocument()
	{
		if (!OperatingSystem.IsBrowser())
		{
			CommandBindings.Add(new CommandBinding(System.Windows.Input.ApplicationCommands.Save, OnSave, CanSave));
			CommandBindings.Add(new CommandBinding(System.Windows.Input.ApplicationCommands.SaveAs, OnSaveAs, CanSaveAs));
		}
		CommandBindings.Add(new CommandBinding(DocumentCommands.SaveDocument, OnSave, CanSave));
		CommandBindings.Add(new CommandBinding(DocumentCommands.SaveAs, OnSaveAs, CanSaveAs));
		CommandBindings.Add(new CommandBinding(DocumentCommands.ExportDocument, OnExportDocument));
		CommandBindings.Add(new CommandBinding(DocumentCommands.Undo, OnUndo, CanUndo));
		CommandBindings.Add(new CommandBinding(DocumentCommands.Redo, OnRedo, CanRedo));
		ProjectCommandBindings.Add(new CommandBinding(DocumentCommands.ExportDocument, OnExportDocument));
		ProjectCommandBindings.Add(new CommandBinding(DocumentCommands.SaveDocument, OnSave, CanSave));
		InputBindings.Add(new InputBinding(DocumentCommands.Undo, new KeyGesture(Key.Z, ModifierKeys.Control)));
		InputBindings.Add(new InputBinding(DocumentCommands.Redo, new KeyGesture(Key.Z, ModifierKeys.Control | ModifierKeys.Shift)));
		InputBindings.Add(new InputBinding(DocumentCommands.Redo, new KeyGesture(Key.Y, ModifierKeys.Control)));
		if (!OperatingSystem.IsBrowser())
		{
			InputBindings.Add(new InputBinding(DocumentCommands.SaveDocument, new KeyGesture(Key.S, ModifierKeys.Control)));
			InputBindings.Add(new InputBinding(DocumentCommands.SaveAs, new KeyGesture(Key.S, ModifierKeys.Control | ModifierKeys.Shift)));
			InputBindings.Add(new InputBinding(DocumentCommands.SaveDocument, new KeyGesture(Key.S, ModifierKeys.Windows)));
		}
		InputBindings.Add(new InputBinding(DocumentCommands.Undo, new KeyGesture(Key.Z, ModifierKeys.Windows)));
		InputBindings.Add(new InputBinding(DocumentCommands.Redo, new KeyGesture(Key.Z, ModifierKeys.Shift | ModifierKeys.Windows)));
		InputBindings.Add(new InputBinding(DocumentCommands.Redo, new KeyGesture(Key.Y, ModifierKeys.Windows)));
	}

	public override void InitializeToEnvoy(Envoy item)
	{
		base.InitializeToEnvoy(item);
		if (SourceFileReference.ReferencedFile.TransactionManager is INotifyPropertyChanged notifyPropertyChanged)
		{
			notifyPropertyChanged.PropertyChanged += OnSourceFilePropertyChanged;
		}
		_transactionManager = SourceFileReference.ReferencedFile.TransactionManager;
	}

	protected override void OnProjectItemPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		base.OnProjectItemPropertyChanged(sender, e);
		if (e.PropertyName == "Name" || e.PropertyName == "IsDirty")
		{
			NotifyPropertyChanged("DirtyDocumentName");
		}
	}

	private void OnSourceFilePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsDirty")
		{
			NotifyPropertyChanged("DocumentName");
			NotifyPropertyChanged("DirtyDocumentName");
		}
	}

	public override DocumentCloseEditorState CanCloseEditors(IEnumerable<DocumentEditControl> editors, SaveComplete canCloseComplete)
	{
		List<Control> list = new List<Control>();
		foreach (DocumentEditControl editor in Editors)
		{
			list.Add((Control)(object)editor);
		}
		foreach (DocumentEditControl editor2 in editors)
		{
			list.Remove((Control)(object)editor2);
		}
		if (list.Count == 0 && ((!string.IsNullOrEmpty(SourceFileReference.StoragePath) && IsDirty) || (SourceFile != null && SourceFile.TransactionManager.HasUndoableTransactions)))
		{
			return DocumentCloseEditorState.PromptUser;
		}
		return DocumentCloseEditorState.CloseImmediately;
	}

	public override void FinalizeClose()
	{
		base.FinalizeClose();
		SourceFileReference.CloseReferencedFileIfSaved();
		if (_transactionManager is INotifyPropertyChanged notifyPropertyChanged)
		{
			notifyPropertyChanged.PropertyChanged -= OnSourceFilePropertyChanged;
		}
	}

	public override void Delete(bool prompt, Dispatcher dispatcher, SaveComplete deleteComplete)
	{
		SourceFileReference.Delete(null, prompt, deleteComplete);
	}

	public void Undo()
	{
		if (SourceFile.TransactionManager.IsTransactionStarted)
		{
			_transactionManager.CancelAsyncTransactions();
		}
		else
		{
			_transactionManager.RollbackLastCommittedUserTransaction();
		}
	}

	public void Redo()
	{
		_transactionManager.RecommitLastRolledBackTransaction();
	}

	private void CanUndo(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		DocumentEditControl activeEditControl = ActiveEditControl;
		if (activeEditControl != null && !activeEditControl.ProhibitUndoRedo)
		{
			DesignerEditControl designer = activeEditControl.Designer;
			if ((activeEditControl == null || designer == null || !designer.IsReadOnly) && SourceFile != null && SourceFile.TransactionManager != null)
			{
				e.CanExecute = SourceFile.TransactionManager.HasUndoableTransactions || SourceFile.TransactionManager.IsTransactionStarted;
			}
		}
	}

	private void OnUndo(object sender, ExecutedRoutedEventArgs e)
	{
		Undo();
	}

	private void CanRedo(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		DocumentEditControl activeEditControl = ActiveEditControl;
		if (activeEditControl != null && !activeEditControl.ProhibitUndoRedo)
		{
			DesignerEditControl designer = activeEditControl.Designer;
			if ((activeEditControl == null || designer == null || !designer.IsReadOnly) && SourceFile != null && SourceFile.TransactionManager != null && !SourceFile.TransactionManager.IsTransactionStarted)
			{
				e.CanExecute = SourceFile.TransactionManager.HasRedoableTransactions && !SourceFile.TransactionManager.IsTransactionStarted;
			}
		}
	}

	private void OnRedo(object sender, ExecutedRoutedEventArgs e)
	{
		Redo();
	}

	private void CanSaveAs(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (SourceFile != null && SourceFile.TransactionManager != null)
		{
			e.CanExecute = !SourceFile.TransactionManager.IsTransactionStarted;
		}
	}

	private void OnSaveAs(object sender, ExecutedRoutedEventArgs e)
	{
		DocumentManager.SaveDocument(this, string.Empty, null);
	}

	private void CanSave(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanWriteToStorage;
	}

	private void OnSave(object sender, ExecutedRoutedEventArgs e)
	{
		DocumentManager.SaveDocument(this, null, null);
	}

	private void OnExportDocument(object sender, ExecutedRoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		SaveFileDialog val = new SaveFileDialog();
		val.Filter = DocumentManager.OpenDocumentFilter;
		string documentTypeFilenameFilter = DocumentManager.GetDocumentTypeFilenameFilter(SourceFileReference.ReferencedFile.MainDefinition.DocumentTypeIdentifier, SourceFileReference.ReferencedFile.MainDefinition.OverridingModelDefinitionType);
		if (!string.IsNullOrEmpty(documentTypeFilenameFilter))
		{
			List<string> list = new List<string>(val.Filter.Split(new char[1] { '|' }));
			int num = list.IndexOf(documentTypeFilenameFilter.Split(new char[1] { '|' })[1]);
			if (num >= 0)
			{
				val.FilterIndex = num / 2 + 1;
			}
		}
		if (val.ShowDialog().Value)
		{
			byte[] array = SourceFileReference.ReferencedFile.Save();
			using Stream stream = val.OpenFile();
			stream.Write(array, 0, array.Length);
			stream.Flush();
		}
	}

	public virtual void WriteToStorage(Dispatcher dispatcher, SaveComplete saveComplete)
	{
		SourceFileReference.WriteToStorage(dispatcher, saveComplete);
	}
}
