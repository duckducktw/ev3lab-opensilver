using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Base.View.Popup;

public interface ICreatePopup<T>
{
	ITransactionManager TransactionManager { get; }

	FrameworkElement ClickableUIElement { get; }

	FrameworkElement PositioningUIElement { get; }

	bool CanBeConfigured { get; }

	bool OnDiagramCanvas { get; }

	T GetCurrentValue();

	void SetConfiguredValue(T configuredValue);

	void OnMouseEnter();

	void OnMouseLeave();

	void OnMouseLeftButtonDown();
}
