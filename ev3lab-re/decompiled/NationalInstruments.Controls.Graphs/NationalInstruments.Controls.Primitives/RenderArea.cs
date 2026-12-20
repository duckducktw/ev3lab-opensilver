using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class RenderArea : RenderAreaBase
{
	private readonly ObjectCollection _privateBackingFieldForProperty_RendererCollection;

	private IWeakEventListener<IRenderable> _privateBackingFieldForProperty_RendererInvalidatedListener;

	public ObjectCollection RendererCollection => _privateBackingFieldForProperty_RendererCollection;

	private IWeakEventListener<IRenderable> RendererInvalidatedListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_RendererInvalidatedListener, null))
			{
				RendererInvalidatedListener = WeakGraphEvent.CreateRenderableInvalidatedListener(RendererInvalidated);
			}
			return _privateBackingFieldForProperty_RendererInvalidatedListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IRenderable>>.Default.Equals(_privateBackingFieldForProperty_RendererInvalidatedListener, value))
			{
				_privateBackingFieldForProperty_RendererInvalidatedListener = value;
			}
		}
	}

	protected RenderArea()
	{
		_privateBackingFieldForProperty_RendererCollection = new ObjectCollection();
		InitializeInstance();
	}

	private void InitializeInstance()
	{
		RendererCollection.CollectionChanging += OnRenderersCollectionChanged;
	}

	protected override void RenderModeChanged(RenderMode oldMode, RenderMode newMode)
	{
		Invalidate();
	}

	private void OnRenderersCollectionChanged(object sender, NotifyCollectionChangingEventArgs e)
	{
		ClearAllRegionChildren();
		if (e.OldItems != null)
		{
			ClearEventHandlersOnChildren(e.OldItems.Cast<object>());
		}
		e.AddChangeCompleteCallback(RenderAll);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "The render target is owned by the render area.")]
	private IRenderTarget CreateRenderTarget()
	{
		object result;
		if (RenderMode != RenderMode.Vector)
		{
			IRenderTarget renderTarget = CreateRasterRenderTargetArea();
			result = renderTarget;
		}
		else
		{
			result = CreateVectorRenderTargetArea();
		}
		return (IRenderTarget)result;
	}

	public abstract IRasterRenderTarget CreateRasterRenderTargetArea();

	public abstract IVectorRenderTarget CreateVectorRenderTargetArea();

	public void Invalidate()
	{
		ClearAllRegionChildren();
		RenderAll();
	}

	private void AddItemToRegionChildren(object item)
	{
		item.GuardParam("item").NotNull();
		if (item is IRenderable renderable)
		{
			IRenderTarget renderTarget = CreateRenderTarget();
			RegionChildren.Add((IRegionChild)renderTarget);
			RendererInvalidatedListener.Add(renderable);
			RenderTargetHelper.RenderInDrawCycle(renderable, new RenderArgs(renderTarget));
		}
		else
		{
			RegionChildren.AddElement(item.AssertType<UIElement>(new string[0]));
		}
	}

	private void RendererInvalidated(object sender, RenderInvalidatedEventArgs e)
	{
		IRenderable item = sender.AssertType<IRenderable>(new string[0]);
		int num = RendererCollection.IndexOf(item);
		if (num >= 0)
		{
			RegionChildren[num].AssertType<IRenderTarget>(new string[0]);
			Redraw(num);
		}
	}

	protected void Redraw(int index)
	{
		IRenderTarget renderTarget = RegionChildren[index].AssertType<IRenderTarget>(new string[0]);
		IRenderable renderer = RendererCollection[index].AssertType<IRenderable>(new string[0]);
		RenderTargetHelper.RenderInDrawCycle(renderer, new RenderArgs(renderTarget));
	}

	private void ClearAllRegionChildren()
	{
		foreach (IRegionChild regionChild in RegionChildren)
		{
			if (regionChild is IRenderTarget renderTarget)
			{
				RenderTargetHelper.ClearVisuals(new RenderArgs(renderTarget));
			}
			if (regionChild is UIElementHost uIElementHost)
			{
				uIElementHost.Child = null;
			}
		}
		RegionChildren.Clear();
		ClearEventHandlersOnChildren(RendererCollection);
	}

	private void ClearEventHandlersOnChildren(IEnumerable<object> children)
	{
		children.OfType<IRenderable>().ForEach(RendererInvalidatedListener.Remove);
	}

	private void RenderAll()
	{
		foreach (object item in RendererCollection)
		{
			AddItemToRegionChildren(item);
		}
	}
}
