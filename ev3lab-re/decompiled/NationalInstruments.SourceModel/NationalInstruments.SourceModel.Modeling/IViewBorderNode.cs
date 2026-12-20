namespace NationalInstruments.SourceModel.Modeling;

public interface IViewBorderNode : IViewNode, IViewConnectable, IViewElement
{
	BorderNodeDocking Docking { get; set; }
}
