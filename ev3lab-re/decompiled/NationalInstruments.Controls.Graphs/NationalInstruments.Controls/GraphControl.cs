using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
[DefaultProperty("DataSource")]
public abstract class GraphControl : InitializingControl, IGraphBase
{
	private const string LogCategory = "Graph Control";

	private Dictionary<int, object> _delayedChangedData;

	private readonly DataProcessorBase _privateBackingFieldForProperty_DataProcessor;

	private readonly DataCollection _privateBackingFieldForProperty_Data;

	public static readonly DependencyProperty DataSourceProperty;

	private EventHandler<DataProcessedEventArgs> _privateBackingFieldForEvent_DataProcessed;

	protected DataProcessorBase DataProcessor => _privateBackingFieldForProperty_DataProcessor;

	public DataCollection Data => _privateBackingFieldForProperty_Data;

	[Category("Value")]
	public object DataSource
	{
		get
		{
			return ((DependencyObject)this).GetValue(DataSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DataSourceProperty, value);
		}
	}

	public event EventHandler<DataProcessedEventArgs> DataProcessed
	{
		add
		{
			_privateBackingFieldForEvent_DataProcessed = (EventHandler<DataProcessedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_DataProcessed, value);
		}
		remove
		{
			_privateBackingFieldForEvent_DataProcessed = (EventHandler<DataProcessedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_DataProcessed, value);
		}
	}

	public void Refresh()
	{
		if (!DataProcessor.IsProcessingData)
		{
			object dataSource = DataSource;
			if (dataSource != null)
			{
				Data.SetDataSource(dataSource, DataProcessor);
				return;
			}
			int[] plotIndices = Enumerable.Range(0, Data.Count).ToArray();
			ReprocessData(plotIndices);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "BeginInit", Justification = "TODO")]
	public override void BeginInit()
	{
		base.BeginInit();
		if (_delayedChangedData == null)
		{
			Log.Info("Graph Control", "BeginInit: delaying processing of Data updates.");
			_delayedChangedData = new Dictionary<int, object>();
		}
		else
		{
			Log.Warning("Graph Control", "BeginInit: called more than once.");
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "EndInit", Justification = "TODO")]
	public override void EndInit()
	{
		base.EndInit();
		if (_delayedChangedData != null)
		{
			Dictionary<int, object> delayedChangedData = _delayedChangedData;
			_delayedChangedData = null;
			Log.Info("Graph Control", "EndInit: processing {0} delayed Data updates.", delayedChangedData.Count);
			ProcessData(delayedChangedData);
		}
		else
		{
			Log.Warning("Graph Control", "EndInit: called more than once.");
		}
	}

	public override string ToString()
	{
		return "{0}: Data={1}".FormatWithCurrentCulture(((object)this).GetType().GetDisplayName(), Data.Count);
	}

	protected abstract void PrepareForData(int plotIndex);

	protected virtual void OnDataSourceChanged()
	{
		object dataSource = DataSource;
		Log.Info("Graph Control", "Received new data source '{0}'.", dataSource);
		Data.SetDataSource(dataSource, DataProcessor);
	}

