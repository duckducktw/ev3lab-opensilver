using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogModelCollectionChangedEventArgs : EventArgs
{
	public string ID { get; set; }

	public DatalogModelCollectionChangedAction Action { get; set; }

	public int Index { get; set; }

	public Point DataPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public List<double> DataPointIndices { get; set; }

	public List<double> DataPointValues { get; set; }

	public DatalogModelCollectionChangedEventArgs(DatalogModelCollectionChangedAction action, string id)
	{
		ID = id;
		Action = action;
	}
}
