using System.Windows;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public interface IDesignerItem
{
	Element Model { get; }

	IElementViewModel ViewModel { get; }

	FrameworkElement View { get; }

	T QueryService<T>() where T : class;
}
