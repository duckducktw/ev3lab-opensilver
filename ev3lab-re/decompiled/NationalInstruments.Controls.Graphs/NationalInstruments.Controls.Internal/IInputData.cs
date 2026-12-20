using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Internal;

internal interface IInputData
{
	IBuffer GetData();

	AddDataInfo? AddData(double relativeValue, PlotAreaMouseAction mouseAction, AddDataInfo? insertionIndex);

	void InitializeData(IBuffer data);
}
