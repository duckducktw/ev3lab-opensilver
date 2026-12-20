using System;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public interface IDocumentEditControlInfo
{
	string Name { get; }

	ImageSource LargeImage { get; }

	ImageSource MediumImage { get; }

	ImageSource SmallImage { get; }

	bool PrincipalEditor { get; }

	Document Document { get; }

	IDocumentEditControlInfo NextLevelOfDetailEditor { get; }

	object DataContext { get; }

	Type EditorType { get; }

	string RibbonTabName { get; }

	DocumentEditControl CreateEditor();

	bool EditsModelElement(Element element);
}
