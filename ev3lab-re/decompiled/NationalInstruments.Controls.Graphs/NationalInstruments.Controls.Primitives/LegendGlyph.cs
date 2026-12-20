using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Primitives;

[TemplatePart(Name = "PART_Root", Type = typeof(RegionPanel))]
public class LegendGlyph : Control, IRenderTargetOwner
{
	public static readonly DependencyProperty RendererProperty;

	private IWeakEventListener<IRenderable> _privateBackingFieldForProperty_RendererChangedListener;

	private RegionPanel _privateBackingFieldForProperty_Root;

	private VectorRenderTarget _renderTarget;

	public IRenderable Renderer
	{
		get
		{
			return (IRenderable)((DependencyObject)this).GetValue(RendererProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RendererProperty, (object)value);
		}
	}

	private IWeakEventListener<IRenderable> RendererChangedListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_RendererChangedListener, null))
			{
				RendererChangedListener = WeakGraphEvent.CreateRenderableInvalidatedListener(OnRendererInvalidated);
			}
			return _privateBackingFieldForProperty_RendererChangedListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IRenderable>>.Default.Equals(_privateBackingFieldForProperty_RendererChangedListener, value))
			{
				_privateBackingFieldForProperty_RendererChangedListener = value;
			}
		}
	}

	private RegionPanel Root => _privateBackingFieldForProperty_Root;

	Control IRenderTargetOwner.Owner => (Control)(object)this;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LegendGlyph()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		RendererProperty = DependencyProperty.Register("Renderer", typeof(IRenderable), typeof(LegendGlyph), new PropertyMetadata((object)null, (PropertyChangedCallback)RendererChangedShim));
	}

	public LegendGlyph()
	{
		base.DefaultStyleKey = typeof(LegendGlyph);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = Root;
		_privateBackingFieldForProperty_Root = base.GetTemplateChild("PART_Root") as RegionPanel;
		InitializeTemplateParts();
	}

	private static void RendererChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LegendGlyph legendGlyph = (LegendGlyph)(object)d;
		object objA = ((DependencyObject)legendGlyph).ReadLocalValue(RendererProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(legendGlyph.RendererSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(legendGlyph.RendererSubpropertyChanged_SL, subscribe: true);
		legendGlyph.OnRendererChanged((IRenderable)e.OldValue, (IRenderable)e.NewValue);
	}

	private void RendererSubpropertyChanged_SL(object sender, EventArgs e)
	{
		IRenderable renderer = Renderer;
		OnRendererChanged(renderer, renderer);
	}

	public void Redraw()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Redraw(new Size(((FrameworkElement)this).ActualWidth, ((FrameworkElement)this).ActualHeight));
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (_renderTarget == null && !double.IsPositiveInfinity(availableSize.Width) && !double.IsPositiveInfinity(availableSize.Height))
		{
			Redraw(availableSize);
		}
		return base.MeasureOverride(availableSize);
	}

	void IRenderTargetOwner.RedrawTarget(IRenderTarget target)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Redraw(_renderTarget.Size);
	}

	private void InitializeTemplateParts()
	{
		Redraw();
	}

	private void OnRendererChanged(IRenderable oldRenderer, IRenderable newRenderer)
	{
		if (!object.ReferenceEquals(oldRenderer, newRenderer))
		{
			RendererChangedListener.Replace(oldRenderer, newRenderer);
			Redraw();
		}
	}

	private void OnRendererInvalidated(object sender, RenderInvalidatedEventArgs e)
	{
		if (e.Reason.HasFlag(RenderInvalidatedReason.VisualChange))
		{
			Redraw();
		}
	}

	private void Redraw(Size glyphSize)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		IRenderable renderer = Renderer;
		double num = glyphSize.Width + glyphSize.Height;
		if (Root != null && renderer != null && num > 0.0 && !double.IsPositiveInfinity(num))
		{
			if (_renderTarget == null)
			{
				_renderTarget = new VectorRenderTarget(this);
				Root.RegionChildren.Add(_renderTarget);
			}
			LegendRenderArgs args = new LegendRenderArgs(_renderTarget, glyphSize);
			RenderTargetHelper.RenderInDrawCycle(renderer, args);
		}
	}
}
