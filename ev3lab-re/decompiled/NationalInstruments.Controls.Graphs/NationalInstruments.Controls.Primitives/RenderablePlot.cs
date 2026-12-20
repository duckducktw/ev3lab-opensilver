using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Markup;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[ContentProperty("Renderer")]
public abstract class RenderablePlot : PlotBase, IRenderablePlot, IPlot, IGraphChild
{
	public static readonly DependencyProperty RendererProperty;

	private IWeakEventListener<INotifyCollectionChanging> _privateBackingFieldForProperty_DefaultRenderersListener;

	private static readonly DependencyProperty ActualRendererPropertyKey;

	internal static readonly DependencyProperty ActualRendererProperty;

	private DependencyPropertyListener _defaultPlotRenderersListener;

	public PlotRenderer ActualRenderer
	{
		get
		{
			return (PlotRenderer)((DependencyObject)this).GetValue(ActualRendererProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualRendererPropertyKey, (object)value);
		}
	}

	public PlotRenderer Renderer
	{
		get
		{
			return (PlotRenderer)((DependencyObject)this).GetValue(RendererProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RendererProperty, (object)value);
		}
	}

	private IWeakEventListener<INotifyCollectionChanging> DefaultRenderersListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DefaultRenderersListener, null))
			{
				DefaultRenderersListener = WeakEvent.CreateCollectionChangingListener(OnDefaultPlotRenderersChanging);
			}
			return _privateBackingFieldForProperty_DefaultRenderersListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<INotifyCollectionChanging>>.Default.Equals(_privateBackingFieldForProperty_DefaultRenderersListener, value))
			{
				_privateBackingFieldForProperty_DefaultRenderersListener = value;
			}
		}
	}

	public IRenderableGraph GraphParent { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RenderablePlot()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		ActualRendererPropertyKey = DependencyProperty.Register("ActualRenderer", typeof(PlotRenderer), typeof(RenderablePlot), new PropertyMetadata((object)null));
		ActualRendererProperty = ActualRendererPropertyKey;
		RendererProperty = DependencyProperty.Register("Renderer", typeof(PlotRenderer), typeof(RenderablePlot), new PropertyMetadata((object)null, (PropertyChangedCallback)RendererChangedShim));
		InitializeType();
	}

	private static void RendererChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RenderablePlot renderablePlot = (RenderablePlot)(object)d;
		e.OldValue.SafeSubpropertyChanged(renderablePlot.RendererSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(renderablePlot.RendererSubpropertyChanged_SL, subscribe: true);
		renderablePlot.OnRendererChanged((PlotRenderer)e.OldValue, (PlotRenderer)e.NewValue);
	}

	private void RendererSubpropertyChanged_SL(object sender, EventArgs e)
	{
		PlotRenderer renderer = Renderer;
		OnRendererChanged(renderer, renderer);
	}

	protected virtual void OnParentRegistered()
	{
	}

	protected virtual void OnParentUnregistered(IQueryableGraph oldParent)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.RegisterParent(IGraphBase parent)
	{
		Guard<IRenderableGraph> guard = parent.GuardParam("parent").NotNull().Is<DependencyObject>()
			.Is<IRenderableGraph>();
		GraphParent.GuardValue("parent").ParentNotRegistered();
		try
		{
			GraphParent = guard.Value;
			OnParentRegistered();
		}
		catch
		{
			GraphParent = null;
			throw;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.Initialize()
	{
		GraphParent.GuardValue("this").ParentIsRegistered();
		int num = GraphParent.AllPlots.IndexOf(this);
		num.GuardValue("Index").NonNegative();
		Index = num;
		UpdateActualRenderer();
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.UnregisterParent(IGraphBase parent)
	{
		parent.GuardParam("parent").NotNull();
		GraphParent.GuardValue("parent").SameParentRegistered(parent as IRenderableGraph);
		IRenderableGraph graphParent = GraphParent;
		GraphParent = null;
		Index = -1;
		ActualRenderer = Renderer;
		_defaultPlotRenderersListener.IfNotNull((DependencyPropertyListener l) =>
		{
			l.Changed -= OnDefaultPlotRenderersChanged;
		});
		_defaultPlotRenderersListener = null;
		DefaultRenderersListener.Remove(graphParent.DefaultPlotRenderers);
		OnParentUnregistered(graphParent);
	}

	private static void InitializeType()
	{
		PlotBase.IndexProperty.RegisterNonPublicDependencyProperty("Index", typeof(int));
		ActualRendererProperty.RegisterNonPublicDependencyProperty("ActualRenderer", typeof(PlotRenderer));
	}

	private void OnDefaultPlotRenderersChanged(object sender, EventArgs e)
	{
		UpdateActualRenderer();
	}

	private void OnDefaultPlotRenderersChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.AddChangeCompleteCallback(UpdateActualRenderer);
	}

	private void UpdateActualRenderer()
	{
		PlotRenderer plotRenderer = Renderer;
		if (plotRenderer == null && GraphParent != null)
		{
			PlotRendererCollection defaultPlotRenderers = GraphParent.DefaultPlotRenderers;
			plotRenderer = defaultPlotRenderers[Index % defaultPlotRenderers.Count];
		}
		ActualRenderer = plotRenderer;
	}

	private void OnRendererChanged(PlotRenderer oldRenderer, PlotRenderer newRenderer)
	{
		if (!object.ReferenceEquals(oldRenderer, newRenderer))
		{
			UpdateActualRenderer();
		}
	}
}
