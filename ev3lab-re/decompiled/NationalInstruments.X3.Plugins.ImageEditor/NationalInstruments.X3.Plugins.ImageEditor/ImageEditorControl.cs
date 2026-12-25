using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class ImageEditorControl : ContentControl, IToolManager, IToolContext
{
	public const int surface_width = 176;

	public const int surface_height = 128;

	private const double DragThreshold = 2.0;

	public static Color AccentColor;

	private readonly Image previewImage;

	private readonly Image realImage;

	private int imageSourceWidth;

	private int imageSourceHeight;

	private EditorTransactionCommand editorTransaction;

	private bool wasDragged;

	private Color? previewOverrideColor;

	private Point? dragStart;

	public static readonly DependencyProperty PanXProperty;

	public static readonly DependencyProperty PanYProperty;

	public static readonly DependencyProperty ThresholdProperty;

	public static readonly DependencyProperty CommandManagerProperty;

	public static readonly DependencyProperty EditorModelProperty;

	public static readonly DependencyProperty PreviewGridProperty;

	public static readonly DependencyProperty RealGridProperty;

	public static readonly DependencyProperty ImageGridProperty;

	public static readonly DependencyProperty UndoGridProperty;

	public static readonly DependencyProperty SelectionProperty;

	public static readonly DependencyProperty SelectedColorProperty;

	public static readonly DependencyProperty PenSizeProperty;

	public static readonly DependencyProperty TextSizeProperty;

	public static readonly DependencyProperty CurrentToolProperty;

	public int CursorX { get; private set; }

	public int CursorY { get; private set; }

	public Cursor OverrideCursor
	{
		get
		{
			if (((FrameworkElement)this).Cursor == Cursors.Arrow)
			{
				return null;
			}
			return ((FrameworkElement)this).Cursor;
		}
		set
		{
			((FrameworkElement)this).Cursor = value ?? Cursors.Arrow;
		}
	}

	IReadOnlyPixelGrid<PixelState> IToolContext.RealGridReadOnly => RealGrid;

	public int PanX
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(PanXProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PanXProperty, (object)value);
			ImageChanged(ImageGrid);
		}
	}

	public int PanY
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(PanYProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PanYProperty, (object)value);
			ImageChanged(ImageGrid);
		}
	}

	public double Threshold
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ThresholdProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ThresholdProperty, (object)value);
		}
	}

	public ICommandManager CommandManager
	{
		get
		{
			return (ICommandManager)((DependencyObject)this).GetValue(CommandManagerProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandManagerProperty, (object)value);
		}
	}

	public IEditorModel EditorModel
	{
		get
		{
			return (IEditorModel)((DependencyObject)this).GetValue(EditorModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EditorModelProperty, (object)value);
		}
	}

	public PixelGrid PreviewGrid
	{
		get
		{
			return (PixelGrid)((DependencyObject)this).GetValue(PreviewGridProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PreviewGridProperty, (object)value);
		}
	}

	public PixelGrid RealGrid
	{
		get
		{
			return (PixelGrid)((DependencyObject)this).GetValue(RealGridProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RealGridProperty, (object)value);
		}
	}

	public ColorPixelGrid ImageGrid
	{
		get
		{
			return (ColorPixelGrid)((DependencyObject)this).GetValue(ImageGridProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageGridProperty, (object)value);
		}
	}

	public PixelGrid UndoGrid
	{
		get
		{
			return (PixelGrid)((DependencyObject)this).GetValue(UndoGridProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UndoGridProperty, (object)value);
		}
	}

	public IEnumerable<PointInt> Selection
	{
		get
		{
			return (IEnumerable<PointInt>)((DependencyObject)this).GetValue(SelectionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectionProperty, (object)value);
		}
	}

	public PixelState SelectedColor
	{
		get
		{
			return (PixelState)((DependencyObject)this).GetValue(SelectedColorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedColorProperty, (object)value);
		}
	}

	public PenSize PenSize
	{
		get
		{
			return (PenSize)((DependencyObject)this).GetValue(PenSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PenSizeProperty, (object)value);
		}
	}

	public TextSize TextSize
	{
		get
		{
			return (TextSize)((DependencyObject)this).GetValue(TextSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextSizeProperty, (object)value);
		}
	}

	public ITool CurrentTool
	{
		get
		{
			return (ITool)((DependencyObject)this).GetValue(CurrentToolProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CurrentToolProperty, (object)value);
		}
	}

	public ImageEditorControl()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		Image val = new Image();
		val.Stretch = (Stretch)0;
		((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)1;
		previewImage = val;
		Image val2 = new Image();
		val2.Stretch = (Stretch)0;
		((FrameworkElement)val2).HorizontalAlignment = (HorizontalAlignment)1;
		realImage = val2;
		Panel val3 = (Panel)new Grid();
		((PresentationFrameworkCollection<UIElement>)(object)val3.Children).Add((UIElement)(object)realImage);
		((PresentationFrameworkCollection<UIElement>)(object)val3.Children).Add((UIElement)(object)previewImage);
		((ContentControl)this).Content = val3;
	}

	public PixelGrid BeginEdit()
	{
		editorTransaction = new EditorTransactionCommand();
		editorTransaction.Begin(EditorModel);
		RealGrid = RealGrid.Clone();
		return RealGrid;
	}

	public void CompleteEdit()
	{
		if (editorTransaction != null)
		{
			editorTransaction.Commit(EditorModel);
			CommandManager.Invoke(editorTransaction);
			editorTransaction = null;
		}
	}

	private void UpdateCursorPosition(Point screenPoint)
	{
		double num = screenPoint.X / ((FrameworkElement)this).ActualWidth;
		double num2 = screenPoint.Y / ((FrameworkElement)this).ActualHeight;
		CursorX = (int)Math.Round(num * (double)RealGrid.Width);
		CursorY = (int)Math.Round(num2 * (double)RealGrid.Height);
	}

	private void PreviewGridChanged(PixelGridBase<PixelState> pixelGrid)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		previewImage.Source = pixelGrid.ToDesignImage(previewImage.Source, previewOverrideColor ?? AccentColor, Colors.Transparent, Colors.Transparent, out imageSourceWidth, out imageSourceHeight);
	}

	private void RealGridChanged(PixelGridBase<PixelState> pixelGrid)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		realImage.Source = pixelGrid.ToDesignImage(realImage.Source, Colors.Black, Colors.LightGray, Colors.Gray, out var _, out var _);
	}

	private void ImageChanged(PixelGridBase<Color> pixelGrid)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		RealGrid.SetAll(PixelState.Off);
		realImage.Source = pixelGrid.ToDesignImage(realImage.Source, Colors.LightGray, Colors.Gray, 176, 128, PanX, PanY, out var _, out var _);
	}

	private void ThresholdChanged()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		RealGrid.SetAll(PixelState.Off);
		realImage.Source = ImageGrid.ToThresholdImage(realImage.Source, Colors.Black, Colors.LightGray, Colors.Gray, 176, 128, PanX, PanY, (float)Threshold, out var _, out var _);
	}

	protected void OnTap(GestureEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UpdateCursorPosition(e.GetPosition((UIElement)(object)this));
		if (CurrentTool != null)
		{
			CurrentTool.GridTapped(this);
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonDown(e);
		((UIElement)this).CaptureMouse();
		((Control)this).Focus();
		dragStart = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
		UpdateCursorPosition(dragStart.Value);
		if (CurrentTool != null)
		{
			CurrentTool.GridDragStarted(this);
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonUp(e);
		((UIElement)this).ReleaseMouseCapture();
		UpdateCursorPosition(((MouseEventArgs)e).GetPosition((UIElement)(object)this));
		if (!wasDragged && CurrentTool != null)
		{
			CurrentTool.GridTapped(this);
		}
		if (CurrentTool != null)
		{
			CurrentTool.GridDragEnded(this);
		}
		dragStart = null;
		wasDragged = false;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition((UIElement)(object)this);
		UpdateCursorPosition(position);
		if (CurrentTool == null)
		{
			return;
		}
		if (dragStart.HasValue)
		{
			CurrentTool.GridDraggedOver(this);
			if (!wasDragged && position.Distance(dragStart.Value) >= 2.0)
			{
				wasDragged = true;
			}
		}
		else
		{
			CurrentTool.GridHoveredOver(this);
		}
	}

	protected override void OnTextInput(TextCompositionEventArgs e)
	{
		if (CurrentTool != null)
		{
			CurrentTool.KeyTyped(this, e.Text);
		}
	}

	private static void PreviewPixelGridReplaced(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		ImageEditorControl imageEditorControl = (ImageEditorControl)(object)d;
		PixelGrid pixelGrid = e.OldValue as PixelGrid;
		PixelGrid pixelGrid2 = e.NewValue as PixelGrid;
		if (pixelGrid != null)
		{
			pixelGrid.Changed -= imageEditorControl.PreviewGridChanged;
		}
		if (pixelGrid2 != null)
		{
			pixelGrid2.Changed += imageEditorControl.PreviewGridChanged;
			imageEditorControl.previewImage.Source = pixelGrid2.ToDesignImage(null, imageEditorControl.previewOverrideColor ?? AccentColor, Colors.Transparent, Colors.Transparent, out imageEditorControl.imageSourceWidth, out imageEditorControl.imageSourceHeight);
		}
	}

	private static void RealPixelGridReplaced(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		ImageEditorControl imageEditorControl = (ImageEditorControl)(object)d;
		PixelGrid pixelGrid = e.OldValue as PixelGrid;
		PixelGrid pixelGrid2 = e.NewValue as PixelGrid;
		if (pixelGrid != null)
		{
			pixelGrid.Changed -= imageEditorControl.RealGridChanged;
		}
		if (pixelGrid2 != null)
		{
			pixelGrid2.Changed += imageEditorControl.RealGridChanged;
			imageEditorControl.realImage.Source = pixelGrid2.ToDesignImage(null, Colors.Black, Colors.LightGray, Colors.Gray, out imageEditorControl.imageSourceWidth, out imageEditorControl.imageSourceHeight);
		}
	}

	private static void ImageGridReplaced(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		ImageEditorControl imageEditorControl = (ImageEditorControl)(object)d;
		_ = e.OldValue;
		if (e.NewValue is ColorPixelGrid colorPixelGrid)
		{
			colorPixelGrid.Changed += imageEditorControl.ImageChanged;
			imageEditorControl.realImage.Source = colorPixelGrid.ToDesignImage(null, Colors.LightGray, Colors.Gray, 176, 128, imageEditorControl.PanX, imageEditorControl.PanY, out imageEditorControl.imageSourceWidth, out imageEditorControl.imageSourceHeight);
		}
	}

	private static void CurrentToolChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageEditorControl imageEditorControl = (ImageEditorControl)(object)d;
		ITool tool = e.OldValue as ITool;
		ITool tool2 = e.NewValue as ITool;
		imageEditorControl.OverrideCursor = null;
		tool?.Aborted(imageEditorControl);
		if (tool2 != null)
		{
			imageEditorControl.previewOverrideColor = tool2.PreviewColor;
		}
		if (imageEditorControl.PreviewGrid != null)
		{
			imageEditorControl.PreviewGrid.SetAll(PixelState.Off);
		}
	}

	private static void SelectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageEditorControl imageEditorControl = (ImageEditorControl)(object)d;
		SelectionTool selectionTool = new SelectionTool();
		if (e.NewValue != null && ((IEnumerable<PointInt>)e.NewValue).Any() && !selectionTool.Equals(imageEditorControl.CurrentTool))
		{
			imageEditorControl.CurrentTool = selectionTool;
		}
		if (imageEditorControl.CurrentTool != null)
		{
			imageEditorControl.CurrentTool.SelectionChanged(imageEditorControl);
		}
	}

	private static void ThresholdChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageEditorControl imageEditorControl = (ImageEditorControl)(object)d;
		_ = (double)e.OldValue;
		_ = (double)e.NewValue;
		imageEditorControl.ThresholdChanged();
	}

	static ImageEditorControl()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected Obj, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected Obj, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected Obj, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected Obj, but got Unknown
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Expected Obj, but got Unknown
		Color accentColor = default;
		accentColor.R = 208;
		accentColor.G = 16;
		accentColor.B = 18;
		accentColor.A = byte.MaxValue;
		AccentColor = accentColor;
		PanXProperty = DependencyProperty.Register("PanX", typeof(int), typeof(ImageEditorControl), new PropertyMetadata((object)0));
		PanYProperty = DependencyProperty.Register("PanY", typeof(int), typeof(ImageEditorControl), new PropertyMetadata((object)0));
		ThresholdProperty = DependencyProperty.Register("Threshold", typeof(double), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)ThresholdChanged));
		CommandManagerProperty = DependencyProperty.Register("CommandManager", typeof(ICommandManager), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)null));
		EditorModelProperty = DependencyProperty.Register("EditorModel", typeof(IEditorModel), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)null));
		PreviewGridProperty = DependencyProperty.Register("PreviewGrid", typeof(PixelGrid), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)PreviewPixelGridReplaced));
		RealGridProperty = DependencyProperty.Register("RealGrid", typeof(PixelGrid), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)RealPixelGridReplaced));
		ImageGridProperty = DependencyProperty.Register("ImageGrid", typeof(ColorPixelGrid), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)ImageGridReplaced));
		UndoGridProperty = DependencyProperty.Register("UndoGrid", typeof(PixelGrid), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)null));
		SelectionProperty = DependencyProperty.Register("Selection", typeof(IEnumerable<PointInt>), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)SelectionChanged));
		SelectedColorProperty = DependencyProperty.Register("SelectedColor", typeof(PixelState), typeof(ImageEditorControl), new PropertyMetadata((object)PixelState.On));
		PenSizeProperty = DependencyProperty.Register("PenSize", typeof(PenSize), typeof(ImageEditorControl), new PropertyMetadata((object)PenSize.Small));
		TextSizeProperty = DependencyProperty.Register("TextSize", typeof(TextSize), typeof(ImageEditorControl), new PropertyMetadata((object)TextSize.Normal));
		CurrentToolProperty = DependencyProperty.Register("CurrentTool", typeof(ITool), typeof(ImageEditorControl), new PropertyMetadata((PropertyChangedCallback)CurrentToolChanged));
	}
}
