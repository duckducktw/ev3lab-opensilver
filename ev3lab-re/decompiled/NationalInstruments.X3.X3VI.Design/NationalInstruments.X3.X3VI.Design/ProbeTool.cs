using System;
using System.Collections;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Target;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.Designer;

namespace NationalInstruments.X3.X3VI.Design;

public partial class ProbeTool : UserControl, IDesignerTool, IPartImportsSatisfiedNotification
{
	private ProbeControl _probeContent;

	private ZoomableDiagramAdorner _probeAdorner;

	private bool _visible;

	public static readonly DependencyProperty ProbeToolProperty = DependencyProperty.Register("ProbeTool", typeof(ProbeTool), typeof(DesignerEditControl), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));



	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public IUserInterface UserInterface { get; set; }

	public bool IsEditTool => true;

	public bool IsModalTool => false;

	public FrameworkElement Child
	{
		get
		{
			return ((IEnumerable)((Panel)ToolContent).Children).OfType<FrameworkElement>().FirstOrDefault();
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Add((UIElement)(object)value);
			}
		}
	}

	public bool UseCustomEventRouting => true;

	public ProbeTool()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += ProbeTool_Loaded;
		InitializeComponent();
		_probeContent = new ProbeControl();
		_probeAdorner = new ZoomableDiagramAdorner((UIElement)(object)this, (FrameworkElement)(object)_probeContent);
	}

	public void OnImportsSatisfied()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Binding val = new Binding("ProbeValue");
		val.Source = DeviceModel;
		((FrameworkElement)_probeContent.ProbeValue).SetBinding(TextBlock.TextProperty, val);
	}

	private void ProbeTool_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= ProbeTool_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		DesigntimeCanvas.AddMouseMove((DependencyObject)(object)this, HandleMouseMove);
		((DependencyObject)designer).SetValue(ProbeToolProperty, (object)this);
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		DesigntimeCanvas.ClearMouseMove((DependencyObject)(object)this, HandleMouseMove);
		if (GetProbeTool((FrameworkElement)(object)designer) == this)
		{
			((DependencyObject)designer).SetValue(ProbeToolProperty, (object)null);
		}
	}

	public void CancelPendingOperations()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "source", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Can'tusethebasetypebecauseSilverlightrequiresthechildtype")]
	public static ProbeTool GetProbeTool(FrameworkElement source)
	{
		return null;
	}

	private void HandleMouseMove(object sender, MouseEventArgs e)
	{
		ProcessMouseMove(new UIPosition((FrameworkElement)(object)this, e));
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	internal void ProcessMouseMove(UIPosition position)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		DependencyObject frameworkElementAtPosition = (DependencyObject)(object)DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null);
		FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement(frameworkElementAtPosition);
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectableElement);
		if (modelForVisual is Wire && DeviceModel != null && DeviceModel.Running && DeviceModel.RunningVIDocument == UserInterface.ActiveDocument)
		{
			Wire w = modelForVisual as Wire;
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			OffsetCanvas reference = designer.EditPanel as OffsetCanvas;
			Point position2 = position.GetPosition((UIElement)(object)reference);
			((ProbeControl)(object)_probeAdorner.Child).Left = position2.X;
			((ProbeControl)(object)_probeAdorner.Child).Top = position2.Y;
			DeviceModel.ProbeSymbol = CompileTarget.AllocationIdentifier(w);
			if (!_visible)
			{
				AdornerLayer.GetAdornerLayer((UIElement)(object)this).Add(_probeAdorner);
				_visible = true;
			}
		}
		else if (_visible)
		{
			AdornerLayer.GetAdornerLayer((UIElement)(object)this).Remove(_probeAdorner);
			DeviceModel.ProbeSymbol = string.Empty;
			_visible = false;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void UpdateProbeLocation()
	{
	}

}
