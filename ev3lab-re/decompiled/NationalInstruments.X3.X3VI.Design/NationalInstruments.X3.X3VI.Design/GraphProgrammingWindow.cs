using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design;

public partial class GraphProgrammingWindow : UserControl, IWeakEventListener
{
	private PaletteEquivalent _paletteEquivalent;

	private Border _topTabBorder;

	private Border _middleTabBorder;

	private Border _bottomTabBorder;

	private Rectangle _topTabWhiteRect;

	private Rectangle _topTabBlueRect;

	private Rectangle _middleTabWhiteRect;

	private Rectangle _bottomTabWhiteRect;

	private DocumentRootHostedWindow _editor;

	private bool _currentlySetting;

	private bool _nameQueued;

	private string _lastQueuedName;

	private object _lockObject = new object();










	public PaletteEquivalent PaletteEquivalent
	{
		get
		{
			return _paletteEquivalent;
		}
		set
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			if (_paletteEquivalent != null)
			{
				_paletteEquivalent.GraphProgrammingTabControl.SelectionChanged -= GraphProgrammingTabControl_SelectionChanged;
			}
			_paletteEquivalent = value;
			if (_paletteEquivalent != null)
			{
				_paletteEquivalent.GraphProgrammingTabControl.SelectionChanged += GraphProgrammingTabControl_SelectionChanged;
			}
			UpdateTabVisual(_paletteEquivalent.GraphProgrammingTabControl.SelectedIndex);
		}
	}

	public DesignerEditControl Designer
	{
		get
		{
			if (X3VIDiagramControl != null)
			{
				return X3VIDiagramControl.Designer;
			}
			return null;
		}
	}

	private X3VIDiagramControl X3VIDiagramControl
	{
		get
		{
			if (_editor != null && _editor != null && _editor.DocumentEditor != null)
			{
				return _editor.DocumentEditor.ActiveDocumentEditControl as X3VIDiagramControl;
			}
			return null;
		}
	}

	private X3DataflowDiagramCanvas X3DataflowDiagramCanvas
	{
		get
		{
			if (X3VIDiagramControl != null)
			{
				return X3VIDiagramControl.Diagram as X3DataflowDiagramCanvas;
			}
			return null;
		}
	}

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public StudioWindowModel StudioWindowModel { get; set; }

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public event EventHandler ExpandCanvasEvent;

	public event EventHandler<ResizeGraphProgrammingEventArgs> ResizeGraphProgrammingEvent;

	private void GraphProgrammingTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		UpdateTabVisual(_paletteEquivalent.GraphProgrammingTabControl.SelectedIndex);
	}

	private void UpdateTabVisual(int index)
	{
		((UIElement)_topTabBorder).Visibility = (Visibility)1;
		((UIElement)_topTabWhiteRect).Visibility = (Visibility)1;
		((UIElement)_topTabBlueRect).Visibility = (Visibility)1;
		((UIElement)TopTabWhiteRectExpanded).Visibility = (Visibility)1;
		((UIElement)_middleTabBorder).Visibility = (Visibility)1;
		((UIElement)_middleTabWhiteRect).Visibility = (Visibility)1;
		((UIElement)MiddleTabWhiteRectExpanded).Visibility = (Visibility)1;
		((UIElement)_bottomTabBorder).Visibility = (Visibility)1;
		((UIElement)_bottomTabWhiteRect).Visibility = (Visibility)1;
		((UIElement)BottomTabWhiteRectExpanded).Visibility = (Visibility)1;
		switch (index)
		{
		case 1:
			((UIElement)_middleTabBorder).Visibility = (Visibility)0;
			((UIElement)_middleTabWhiteRect).Visibility = (Visibility)0;
			((UIElement)MiddleTabWhiteRectExpanded).Visibility = (Visibility)0;
			break;
		case 2:
			((UIElement)_bottomTabBorder).Visibility = (Visibility)0;
			((UIElement)_bottomTabWhiteRect).Visibility = (Visibility)0;
			((UIElement)BottomTabWhiteRectExpanded).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)_topTabBorder).Visibility = (Visibility)0;
			((UIElement)_topTabWhiteRect).Visibility = (Visibility)0;
			((UIElement)_topTabBlueRect).Visibility = (Visibility)0;
			((UIElement)TopTabWhiteRectExpanded).Visibility = (Visibility)0;
			break;
		}
	}

	private void SetExpandedRectanglesFill(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		((Shape)TopTabWhiteRectExpanded).Fill = (Brush)new SolidColorBrush(color);
		((Shape)MiddleTabWhiteRectExpanded).Fill = (Brush)new SolidColorBrush(color);
		((Shape)BottomTabWhiteRectExpanded).Fill = (Brush)new SolidColorBrush(color);
	}

	public GraphProgrammingWindow()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)DisableRect).Visibility = (Visibility)0;
		((FrameworkElement)this).Loaded += GraphProgrammingWindow_Loaded;
		IEnumerable<Border> source = VisualTreeWalker.FindVisualChildren<Border>((DependencyObject)(object)ExpandCanvasButton);
		_topTabBorder = source.Where((Border a) => ((FrameworkElement)a).Name == "TopTabBorder").Single();
		_middleTabBorder = source.Where((Border a) => ((FrameworkElement)a).Name == "MiddleTabBorder").Single();
		_bottomTabBorder = source.Where((Border a) => ((FrameworkElement)a).Name == "BottomTabBorder").Single();
		IEnumerable<Rectangle> source2 = VisualTreeWalker.FindVisualChildren<Rectangle>((DependencyObject)(object)ExpandCanvasButton);
		_topTabWhiteRect = source2.Where((Rectangle a) => ((FrameworkElement)a).Name == "TopTabWhiteRect").Single();
		_topTabBlueRect = source2.Where((Rectangle a) => ((FrameworkElement)a).Name == "TopTabBlueRect").Single();
		_middleTabWhiteRect = source2.Where((Rectangle a) => ((FrameworkElement)a).Name == "MiddleTabWhiteRect").Single();
		_bottomTabWhiteRect = source2.Where((Rectangle a) => ((FrameworkElement)a).Name == "BottomTabWhiteRect").Single();
	}

	private void GraphProgrammingWindow_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= GraphProgrammingWindow_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
			// OpenSilver raises Loaded while the visual tree is being attached, i.e. before StudioWindow's ctor
			// gets to set DocumentManager.ActiveAde. Defer until the window is ready.
			if (((DocumentManager)DocumentManager) == null || ((DocumentManager)DocumentManager).ActiveAde == null)
			{
				((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() => GraphProgrammingWindow_Loaded(this, new RoutedEventArgs())));
				return;
			}
			_editor = new DocumentRootHostedWindow(((DocumentManager)DocumentManager).ActiveAde);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_documentHost).Children).Add((UIElement)(object)_editor);
			((FrameworkElement)_editor).Loaded += Editor_Loaded;
		}
	}

	private void ClearCurrentlySettingAndDoQueuedSetIfNecessary()
	{
		string graphProgrammingDocument = null;
		bool flag = false;
		lock (_lockObject)
		{
			_currentlySetting = false;
			if (_nameQueued)
			{
				graphProgrammingDocument = _lastQueuedName;
				flag = true;
				_nameQueued = false;
				_lastQueuedName = null;
			}
		}
		if (flag)
		{
			SetGraphProgrammingDocument(graphProgrammingDocument);
		}
	}

	public void SetGraphProgrammingDocument(string fileName)
	{
		lock (_lockObject)
		{
			if (_currentlySetting)
			{
				_lastQueuedName = fileName;
				_nameQueued = true;
				return;
			}
			_currentlySetting = true;
		}
		bool flag = true;
		if (string.IsNullOrEmpty(fileName))
		{
			PropertyChangedEventManager.RemoveListener(_editor.Document, this, "HasDisplayAdornersExpanded");
			if (_editor.Document != null)
			{
				flag = false;
				DocumentManager.SaveDocument(_editor.Document, null, (bool a, Exception b) =>
				{
					_editor.DocumentEditor = null;
					ClearCurrentlySettingAndDoQueuedSetIfNecessary();
				});
			}
			if (flag)
			{
				ClearCurrentlySettingAndDoQueuedSetIfNecessary();
			}
			return;
		}
		bool flag2 = false;
		foreach (SourceFileReference item in DocumentManager.ActiveProject.GetDescendantsDepthFirst(null).OfType<SourceFileReference>())
		{
			if (!(item.Name.Head == fileName))
			{
				continue;
			}
			flag2 = true;
			SourceFileReference activityRef = item;
			flag = false;
			activityRef.BeginGetSourceFile(null, (SourceFile source, Exception exception) =>
			{
				//IL_013b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0145: Expected Obj, but got Unknown
				X3Log.DebugLog.Assert(activityRef.ReferencedFileLoaded, "Refenced file still not loaded?");
				bool flag3 = true;
				try
				{
					Document doc = DocumentManager.BindDocument(activityRef);
					if (doc != null && doc is X3VIDocument)
					{
						X3VIDocument x3VIDocument = (X3VIDocument)doc;
						x3VIDocument.IsGraphProgrammingDocument = true;
						if (doc != _editor.Document)
						{
							PropertyChangedEventManager.RemoveListener(_editor.Document, this, "HasDisplayAdornersExpanded");
							if (_editor.Document != null)
							{
								flag3 = false;
								DocumentManager.SaveDocument(_editor.Document, null, (bool a, Exception b) =>
								{
									//IL_0049: Unknown result type (might be due to invalid IL or missing references)
									//IL_0053: Expected Obj, but got Unknown
									DocumentEditor documentEditor2 = ((DocumentManager)DocumentManager).EditDocumentInNewDocumentEditor(doc);
									_editor.DocumentEditor = documentEditor2;
									((FrameworkElement)documentEditor2).Loaded += DocumentEditor_Loaded;
									ClearCurrentlySettingAndDoQueuedSetIfNecessary();
								});
							}
							else
							{
								DocumentEditor documentEditor = ((DocumentManager)DocumentManager).EditDocumentInNewDocumentEditor(doc);
								_editor.DocumentEditor = documentEditor;
								((FrameworkElement)documentEditor).Loaded += DocumentEditor_Loaded;
							}
						}
					}
				}
				catch (ArgumentException)
				{
					MessageDialog.ShowError(MessagesWarningsErrors.GraphProgrammingDocumentEditError);
				}
				if (flag3)
				{
					ClearCurrentlySettingAndDoQueuedSetIfNecessary();
				}
			});
			break;
		}
		((UIElement)DisableRect).Visibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
		if (flag)
		{
			ClearCurrentlySettingAndDoQueuedSetIfNecessary();
		}
	}

	private void DocumentEditor_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		foreach (Node node in ((X3VIDiagramControl)_editor.Document.Editors[0]).BlockDiagram.Nodes)
		{
			if (node is StartBlock)
			{
				((StartBlock)node).OnGraphProgrammingDiagram = true;
			}
		}
		((FrameworkElement)(DocumentEditor)sender).Loaded -= DocumentEditor_Loaded;
		((X3VIDocument)_editor.Document).ResetDisplayAdornersExpandedCount();
		PropertyChangedEventManager.AddListener(_editor.Document, this, "HasDisplayAdornersExpanded");
		UpdateOffsetAndZoom(expanded: false);
		if (X3VIDiagramControl.Designer.ScrollViewer != null)
		{
			X3VIDiagramControl.Designer.ScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)2;
			((FrameworkElement)X3VIDiagramControl.Designer.ScrollViewer).Style = (Style)Application.Current.Resources[(object)"CustomBoxScrollViewerStyle2"];
		}
	}

	protected void RaiseExpandCanvasEvent()
	{
		if (ExpandCanvasEvent != null)
		{
			ExpandCanvasEvent(this, new EventArgs());
		}
	}

	private void ExpandCanvasButton_Click(object sender, RoutedEventArgs e)
	{
		RaiseExpandCanvasEvent();
		if (((X3VIDocument)_editor.Document).HasDisplayAdornersExpanded)
		{
			RaiseResizeGraphProgrammingEventArgs(410);
		}
		else
		{
			RaiseResizeGraphProgrammingEventArgs(300);
		}
	}

	protected void RaiseResizeGraphProgrammingEventArgs(int height)
	{
		if (ResizeGraphProgrammingEvent != null)
		{
			ResizeGraphProgrammingEvent(this, new ResizeGraphProgrammingEventArgs(height));
		}
	}

	internal void UpdateForExpandWindow()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (X3VIDiagramControl != null)
		{
			((Control)X3VIDiagramControl).Focus();
		}
		UpdateOffsetAndZoom(expanded: true);
		((UIElement)ExpandCanvasButton).Visibility = (Visibility)1;
		((UIElement)MinimizedBorderHider).Visibility = (Visibility)1;
		SetExpandedRectanglesFill(Colors.White);
		if (X3VIDiagramControl != null && X3VIDiagramControl.Designer != null && X3VIDiagramControl.Designer.ScrollViewer != null)
		{
			X3VIDiagramControl.Designer.ScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)1;
		}
	}

	internal void UpdateForShrinkWindow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UpdateOffsetAndZoom(expanded: false);
		((UIElement)ExpandCanvasButton).Visibility = (Visibility)0;
		((UIElement)MinimizedBorderHider).Visibility = (Visibility)0;
		SetExpandedRectanglesFill(Colors.Transparent);
		if (X3VIDiagramControl != null && X3VIDiagramControl.Designer != null && X3VIDiagramControl.Designer.ScrollViewer != null)
		{
			X3VIDiagramControl.Designer.ScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)2;
		}
	}

	internal void UpdateForShowWindow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UpdateOffsetAndZoom(expanded: false);
		((UIElement)ExpandCanvasButton).Visibility = (Visibility)0;
		((UIElement)MinimizedBorderHider).Visibility = (Visibility)0;
		SetExpandedRectanglesFill(Colors.Transparent);
		if (X3VIDiagramControl != null && X3VIDiagramControl.Designer != null && X3VIDiagramControl.Designer.ScrollViewer != null)
		{
			X3VIDiagramControl.Designer.ScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)2;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void Editor_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		_editor.Editor.Loaded -= Editor_Loaded;
	}

	private void UpdateOffsetAndZoom(bool expanded)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (X3DataflowDiagramCanvas != null)
		{
			Point offset = X3DataflowDiagramCanvas.Offset;
			Point offsetAdjust;
			MatrixTransform renderTransform;
			if (expanded)
			{
				offsetAdjust = ((!((X3VIDocument)_editor.Document).HasDisplayAdornersExpanded) ? new Point(0.0 - offset.X + 12.0, 0.0 - offset.Y + 34.0) : new Point(0.0 - offset.X + 12.0, 0.0 - offset.Y + 144.0));
				MatrixTransform val = new MatrixTransform();
				val.Matrix = new Matrix(1.0, 0.0, 0.0, 1.0, 0.0, 0.0);
				renderTransform = val;
			}
			else
			{
				offsetAdjust = new Point(0.0 - offset.X + 2.0, 0.0 - offset.Y + 2.0);
				MatrixTransform val2 = new MatrixTransform();
				val2.Matrix = new Matrix(0.9, 0.0, 0.0, 0.9, 0.0, 0.0);
				renderTransform = val2;
			}
			if (X3DataflowDiagramCanvas != null)
			{
				X3DataflowDiagramCanvas.AddOffset(offsetAdjust);
			}
			if (X3DataflowDiagramCanvas != null)
			{
				((UIElement)X3DataflowDiagramCanvas).RenderTransform = (Transform)(object)renderTransform;
			}
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is X3VIDocument { IsGraphProgrammingDocument: not false } x3VIDocument)
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "HasDisplayAdornersExpanded")
			{
				if (x3VIDocument.HasDisplayAdornersExpanded)
				{
					RaiseResizeGraphProgrammingEventArgs(410);
				}
				else
				{
					RaiseResizeGraphProgrammingEventArgs(300);
				}
			}
		}
		return true;
	}

}