	protected virtual void OnGraphChildrenChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		OnGraphChildrenCollectionChangingCore(this, sender, e);
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Indices", Justification = "TODO")]
	protected bool RemapData(ICollection<int> plotIndices)
	{
		Log.Info("Graph Control", "Remapping existing data for {0} out of {1} plots.", plotIndices.Count, Data.Count);
		return DataProcessor.RemapData(plotIndices);
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Indices", Justification = "TODO")]
	protected void ReprocessData(ICollection<int> plotIndices)
	{
		Log.Info("Graph Control", "Reprocessing data for {0} out of {1} plots.", plotIndices.Count, Data.Count);
		Dictionary<int, object> changedData = plotIndices.ToDictionary((int i) => i, (int i) => Data.ElementAtOrDefault(i));
		ProcessData(changedData);
	}

	private static void InitializeType()
	{
		DataTypeDescriptors.ExamineAssembly(typeof(GraphControl).Assembly);
	}

	private void InitializeInstance()
	{
		Data.CollectionChanging += OnDataCollectionChanging;
		DataProcessor.Owner = this;
	}

	internal static void OnGraphChildrenCollectionChanging(IGraphBase parent, object sender, NotifyCollectionChangingEventArgs e)
	{
		if (parent is GraphControl graphControl)
		{
			graphControl.OnGraphChildrenChanging(sender, e);
		}
		else
		{
			OnGraphChildrenCollectionChangingCore(parent, sender, e);
		}
	}

	private static void OnGraphChildrenCollectionChangingCore(IGraphBase parent, object sender, NotifyCollectionChangingEventArgs e)
	{
		IEnumerable collection = sender.GuardParam("sender").NotNull().Is<IEnumerable>()
			.Value;
		e.GuardParam("e").NotNull();
		Log.Info("Graph Control", "Processing graph child collection change event: {0}", e);
		try
		{
			foreach (object oldItem in e.OldItems)
			{
				if (Proxy.TryUnwrapTo<IGraphChild>(oldItem, out var result))
				{
					Log.Verbose("Graph Control", "Unregistering graph child: {0}", result);
					result.UnregisterParent(parent);
				}
			}
			foreach (object newItem in e.NewItems)
			{
				if (Proxy.TryUnwrapTo<IGraphChild>(newItem, out var result2))
				{
					Log.Verbose("Graph Control", "Registering new graph child: {0}", result2);
					result2.RegisterParent(parent);
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error("Graph Control", exception);
			throw;
		}
		e.AddChangeCompleteCallback(() =>
		{
			foreach (object item in collection)
			{
				if (Proxy.TryUnwrapTo<IGraphChild>(item, out var result3))
				{
					Log.Verbose("Graph Control", "Initializing graph child: {0}", result3);
					result3.Initialize();
				}
			}
		});
	}

	private void OnDataCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		Log.Info("Graph Control", "Processing Data collection change event at {0} with {1} old items and {2} new items.", Math.Max(e.StartingIndex, e.StartingIndex), e.OldItems.Count, e.NewItems.Count);
		Dictionary<int, object> changedData = _delayedChangedData ?? new Dictionary<int, object>();
		int num = e.StartingIndex + e.NewItems.Count - 1;
		for (int i = 0; i < e.OldItems.Count; i++)
		{
			int num2 = e.StartingIndex + i;
			if (num2 < e.StartingIndex || num2 > num)
			{
				Log.Verbose("Graph Control", "Clearing data for plot {0}.", num2);
				changedData.Add(num2, null);
			}
		}
		for (int j = 0; j < e.NewItems.Count; j++)
		{
			object obj = e.NewItems[j];
			int num3 = e.StartingIndex + j;
			Log.Verbose("Graph Control", "Updating data for plot {0} to '{1}'.", num3, obj);
			PrepareForData(num3);
			changedData.Add(num3, obj);
		}
		if (_delayedChangedData == null)
		{
			e.AddChangeCompleteCallback(() =>
			{
				ProcessData(changedData);
			});
		}
	}

	private void ProcessData(IDictionary<int, object> changedData)
	{
		Log.Verbose("Graph Control", "Processing {0} Data updates.", changedData.Count);
		DataProcessor.ProcessData(changedData);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static GraphControl()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(GraphControl), new PropertyMetadata((object)null, (PropertyChangedCallback)DataSourceChangedShim));
		InitializeType();
	}

	protected GraphControl(DataProcessorBase dataProcessor)
	{
		dataProcessor.GuardParam("dataProcessor").NotNull();
		_privateBackingFieldForProperty_DataProcessor = dataProcessor;
		_privateBackingFieldForProperty_Data = new DataCollection();
		((Control)this).IsTabStop = false;
		InitializeInstance();
	}

	private static void DataSourceChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GraphControl graphControl = (GraphControl)(object)d;
		graphControl.OnDataSourceChanged();
	}

	protected virtual void OnDataProcessed(DataProcessedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<DataProcessedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_DataProcessed, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
