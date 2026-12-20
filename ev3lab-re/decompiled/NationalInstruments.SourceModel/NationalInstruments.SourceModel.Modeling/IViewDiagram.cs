using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IViewDiagram : IViewConnectable, IViewElement
{
	Diagram PointToVisibleDiagram(Point point);
}
