using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[TemplatePart(Name = "PART_Root", Type = typeof(RegionPanel))]
public abstract class PlotArea : Control
{
	private EventHandler _privateBackingFieldForEvent_RedrawNeeded;

	private RegionPanel _privateBackingFieldForProperty_Root;

	private bool _dataPlotAreaRegistered;

	private Size? _dataSize;

	private bool _renderingPostponed;

	protected RegionPanel Root => _privateBackingFieldForProperty_Root;

	public RenderMode RenderMode
	{
		get
		{
			return DataPlotArea.RenderMode;
		}
		set
		{
			DataPlotArea.RenderMode = value;
		}
	}

	public RenderMode ActualRenderMode => DataPlotArea.ActualRenderMode;

	protected abstract RenderArea AboveRenderArea { get; }

	protected abstract RenderArea BelowRenderArea { get; }

	protected abstract DataPlotArea DataPlotArea { get; }

	private bool HasNonZeroSize { get; set; }

	internal event EventHandler RedrawNeeded
	{
		add
		{
			_privateBackingFieldForEvent_RedrawNeeded = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_RedrawNeeded, value);
		}
		remove
		{
			_privateBackingFieldForEvent_RedrawNeeded = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_RedrawNeeded, value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PlotArea()
	{
	}

	protected PlotArea()
	{
		((Control)this).IsTabStop = false;
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		RegionPanel root = Root;
		_privateBackingFieldForProperty_Root = base.GetTemplateChild("PART_Root") as RegionPanel;
		InitializeRoot(root, Root);
		InitializeTemplateParts();
	}

	protected virtual void OnRedrawNeeded(EventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_RedrawNeeded, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	public void RenderData()
	{
		if (HasNonZeroSize)
		{
			_renderingPostponed = false;
			DataPlotArea.RenderData();
		}
		else
		{
			_renderingPostponed = true;
		}
	}

	public void AddChild(object child, GraphLayerPosition position)
	{
		RenderArea renderArea = ((position == GraphLayerPosition.AbovePlots) ? AboveRenderArea : BelowRenderArea);
		renderArea.RendererCollection.Add(child);
	}

	public void RemoveChild(object child)
	{
		AboveRenderArea.RendererCollection.Remove(child);
		BelowRenderArea.RendererCollection.Remove(child);
	}

	public void SetData(int plotIndex, IRenderablePlot plot, RelativeDataCollection relativeData)
	{
		DataPlotArea.SetData(plotIndex, plot, relativeData);
	}

	public void ClearData(int index)
	{
		DataPlotArea.ClearData(index);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		_dataSize = Size.Empty;
		return base.MeasureOverride(availableSize);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeRoot(RegionPanel oldRoot, RegionPanel newRoot)
	{
		if (oldRoot != null)
		{
			oldRoot.RegionChildren.Remove(AboveRenderArea);
			oldRoot.RegionChildren.Remove(DataPlotArea);
			oldRoot.RegionChildren.Remove(BelowRenderArea);
		}
		if (newRoot != null)
		{
			if (!_dataPlotAreaRegistered)
			{
				DataPlotArea.RedrawNeeded += OnDataPlotAreaRedrawNeeded;
				_dataPlotAreaRegistered = true;
			}
			newRoot.RegionChildren.Add(BelowRenderArea);
			newRoot.RegionChildren.Add(DataPlotArea);
			newRoot.RegionChildren.Add(AboveRenderArea);
		}
	}

	private void InitializeTemplateParts()
	{
		base.OnApplyTemplate();
		OnRedrawNeeded(EventArgs.Empty);
	}

	private void OnDataPlotAreaRedrawNeeded(object sender, EventArgs e)
	{
		_dataSize = null;
		OnRedrawNeeded(e);
	}

	private void OnDataPlotAreaDataDrawn(Size size)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_dataSize = size;
	}

	private void InitializeInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).SizeChanged += OnSizeChanged;
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Size newSize = e.NewSize;
		int hasNonZeroSize;
		if (newSize.Width > 0.0)
		{
			Size newSize2 = e.NewSize;
			hasNonZeroSize = ((newSize2.Height > 0.0) ? 1 : 0);
		}
		else
		{
			hasNonZeroSize = 0;
		}
		HasNonZeroSize = (byte)hasNonZeroSize != 0;
		if (_renderingPostponed)
		{
			_renderingPostponed = false;
			RenderData();
		}
		else if (_dataSize.HasValue)
		{
			Size? dataSize = _dataSize;
			Size newSize3 = e.NewSize;
			if ((!dataSize.HasValue || dataSize.GetValueOrDefault() != newSize3) && DataPlotArea.HasData && ActualRenderMode == RenderMode.Vector)
			{
				Root.InvalidateRootMeasure();
			}
		}
		BelowRenderArea.Invalidate();
		AboveRenderArea.Invalidate();
	}
}
