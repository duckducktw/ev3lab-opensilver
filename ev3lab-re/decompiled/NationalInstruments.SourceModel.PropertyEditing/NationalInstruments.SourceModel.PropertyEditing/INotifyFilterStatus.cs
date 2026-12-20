using System;

namespace NationalInstruments.SourceModel.PropertyEditing;

public interface INotifyFilterStatus
{
	event EventHandler StatusChanged;
}
