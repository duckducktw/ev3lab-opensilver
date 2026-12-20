using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Threading;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Storage;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class OpenReadStreamQueueItem
{
	internal string Name { get; set; }

	internal Dispatcher Dispatcher { get; set; }

	internal OpenStreamComplete OpenComplete { get; set; }

	internal OpenReadStreamQueueItem(string name, Dispatcher dispatcher, OpenStreamComplete openComplete)
	{
		Name = name;
		Dispatcher = dispatcher;
		OpenComplete = openComplete;
	}

	internal void Post(Stream stream, Exception e)
	{
		if (OpenComplete == null)
		{
			return;
		}
		if (Dispatcher != null)
		{
			Dispatcher.PlatformBeginInvokeBackground(() =>
			{
				OpenComplete(stream, e);
			});
		}
		else
		{
			OpenComplete(stream, e);
		}
	}
}
