using System.Windows.Controls;

namespace NationalInstruments.Controls.Primitives;

public interface ICartesianAxis : IScale
{
	Orientation Orientation { get; set; }

	RelativeLocation Location { get; set; }
}
