using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Resources;

namespace NationalInstruments.SourceModel.Shell;

public abstract class Document : INotifyPropertyChanged
{
	public static readonly DependencyProperty DocumentProperty = DependencyProperty.RegisterAttached("Document", typeof(Document), typeof(Document), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Stack<ActiveAsyncTransaction> _asyncTransactions = new Stack<ActiveAsyncTransaction>();

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	protected CommandBindingCollection CommandBindings { get; private set; }

	protected InputBindingCollection InputBindings { get; private set; }

	protected CommandBindingCollection ProjectCommandBindings { get; private set; }

	public virtual string DocumentName
	{
		get
		{
			string text = Envoy.Name.ToString();
			if (string.IsNullOrEmpty(text))
			{
				text = FileStorageManager.UntitledDocument;
			}
			return text;
		}
	}

	public ObservableCollection<DocumentEditControl> Editors { get; private set; }

	public Envoy Envoy { get; private set; }

	public ImageSource LargeDocumentIcon => Host.CompositionContainer.GetExportedValue<IDocumentManager>().GetIconForDocument(this, DocumentTypeIconKind.largeIcon);

	public ImageSource SmallDocumentIcon => Host.CompositionContainer.GetExportedValue<IDocumentManager>().GetIconForDocument(this, DocumentTypeIconKind.smallIcon);

	public virtual string WorkingFolder
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual int InitialEditorIndex => 0;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void OnDownload(object sender, ExecutedRoutedEventArgs e)
	{
	}

	public static Document GetDocument(DependencyObject source)
	{
		return source.GetPseudoInheritedValue(DocumentProperty) as Document;
	}

	public static void SetDocument(DependencyObject source, Document document)
	{
		source.SetValue(DocumentProperty, (object)document);
	}

	protected Document()
	{
		CommandBindings = new CommandBindingCollection();
		InputBindings = new InputBindingCollection();
		CommandBindings.Add(new CommandBinding(DocumentCommands.NewTab, OnNewTab));
		CommandBindings.Add(new CommandBinding(DocumentCommands.Download, OnDownload));
		ProjectCommandBindings = new CommandBindingCollection();
		ProjectCommandBindings.Add(new CommandBinding(DocumentCommands.OpenDocument, OnEditDocument));
		ProjectCommandBindings.Add(new CommandBinding(DocumentCommands.DeleteDocument, OnDeleteDocument));
		ProjectCommandBindings.Add(new CommandBinding(DocumentCommands.RemoveFromProject, OnRemoveFromProject));
		Editors = new ObservableCollection<DocumentEditControl>();
	}

	public virtual IEnumerable<Control> CreateRibbonContent()
	{
		return null;
	}

	public virtual IEnumerable<Control> CreateProjectRibbonContent()
	{
		return null;
	}

	public virtual DocumentCloseEditorState CanCloseEditors(IEnumerable<DocumentEditControl> editors, SaveComplete canCloseComplete)
	{
		return DocumentCloseEditorState.CloseImmediately;
	}

	public void Close(bool promptToSave)
	{
		DocumentManager.CloseDocument(this, promptToSave, null);
	}

	public void EditorsClosed(IEnumerable<DocumentEditControl> editors)
	{
		foreach (DocumentEditControl editor in editors)
		{
			Editors.Remove(editor);
			editor.Dispose();
		}
		if (Editors.Count == 0)
		{
			DocumentManager.CloseDocument(this, promptToSave: false, null);
		}
	}

	public virtual void FinalizeClose()
	{
		if (Editors.Count > 0)
		{
			throw new InvalidOperationException("Can't close with existing editors");
		}
		Envoy.PropertyChanged -= OnProjectItemPropertyChanged;
	}

	public virtual void InitializeToEnvoy(Envoy item)
	{
		Envoy = item;
		item.PropertyChanged += OnProjectItemPropertyChanged;
	}

	protected virtual void OnProjectItemPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name" || e.PropertyName == "IsDirty")
		{
			NotifyPropertyChanged("DocumentName");
			NotifyPropertyChanged("DirtyDocumentName");
		}
	}

	public void ConnectCommands(UIElement root)
	{
		CommandHelpers.ConnectToUIElement(root, CommandBindings, InputBindings);
	}

	public void DisconnectCommands(UIElement root)
	{
		CommandHelpers.DisconnectFromUIElement(root, CommandBindings, InputBindings);
	}

	public void ConnectInputBindings(UIElement root)
	{
		CommandHelpers.ConnectToUIElement(root, null, InputBindings);
	}

	public void DisconnectInputBindings(UIElement root)
	{
		CommandHelpers.DisconnectFromUIElement(root, null, InputBindings);
	}

	public void ConnectProjectCommands(UIElement root)
	{
		CommandHelpers.ConnectToUIElement(root, ProjectCommandBindings, InputBindings);
	}

	public void DisconnectProjectCommands(UIElement root)
	{
		CommandHelpers.DisconnectFromUIElement(root, ProjectCommandBindings, InputBindings);
	}

	public virtual IEnumerable<IDocumentEditControlInfo> CreateDefaultEditControls()
	{
		List<IDocumentEditControlInfo> list = new List<IDocumentEditControlInfo>();
		list.Add(CreatePrimaryEditControl());
		return list;
	}

	public abstract IDocumentEditControlInfo CreatePrimaryEditControl();

	public virtual void Delete(bool prompt, Dispatcher dispatcher, SaveComplete deleteComplete)
	{
		Envoy.Delete();
	}

	public void NewTab()
	{
		DocumentManager.EditDocument(this, activateExisting: false);
	}

	private void OnNewTab(object sender, ExecutedRoutedEventArgs e)
	{
		NewTab();
	}

	private void OnEditDocument(object sender, ExecutedRoutedEventArgs e)
	{
		DocumentManager.EditDocument(this, activateExisting: true);
	}

	private void OnDeleteDocument(object sender, ExecutedRoutedEventArgs e)
	{
		Delete(prompt: true, null, null);
	}

	private void OnRemoveFromProject(object sender, ExecutedRoutedEventArgs e)
	{
		DocumentManager.CloseDocument(this, promptToSave: true, (bool success) =>
		{
			if (success)
			{
				Envoy.RemoveFromProject();
			}
		});
	}

	protected void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
