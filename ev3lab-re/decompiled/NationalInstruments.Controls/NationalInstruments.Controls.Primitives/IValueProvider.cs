using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls.Primitives;

public interface IValueProvider
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Method can create a new object each time it is called.")]
	object GetValueInstance();
}
