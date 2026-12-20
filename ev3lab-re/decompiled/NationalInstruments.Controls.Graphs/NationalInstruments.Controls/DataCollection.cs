using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public sealed class DataCollection : NotifyingCollection<object>
{
	private readonly ScopedFlag _respondingToDataSourceChange;

	private object _dataSource;

	public override object this[int index]
	{
		get
		{
			if (index < Count)
			{
				return base[index];
			}
			return null;
		}
		set
		{
			int num = index - Count + 1;
			if (num > 0)
			{
				object[] array = new object[num];
				array[num - 1] = value;
				ChangeItems(Count, 0, array);
			}
			else
			{
				base[index] = value;
			}
		}
	}

	private bool UsingDataSource => _dataSource != null;

	protected override bool ChangeItemsCore(int index, int removeCount, object[] newItems)
	{
		NIValidation.GuardCondition(!UsingDataSource || _respondingToDataSourceChange.IsSet, "DataCollection cannot be changed while using a DataSource.", new object[0]);
		bool flag = newItems.Length == removeCount;
		int num = 0;
		while (flag && num < newItems.Length)
		{
			flag = newItems[num] == null && this[index + num] == null;
			num++;
		}
		if (!flag)
		{
			return base.ChangeItemsCore(index, removeCount, newItems);
		}
		return false;
	}

	internal DataCollection()
	{
		_respondingToDataSourceChange = new ScopedFlag(((object)this).GetType().Name + " Responding To Data Source Change");
	}

	internal void SetDataSource(object newDataSource, DataProcessorBase dataProcessor)
	{
		NIValidation.GuardCondition(UsingDataSource || Count == 0, "DataCollection cannot use DataSource when existing data is present.", new object[0]);
		_dataSource = newDataSource;
		IEnumerable<object> plotSources;
		if (UsingDataSource)
		{
			plotSources = dataProcessor.SplitDataSource(newDataSource);
		}
		else
		{
			dataProcessor.ClearDataSource();
			plotSources = Default<object>.EmptyArray;
		}
		UpdateData(plotSources);
	}

	internal void OnDataSourceChanged(IEnumerable<object> plotSources)
	{
		NIValidation.GuardCondition(UsingDataSource, "DataCollection cannot receive changes DataSource changes when DataSource is not in use.", new object[0]);
		UpdateData(plotSources);
	}

	private void UpdateData(IEnumerable<object> plotSources)
	{
		plotSources.GuardParam("plotSources").NotNull();
		foreach (DataReference item in this.OfType<DataReference>())
		{
			item.ClearData();
		}
		using (_respondingToDataSourceChange.SetFlag())
		{
			ReplaceAll(plotSources);
		}
	}
}
