using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IContentPresenterProvider
{
	void Initialize(XamlElement ownerModel);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	FrameworkElement CreateEditingPresenter(FrameworkElement proxiedElement);
}
