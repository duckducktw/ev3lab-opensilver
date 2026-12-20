using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Model.Behavior;
using NationalInstruments.X3.Model.Wiring;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class SequenceOutWiringBump : UserControl
{
	private bool _mouseDown;

	private Point _mouseStartPoint;

	private bool _hilight;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public static readonly DependencyProperty ModelWireableProperty = DependencyProperty.Register("ModelWireable", typeof(Wireable), typeof(SequenceOutWiringBump), new PropertyMetadata((object)null, (PropertyChangedCallback)ModelWireablePropertyChangedCallback));

	public static readonly DependencyProperty ConnectedProperty = DependencyProperty.Register("Connected", typeof(bool), typeof(SequenceOutWiringBump), new PropertyMetadata((object)false, (PropertyChangedCallback)ConnectedPropertyChangedCallback));

	public static readonly DependencyProperty FullShadowProperty = DependencyProperty.Register("FullShadow", typeof(bool), typeof(SequenceOutWiringBump), new PropertyMetadata((object)false, (PropertyChangedCallback)FullShadowPropertyChangedCallback));

	public static readonly DependencyProperty SelectedProperty = DependencyProperty.Register("Selected", typeof(bool), typeof(SequenceOutWiringBump), new PropertyMetadata((object)false, (PropertyChangedCallback)SelectedPropertyChangedCallback));

	public static readonly DependencyProperty DisabledProperty = DependencyProperty.Register("Disabled", typeof(bool), typeof(SequenceOutWiringBump), new PropertyMetadata((object)false, (PropertyChangedCallback)DisabledPropertyChangedCallback));







	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public Wireable ModelWireable
	{
		get
		{
			return (Wireable)((DependencyObject)this).GetValue(ModelWireableProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ModelWireableProperty, (object)value);
		}
	}

	public bool Connected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ConnectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ConnectedProperty, (object)value);
		}
	}

	public bool FullShadow
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(FullShadowProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FullShadowProperty, (object)value);
		}
	}

	public bool Selected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(SelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedProperty, (object)value);
		}
	}

	public bool Disabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DisabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DisabledProperty, (object)value);
		}
	}

	public SequenceOutWiringBump()
	{
		InitializeComponent();
		RefreshImage();
	}

	private void OnSelectedMouseButtonDown(object sender, RoutedEventArgs e)
	{
		if (!_mouseDown)
		{
			SelectedMouseButtonDownEventArgs e2 = (SelectedMouseButtonDownEventArgs)(object)e;
			PreviewMouseLeftButtonDown(sender, (MouseEventArgs)(object)e2.MouseButtonEventArgs);
		}
	}

	private void PreviewMouseLeftButtonDown(object sender, MouseEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		_mouseStartPoint = e.GetPosition((UIElement)(object)SeqOutClickGrid);
		_mouseDown = true;
		((UIElement)SeqOutClickGrid).MouseMove += SeqOutClickGrid_MouseMove;
		((UIElement)SeqOutClickGrid).LostMouseCapture += SeqOutClickGrid_LostMouseCapture;
		((UIElement)SeqOutClickGrid).CaptureMouse();
	}

	private void SeqOutClickGrid_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((UIElement)(object)SeqOutClickGrid);
		if (!(position.X >= 0.0) || !(position.X < ((FrameworkElement)SeqOutClickGrid).Height) || !(position.Y >= 0.0) || !(position.Y < ((FrameworkElement)SeqOutClickGrid).Width))
		{
			FinishMouseAction(position);
		}
	}

	private void SeqOutClickGrid_LostMouseCapture(object sender, MouseEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FinishMouseAction(e.GetPosition((UIElement)(object)SeqOutClickGrid));
	}

	private void FinishMouseAction(Point newPosition)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		((UIElement)SeqOutClickGrid).ReleaseMouseCapture();
		X3VIDocument x3VIDocument = (X3VIDocument)DesignerEditControl.GetDesigner((DependencyObject)(object)this).DocumentEditor.EditorInfo.Document;
		if (!x3VIDocument.IsGraphProgrammingDocument)
		{
			if (newPosition.X >= 0.0 && newPosition.X < ((FrameworkElement)SeqOutClickGrid).Height && newPosition.Y >= 0.0 && newPosition.Y < ((FrameworkElement)SeqOutClickGrid).Width)
			{
				X3BehaviorHelper.MakeOrRetractWireSpace(new SnapperWrapper(ModelWireable));
			}
			else
			{
				X3BehaviorHelper.MakeSpaceAndStartWiring(new SnapperWrapper(ModelWireable), (FrameworkElement)(object)this);
				_hilight = false;
			}
		}
		((UIElement)SeqOutClickGrid).LostMouseCapture -= SeqOutClickGrid_LostMouseCapture;
		((UIElement)SeqOutClickGrid).MouseMove -= SeqOutClickGrid_MouseMove;
		_mouseDown = false;
	}

	private void RefreshImage()
	{
		string text = "SequenceOut";
		text += (Connected ? "Connected" : "Disconnected");
		string name = text + "Disabled";
		text += ((_hilight && Connected) ? "Hilight" : "NoHilight");
		text += (FullShadow ? "FullShadow" : "PartShadow");
		if (Selected)
		{
			text += "Selected";
		}
		SequenceOutImage.Source = X3ViewHelper.NameToImageSource(text);
		SequenceOutImageDisabled.Source = X3ViewHelper.NameToImageSource(name);
		((UIElement)SequenceOutImageDisabled).Visibility = (!Disabled ? Visibility.Collapsed : Visibility.Visible);
	}

	private void SeqOutClickGrid_MouseEnter(object sender, MouseEventArgs e)
	{
		_hilight = true;
		RefreshImage();
	}

	private void SeqOutClickGrid_MouseLeave(object sender, MouseEventArgs e)
	{
		_hilight = false;
		RefreshImage();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public static void ModelWireablePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SequenceOutWiringBump sequenceOutWiringBump = d as SequenceOutWiringBump;
		if (SnapperWrapper.CanSnapTo(e.OldValue))
		{
			sequenceOutWiringBump.UnregisterCallbacksForCanSnapTo();
		}
		if (SnapperWrapper.CanSnapTo(e.NewValue))
		{
			sequenceOutWiringBump.RegisterCallbacksForCanSnapTo();
		}
	}

	private void RegisterCallbacksForCanSnapTo()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		DesignerEditControl.AddSelectedMouseButtonDownHandler((DependencyObject)(object)SeqOutClickGrid, OnSelectedMouseButtonDown);
		DesigntimeCanvas.AddPreviewMouseLeftButtonDown((DependencyObject)(object)SeqOutClickGrid, PreviewMouseLeftButtonDown);
		DesigntimeCanvas.AddMouseEnter((DependencyObject)(object)SeqOutClickGrid, SeqOutClickGrid_MouseEnter);
		DesigntimeCanvas.AddMouseLeave((DependencyObject)(object)SeqOutClickGrid, SeqOutClickGrid_MouseLeave);
	}

	private void UnregisterCallbacksForCanSnapTo()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		DesignerEditControl.RemoveSelectedMouseButtonDownHandler((DependencyObject)(object)SeqOutClickGrid, OnSelectedMouseButtonDown);
		DesigntimeCanvas.ClearPreviewMouseLeftButtonDown((DependencyObject)(object)SeqOutClickGrid, PreviewMouseLeftButtonDown);
		DesigntimeCanvas.ClearMouseEnter((DependencyObject)(object)SeqOutClickGrid, SeqOutClickGrid_MouseEnter);
		DesigntimeCanvas.ClearMouseLeave((DependencyObject)(object)SeqOutClickGrid, SeqOutClickGrid_MouseLeave);
	}

	private static void ConnectedPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SequenceOutWiringBump sequenceOutWiringBump = d as SequenceOutWiringBump;
		sequenceOutWiringBump.RefreshImage();
	}

	private static void FullShadowPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SequenceOutWiringBump sequenceOutWiringBump = d as SequenceOutWiringBump;
		sequenceOutWiringBump.RefreshImage();
	}

	private static void SelectedPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SequenceOutWiringBump sequenceOutWiringBump = d as SequenceOutWiringBump;
		sequenceOutWiringBump.RefreshImage();
	}

	private static void DisabledPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SequenceOutWiringBump sequenceOutWiringBump = d as SequenceOutWiringBump;
		sequenceOutWiringBump.RefreshImage();
	}

	[DebuggerNonUserCode]
	static SequenceOutWiringBump()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
	}
}
