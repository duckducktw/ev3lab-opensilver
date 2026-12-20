using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.Shell;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public partial class DocumentEditor : UserControl, INotifyPropertyChanged, ISignalPropertyChanged
{
	public static readonly DependencyProperty EditorsProperty = DependencyProperty.Register("Editors", typeof(ObservableCollection<ICommandProvider>), typeof(DocumentEditor), (PropertyMetadata)null);

	public static readonly DependencyProperty SelectedEditorIndexProperty = DependencyProperty.Register("SelectedEditorIndex", typeof(int), typeof(DocumentEditor), (PropertyMetadata)(object)new FrameworkPropertyMetadata(-1, FrameworkPropertyMetadataOptions.None, StaticSelectedEditorIndexChanged));

	private readonly StudioWindowEditSite _editSite;

	private StudioWindow _studioWindow;

	private DocumentEditorItem _activeItem;

	private Dictionary<Document, IEnumerable<Control>> _documentCommandBars;

	private bool _loaded;

	private bool _activated;



	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Infos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Infos", Justification = "TODO")]
	public ObservableCollection<IDocumentEditControlInfo> EditorInfos { get; private set; }

	public ObservableCollection<ICommandProvider> Editors
	{
		get
		{
			return ((DependencyObject)this).GetValue(EditorsProperty) as ObservableCollection<ICommandProvider>;
		}
		internal set
		{
			((DependencyObject)this).SetValue(EditorsProperty, (object)value);
		}
	}

	public int SelectedEditorIndex
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(SelectedEditorIndexProperty);
		}
		internal set
		{
			((DependencyObject)this).SetValue(SelectedEditorIndexProperty, (object)value);
		}
	}

	public Point DocumentMousePosition
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return DocumentEditSite.GetDocumentMousePosition((DependencyObject)(object)this);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			DocumentEditSite.SetDocumentMousePosition((DependencyObject)(object)this, value);
			OnPropertyChanged("DocumentMousePosition");
		}
	}

	internal DocumentEditorItem ActiveItem
	{
		get
		{
			return _activeItem;
		}
		set
		{
			if (_activeItem == value)
			{
				return;
			}
			_activeItem = value;
			foreach (ICommandProvider editor in Editors)
			{
				DocumentEditorItem documentEditorItem = (DocumentEditorItem)editor;
				documentEditorItem.IsActive = documentEditorItem == _activeItem;
				if (documentEditorItem == _activeItem)
				{
					SelectedEditorIndex = Editors.IndexOf(documentEditorItem);
				}
			}
			OnPropertyChanged("ActiveItem");
			ActiveDocumentEditControl = _activeItem.EditControl;
		}
	}

	public DocumentEditControl ActiveDocumentEditControl
	{
		get
		{
			if (ContentGrid == null)
			{
				return null;
			}
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)ContentGrid).Children).Count == 0)
			{
				return null;
			}
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)ContentGrid).Children).Count == 2)
			{
				return (DocumentEditControl)(object)((PresentationFrameworkCollection<UIElement>)(object)((Panel)ContentGrid).Children)[1];
			}
			return (DocumentEditControl)(object)((PresentationFrameworkCollection<UIElement>)(object)((Panel)ContentGrid).Children)[0];
		}
		private set
		{
			if (ActiveDocumentEditControl != null)
			{
				ActiveDocumentEditControl.Deactivate();
			}
			Control activeDocumentEditControl = (Control)(object)ActiveDocumentEditControl;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ContentGrid).Children).Add((UIElement)(object)value);
			if (activeDocumentEditControl == null)
			{
				return;
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ContentGrid).Children).Remove((UIElement)(object)activeDocumentEditControl);
			if (VisualTreeWalker.GetParent((DependencyObject)(object)this) != null)
			{
				if (value.Designer != null)
				{
					((Control)value.Designer).Focus();
				}
				if (ActiveDocumentEditControl != null)
				{
					ActiveDocumentEditControl.Activate();
				}
				else
				{
					_studioWindow.DocumentEditControlActivated(null);
				}
			}
			UpdateDocumentRibbon();
			NotifyPropertyChanged("ActiveDocumentEditControl");
		}
	}

	public Document Document => (Document)((DependencyObject)(object)this).GetInheritedValue(Document.DocumentProperty);

	public event PropertyChangedEventHandler PropertyChanged;

	private void PlatformInit()
	{
		(((FrameworkElement)(object)this).FindResource("RootReference") as BindingHelper).Value = this;
	}

	internal DocumentEditor(StudioWindow studioWindow)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		Editors = new ObservableCollection<ICommandProvider>();
		EditorInfos = new ObservableCollection<IDocumentEditControlInfo>();
		_studioWindow = studioWindow;
		_editSite = new StudioWindowEditSite(this, studioWindow);
		_documentCommandBars = new Dictionary<Document, IEnumerable<Control>>();
		DocumentEditSite.SetEditSite((DependencyObject)(object)this, _editSite);
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.NextDocumentEditor, OnNextEditor));
		// OpenSilver port: Silverlight (Key)63 is Key.F8 (Key.F with ModifierKeys.None throws NotSupportedException)
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(DocumentCommands.AutoFitZoom, new KeyGesture(Key.F8, ModifierKeys.None)));
		((FrameworkElement)this).Loaded += HandleLoaded;
		InitializeComponent();
		PlatformInit();
	}

	private void OnNextEditor(object sender, ExecutedRoutedEventArgs e)
	{
		EditNext(SelectedEditorIndex);
		((Control)_studioWindow.ActiveEditor).Focus();
	}

	internal void EditNext(int startIndex)
	{
		int num = NextPrincipalEditorIndex(startIndex);
		if (num != SelectedEditorIndex)
		{
			SelectEditor(Editors[num] as DocumentEditorItem);
		}
	}

	private int NextPrincipalEditorIndex(int startIndex)
	{
		bool flag = false;
		int num = 0;
		foreach (ICommandProvider editor in Editors)
		{
			if (num == startIndex)
			{
				flag = true;
			}
			else if (flag)
			{
				DocumentEditorItem documentEditorItem = editor as DocumentEditorItem;
				if (documentEditorItem.IsPrincipal)
				{
					return num;
				}
			}
			num++;
		}
		return FirstPrincipalEditorIndex();
	}

	private int FirstPrincipalEditorIndex()
	{
		int num = 0;
		foreach (ICommandProvider editor in Editors)
		{
			DocumentEditorItem documentEditorItem = editor as DocumentEditorItem;
			if (documentEditorItem.IsPrincipal)
			{
				return num;
			}
			num++;
		}
		return 0;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (!_loaded)
		{
			UpdateDocumentRibbon();
			_loaded = true;
		}
	}

	private static void StaticSelectedEditorIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DocumentEditor documentEditor = (DocumentEditor)(object)d;
		int? num = e.NewValue as int?;
		if (num.HasValue && num.Value >= 0 && documentEditor.ActiveItem != documentEditor.Editors[num.Value])
		{
			documentEditor.SelectEditor((DocumentEditorItem)documentEditor.Editors[num.Value]);
		}
	}

	public void Activate()
	{
		if (!_activated)
		{
			_activated = true;
		}
		if (ActiveDocumentEditControl != null)
		{
			ActiveDocumentEditControl.Activate();
		}
		else
		{
			_studioWindow.DocumentEditControlActivated(null);
		}
		IUserInterface exportedValue = _studioWindow.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		if (exportedValue is ShellInstance shellInstance && VisualTreeWalker.FindAncestorOfType<DocumentRootWindow>((DependencyObject)(object)this) != null)
		{
			shellInstance.ActiveDocumentEditor = ActiveDocumentEditControl;
		}
		if (Document.Envoy != null)
		{
			Document.Envoy.Project.DefaultTarget = Document.Envoy.Target;
		}
	}

	public void Deactivate()
	{
		if (_activated)
		{
			_activated = false;
			if (ActiveDocumentEditControl != null)
			{
				ActiveDocumentEditControl.Deactivate();
			}
		}
	}

	private void InitializeEditorResources(string modelDefinitionType)
	{
		foreach (Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> presentationProvider in ((DocumentManager)_studioWindow.DocumentManager).PresentationProviders)
		{
			if (presentationProvider.Metadata.ModelDefinitionType == modelDefinitionType)
			{
				ResourceDictionary resources = presentationProvider.Value.GetResources();
				if (resources != null && !((FrameworkElement)this).Resources.MergedDictionaries.Contains(resources))
				{
					((FrameworkElement)this).Resources.MergedDictionaries.Add(resources);
				}
			}
		}
	}

	internal void EditDocument(Document doc, Type editorType, bool usePrimaryEditor, bool hosted)
	{
		string documentTypeIdentifier = doc.Envoy.DocumentTypeIdentifier;
		InitializeEditorResources(documentTypeIdentifier);
		((DependencyObject)this).SetValue(Document.DocumentProperty, (object)doc);
		IEnumerable<IDocumentEditControlInfo> enumerable = Document.CreateDefaultEditControls();
		if (enumerable.Count() != 0)
		{
			Editors.Clear();
			EditorInfos.Clear();
			foreach (IDocumentEditControlInfo item2 in enumerable)
			{
				DocumentEditorItem item = new DocumentEditorItem(this, item2, isActive: false);
				Editors.Add(item);
				EditorInfos.Add(item2);
			}
			int num = Document.InitialEditorIndex;
			if ((object)editorType != null)
			{
				int num2 = 0;
				foreach (IDocumentEditControlInfo item3 in enumerable)
				{
					if ((object)item3.EditorType == editorType)
					{
						num = num2;
						break;
					}
					num2++;
				}
			}
			else if (!usePrimaryEditor)
			{
				num = NextPrincipalEditorIndex(num);
			}
			ActiveItem = Editors[num] as DocumentEditorItem;
			Document.SetDocument((DependencyObject)(object)ActiveItem.EditControl, Document);
		}
		OnPropertyChanged("Document");
		if (!hosted)
		{
			_studioWindow.UpdateActiveEditor(this, force: false);
		}
	}

	private void OnSelectEditor(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(ToggleButton)sender).DataContext is DocumentEditorItem item)
		{
			SelectEditor(item);
		}
	}

	public void SwitchToEditor(Type editorType)
	{
		foreach (DocumentEditorItem editor in Editors)
		{
			if ((object)editor.EditorInfo.EditorType == editorType)
			{
				SelectEditor(editor);
				break;
			}
		}
	}

	internal void SelectEditor(DocumentEditorItem item)
	{
		if (ActiveDocumentEditControl != item.EditControl)
		{
			ActiveItem = item;
		}
	}

	public static Document GetDocument(DependencyObject source)
	{
		return source.GetInheritedValue(Document.DocumentProperty) as Document;
	}

	public void NotifyPropertyChanged(string name)
	{
		OnPropertyChanged(name);
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	internal void UpdateDocumentRibbon()
	{
		_studioWindow.DocumentRibbonTab.ClearGroups();
		_studioWindow.HomeRibbonTab.ClearGroups();
		List<Control> list = new List<Control>();
		IEnumerable<Control> enumerable = null;
		if (!_documentCommandBars.ContainsKey(Document))
		{
			enumerable = Document.CreateRibbonContent();
			_documentCommandBars.Add(Document, enumerable);
		}
		else
		{
			enumerable = _documentCommandBars[Document];
		}
		if (enumerable != null)
		{
			list.AddRange(enumerable);
		}
		DocumentEditorItem documentEditorItem = Editors.Single((ICommandProvider t) => ((DocumentEditorItem)t).IsActive) as DocumentEditorItem;
		ICollection<Control> commandBars = documentEditorItem.CommandBars;
		if (commandBars != null)
		{
			_studioWindow.DocumentRibbonTab.SetName(documentEditorItem.RibbonTabName);
			commandBars.ForEach((Control control) =>
			{
				_studioWindow.DocumentRibbonTab.AddGroup((RibbonGroup)(object)control);
			});
		}
		if (_studioWindow.RibbonContentProviders != null)
		{
			foreach (Lazy<IPushRibbonContent> ribbonContentProvider in _studioWindow.RibbonContentProviders)
			{
				IEnumerable<Control> enumerable2 = ribbonContentProvider.Value.CreateRibbonContentForDocument(Document);
				if (enumerable2 != null)
				{
					list.AddRange(enumerable2);
				}
			}
		}
		if (list.Count > 0)
		{
			foreach (Control item in list)
			{
				if (RibbonPlacementProperties.GetForPrimaryTab((DependencyObject)(object)item))
				{
					_studioWindow.HomeRibbonTab.AddGroup((RibbonGroup)(object)item);
				}
				else
				{
					_studioWindow.DocumentRibbonTab.AddGroup((RibbonGroup)(object)item);
				}
			}
		}
		_studioWindow.ShowDocumentRibbonTab(!_studioWindow.DocumentRibbonTab.IsEmpty());
		if (_studioWindow.HomeRibbonTab.IsEmpty())
		{
			_studioWindow.HomeRibbonTab.AddGroup(new StandardEditRibbonBar());
		}
		if (_studioWindow.Ribbon.Tabs.Count > 0)
		{
			((Control)(RibbonTab)_studioWindow.Ribbon.Tabs[0]).Focus();
		}
	}

	internal void Close()
	{
		List<DocumentEditControl> list = new List<DocumentEditControl>();
		foreach (DocumentEditorItem item in Editors.OfType<DocumentEditorItem>())
		{
			if (item.EditControlCreated)
			{
				list.Add(item.EditControl);
			}
			item.Dispose();
		}
		Document.EditorsClosed(list);
		((UIElement)(object)this).GetCommandBindings().Clear();
	}

	[DebuggerNonUserCode]
	static DocumentEditor()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
	}
}
