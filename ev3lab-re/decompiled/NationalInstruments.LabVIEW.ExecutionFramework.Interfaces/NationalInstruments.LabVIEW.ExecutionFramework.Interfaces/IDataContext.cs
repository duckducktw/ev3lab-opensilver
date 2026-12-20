using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public interface IDataContext
{
	string Name { get; }

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "This cannot be an event, it is a method that gets called by the user interface thread.")]
	void FireDataContextChangedEvents();
}
