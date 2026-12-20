namespace NationalInstruments.SourceModel.SilverlightSupport;

public interface IFreezable
{
	bool IsSealed { get; }

	bool IsFrozen { get; }
}
