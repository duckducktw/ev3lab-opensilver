using System.ComponentModel;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.X3.Base;

public interface ITopLevelProjectProvider : INotifyPropertyChanged
{
	Project ActiveProject { get; }

	X3ProjectInstance ActiveX3ProjectInstance { get; }

	T GetActiveX3ProjectInstanceExportedValue<T>();
}
