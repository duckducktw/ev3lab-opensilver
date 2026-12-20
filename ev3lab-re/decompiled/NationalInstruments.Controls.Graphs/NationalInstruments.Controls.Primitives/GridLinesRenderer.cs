using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class GridLinesRenderer<TData> : DependencyObject, IRenderable
{
	private readonly RenderTargetOptions _privateBackingFieldForProperty_Options;

	private readonly IDataMapper<TData> _privateBackingFieldForProperty_DataMapper;

	private readonly bool _privateBackingFieldForProperty_DrawMinimumGridLine;

	private readonly bool _privateBackingFieldForProperty_DrawMaximumGridLine;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty AxisOrientationProperty;

	private NotifyingCollection<TData> _privateBackingFieldForProperty_Subdivisions;

	private EventHandler<RenderInvalidatedEventArgs> _privateBackingFieldForEvent_Invalidated;

	public RenderTargetOptions Options => _privateBackingFieldForProperty_Options;

	public IDataMapper<TData> DataMapper => _privateBackingFieldForProperty_DataMapper;

	public bool DrawMinimumGridLine => _privateBackingFieldForProperty_DrawMinimumGridLine;

	public bool DrawMaximumGridLine => _privateBackingFieldForProperty_DrawMaximumGridLine;

	public Orientation AxisOrientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(AxisOrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(AxisOrientationProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "By design")]
	public NotifyingCollection<TData> Subdivisions
	{
		get
		{
			return _privateBackingFieldForProperty_Subdivisions;
		}
		set
		{
			if (!EqualityComparer<NotifyingCollection<TData>>.Default.Equals(_privateBackingFieldForProperty_Subdivisions, value))
			{
				NotifyingCollection<TData> privateBackingFieldForProperty_Subdivisions = _privateBackingFieldForProperty_Subdivisions;
				_privateBackingFieldForProperty_Subdivisions = value;
				SubdivisionsChanged(privateBackingFieldForProperty_Subdivisions);
			}
		}
	}

	public SupportedRenderModes SupportedRenderModes => SupportedRenderModes.VectorAndRaster;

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

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static GridLinesRenderer()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		AxisOrientationProperty = DependencyProperty.Register("AxisOrientation", typeof(Orientation), typeof(GridLinesRenderer<TData>), new PropertyMetadata((object)(Orientation)0, (PropertyChangedCallback)AxisOrientationChangedShim));
	}

	public GridLinesRenderer(RenderTargetOptions options, IDataMapper<TData> dataMapper, bool drawMinimumGridLine, bool drawMaximumGridLine)
	{
		options.GuardParam("options").NotNull();
		dataMapper.GuardParam("dataMapper").NotNull();
		_privateBackingFieldForProperty_Options = options;
		_privateBackingFieldForProperty_DataMapper = dataMapper;
		_privateBackingFieldForProperty_DrawMinimumGridLine = drawMinimumGridLine;
		_privateBackingFieldForProperty_DrawMaximumGridLine = drawMaximumGridLine;
		LayeredGraph.SetPosition((DependencyObject)(object)this, GraphLayerPosition.BelowPlots);
	}

	private static void AxisOrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GridLinesRenderer<TData> gridLinesRenderer = (GridLinesRenderer<TData>)(object)d;
		gridLinesRenderer.OnAxisOrientationChanged();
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

	public virtual void Render(RenderArgs renderArgs)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		renderArgs.GuardParam("renderArgs").NotNull();
		IDataMapper<TData> dataMapper = DataMapper;
		NotifyingCollection<TData> subdivisions = Subdivisions;
		if (dataMapper == null || subdivisions == null)
		{
			return;
		}
		Orientation orientation = (((int)AxisOrientation != 1) ? Orientation.Vertical : Orientation.Horizontal);
		for (int i = 0; i < subdivisions.Count; i++)
		{
			if ((i != 0 || DrawMinimumGridLine) && (i != subdivisions.Count - 1 || DrawMaximumGridLine))
			{
				double relativeValue = dataMapper.Map(subdivisions[i]);
				renderArgs.RenderTarget.DrawConstantLine(Options, orientation, relativeValue);
			}
		}
	}

	private void OnAxisOrientationChanged()
	{
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void SubdivisionsChanged(NotifyingCollection<TData> oldValue)
	{
		if (oldValue != null)
		{
			oldValue.CollectionChanging -= OnSubdivisionsCollectionChanging;
		}
		NotifyingCollection<TData> subdivisions = Subdivisions;
		if (subdivisions != null)
		{
			subdivisions.CollectionChanging += OnSubdivisionsCollectionChanging;
		}
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void OnSubdivisionsCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.AddChangeCompleteCallback(() =>
		{
			OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
		});
	}

	private void OnDrawMinimumGridLineChanged()
	{
		OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
	}

	private void OnDrawMaximumGridLineChanged()
	{
		OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
	}
}
