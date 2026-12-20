namespace NationalInstruments.X3.Base.View;

public interface IGraphProgrammingWindow
{
	void ShowGraphProgramming();

	void HideGraphProgramming();

	void SetGraphProgrammingDocument(string fileName);

	void SetGraphProgrammingSheetVisibility(bool isVisible);
}
