using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.PropertyEditing.Design;

public interface IPropertyEditorIconRegistry
{
	ImageSource DefaultImage { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
	ImageSource MultiTypeImage { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	ImageSource GetImageForType(Type t);
}
