using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls.Internal;

[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "Not needed")]
internal enum AnnotationDraggable
{
	Target = 1,
	Caption
}
