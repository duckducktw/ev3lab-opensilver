using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public abstract class PlotRenderer : DependencyObject, IRenderable, IFreezable
{
	private static RelativeDataCollection _defaultLegendData;

	private EventHandler<RenderInvalidatedEventArgs> _privateBackingFieldForEvent_Invalidated;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	public abstract SupportedRenderModes SupportedRenderModes { get; }

	internal static RelativeDataCollection DefaultLegendData
	{
		get
		{
			if (_defaultLegendData == null)
			{
				_defaultLegendData = new RelativeDataCollection(new double[3] { 0.0, 0.5, 1.0 }.ToBuffer(), new double[3] { 0.0, 1.0, 0.5 }.ToBuffer());
			}
			return _defaultLegendData;
		}
	}

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	public event EventHandler<RenderInvalidatedEventArgs> Invalidated
	{
		add
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RenderInvalidatedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_Invalidated, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RenderInvalidatedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_Invalidated, value);
		}
	}

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public abstract DataRequirements GetDataRequirements();

	public void Render(RenderArgs renderArgs)
	{
		renderArgs.GuardParam("renderArgs").NotNull();
		if (renderArgs is LegendRenderArgs renderArgs2)
		{
			RenderLegendCore(renderArgs2);
			return;
		}
		PlotRenderArgs value = renderArgs.GuardParam("renderArgs").Is<PlotRenderArgs>().Value;
		foreach (Buffer<double> relativeDatum in value.RelativeData)
		{
			if (((IIndicateDisposed)relativeDatum).IsDisposed)
			{
				return;
			}
		}
		RenderGraphCore(value);
	}

	protected abstract void RenderGraphCore(PlotRenderArgs renderArgs);

	protected abstract void RenderLegendCore(LegendRenderArgs renderArgs);

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "e", Justification = "TODO")]
	protected static void OnVisualPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		sender.AssertType<PlotRenderer>(new string[0]).OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "e", Justification = "In WPF this is a standard dependency property changed event handler")]
	protected static void OnPositionalPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		sender.AssertType<PlotRenderer>(new string[0]).OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	internal static void OnNullableBoundVisualPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		bool flag = e.OldValue == null;
		bool flag2 = e.NewValue == null;
		if (flag != flag2)
		{
			sender.AssertType<PlotRenderer>(new string[0]).OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
		}
	}

	protected virtual void OnInvalidated(RenderInvalidatedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<RenderInvalidatedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Invalidated, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Implemented as part of SL Freezable pattern.")]
	protected virtual void FreezeProperties()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	protected void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}
}
