using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Shell;

public interface IHostedDocumentEditor : IDisposable
{
	FrameworkElement Editor { get; }

	Document Document { get; }

	bool SilentClose { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "preclose", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Preclose", Justification = "TODO")]
	bool Preclose(SaveComplete precloseComplete);

	void Close();
}
