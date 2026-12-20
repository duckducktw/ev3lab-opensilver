using System.Windows.Controls;
using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Internal;

internal interface IRenderTargetOwner
{
	Control Owner { get; }

	void RedrawTarget(IRenderTarget target);
}
