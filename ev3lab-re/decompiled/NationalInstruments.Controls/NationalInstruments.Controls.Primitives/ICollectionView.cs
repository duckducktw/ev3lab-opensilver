using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls.Primitives;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Matches WPF type name.")]
public interface ICollectionView : IEnumerable, INotifyCollectionChanged
{
}
