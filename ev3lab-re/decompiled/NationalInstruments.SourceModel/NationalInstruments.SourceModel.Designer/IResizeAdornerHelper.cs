using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface IResizeAdornerHelper : IAsyncTransactionCreator
{
	void StartDrag(ResizeDirection direction, Point currentPosition);

	void DoDragDelta(Point mousePosition, ResizeDirection direction, Point currentPosition, double minWidth, double minHeight);
}
