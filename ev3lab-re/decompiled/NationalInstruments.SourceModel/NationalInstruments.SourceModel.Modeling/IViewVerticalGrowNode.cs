namespace NationalInstruments.SourceModel.Modeling;

public interface IViewVerticalGrowNode : IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	double VerticalChunkHeight { get; }

	double TopMargin { get; }

	double BottomMargin { get; }
}
