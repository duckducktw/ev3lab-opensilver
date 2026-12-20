using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows.Media;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[Library("VI\\.Lib")]
public static class BrushHelpers
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "g", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "a", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed", Justification = "Thisisintentional")]
	[Parameter("color")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "r", Justification = "TODO")]
	[VirtualInstrument("Create\\ Color")]
	public static SolidColorBrush CreateSolidColorBrush(byte r, byte g, byte b, [Parameter("a (255)")] byte a = byte.MaxValue)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Color color = Color.FromArgb(a, r, g, b);
		ManualResetEvent handle = new ManualResetEvent(initialState: false);
		SolidColorBrush brush = null;
		ExecutionHelper.UIDispatcher.BeginInvoke((Action)(() =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			brush = new SolidColorBrush(color);
			handle.Set();
		}));
		handle.WaitOne();
		return brush;
	}
}
