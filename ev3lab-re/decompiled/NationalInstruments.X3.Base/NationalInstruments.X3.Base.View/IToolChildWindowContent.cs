namespace NationalInstruments.X3.Base.View;

public interface IToolChildWindowContent
{
	ModalityState ModalityState { get; }

	void SetupContent(ToolChildWindow childWindow);
}
