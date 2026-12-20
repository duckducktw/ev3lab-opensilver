using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CommentControl : Control, IElementPresentation, ISelectableItem, ITextEditable
{
	private CommentControl _selectAdorner;

	private Grid _root;

	protected TextBlock TextBlock { get; set; }

	protected Comment Model => ((FrameworkElement)this).DataContext as Comment;

	protected CommentEditor Editor { get; set; }

	public bool ShowStandardSelectionAdorner => true;

	protected virtual bool ShowFloatingToolBar => true;

	public CommentControl()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(CommentControl);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_root = (Grid)base.GetTemplateChild("_root");
		TextBlock = (TextBlock)base.GetTemplateChild("_textBlock");
		if (_root != null)
		{
			Binding val = new Binding("Width");
			val.Source = Editor;
			((FrameworkElement)_root).SetBinding(FrameworkElement.WidthProperty, val);
			val = new Binding("Height");
			val.Source = Editor;
			((FrameworkElement)_root).SetBinding(FrameworkElement.HeightProperty, val);
			((FrameworkElement)_root).SetBinding(FrameworkElement.MinHeightProperty, new Binding("MinimumSize.Height"));
			((FrameworkElement)_root).SetBinding(FrameworkElement.MinWidthProperty, new Binding("MinimumSize.Width"));
			((FrameworkElement)_root).SizeChanged += CommentControl_SizeChanged;
			UpdateFromContent();
		}
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		((FrameworkElement)this).DataContext = element;
		Editor = new CommentEditor(element as Comment);
		return null;
	}

	public void InitializeElement(Element element)
	{
	}

	protected void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Model.PropertyChanged -= Model_PropertyChanged;
	}

	protected void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Model.PropertyChanged += Model_PropertyChanged;
	}

	protected void CommentControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Editor.SetActualSize(e.NewSize);
		UpdateToolTip();
	}

	private void Model_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Content")
		{
			UpdateFromContent();
			UpdateToolTip();
		}
		else if (e.PropertyName == "SizeMode" && Model.SizeMode != CommentSizeMode.Collapsed)
		{
			Deselect();
		}
	}

	private void UpdateToolTip()
	{
	}

	public void Deselect()
	{
		if (_selectAdorner != null)
		{
			AdornerManager.GetAdornerManager((DependencyObject)(object)this).RemoveItemAdorners(this, (FrameworkElement)(object)this);
			_selectAdorner = null;
		}
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
		if (_selectAdorner == null && Model.SizeMode == CommentSizeMode.Collapsed)
		{
			_selectAdorner = new CommentControl();
			Comment comment = Model.Clone().Element as Comment;
			comment.AttachStyle = CommentAttachStyle.Free;
			comment.SizeMode = Model.UnpinnedSizeMode;
			_selectAdorner.BindToElement(null, comment);
			((UIElement)_selectAdorner).IsHitTestVisible = false;
			((UIElement)_selectAdorner).Opacity = 0.7;
			ControlAdorner adorner = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)_selectAdorner, Placement.BelowBottomLeft);
			AdornerManager.GetAdornerManager((DependencyObject)(object)this).AddActiveAdorner(this, (FrameworkElement)(object)this, adorner);
		}
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		Collection<Adorner> collection = new Collection<Adorner>();
		if (ShowFloatingToolBar)
		{
			CommentControlAdorner toolBar = new CommentControlAdorner(Editor);
			FloatingToolBar floatingToolBar = new FloatingToolBar();
			floatingToolBar.ToolBar = (UIElement)(object)toolBar;
			Placement placement = Placement.BelowCenter;
			if (Model.SizeMode == CommentSizeMode.Collapsed)
			{
				placement = Placement.AboveTopLeft;
			}
			ControlAdorner item = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar, placement);
			collection.Add(item);
		}
		return collection;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.All);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	private void UpdateFromContent()
	{
	}

	public bool CanEditText(FrameworkElement source)
	{
		if ((object)source != TextBlock)
		{
			return ((DependencyObject)(object)TextBlock).IsAncestorOf((DependencyObject)(object)source);
		}
		return true;
	}

	public FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		if (navigate == TextEditorNavigation.StartEditFromKey)
		{
			return (FrameworkElement)(object)TextBlock;
		}
		return null;
	}

	public FrameworkElement EditText(FrameworkElement source)
	{
		if (Model.SizeMode == CommentSizeMode.Collapsed)
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
			Model.PinOrUnpin();
			activeTransaction.Commit();
		}
		return (FrameworkElement)(object)TextBlock;
	}

	public void CustomizeTextBox(TextBox box)
	{
		((FrameworkElement)box).Width = ((FrameworkElement)_root).Width;
		((FrameworkElement)box).Height = ((FrameworkElement)_root).Height;
		box.AcceptsReturn = true;
	}

	public void FinishEdit(FrameworkElement source)
	{
	}

	public string GetText(FrameworkElement source)
	{
		return Model.Content;
	}

	public void SetText(FrameworkElement source, string value)
	{
		Model.Content = value;
	}
}
