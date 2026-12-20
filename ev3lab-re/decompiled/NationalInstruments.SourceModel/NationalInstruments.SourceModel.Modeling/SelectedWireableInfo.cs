using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
public class SelectedWireableInfo
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public Wireable Wireable { get; private set; }

	public Rect BoundsInRoot
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public string NewWireableId { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	public SelectedWireableInfo(Wireable wireable, Rect boundsInRoot)
		: this(wireable, boundsInRoot, wireable.Identifier)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public SelectedWireableInfo(Wireable wireable, Rect boundsInRoot, string newWireableId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Wireable = wireable;
		BoundsInRoot = boundsInRoot;
		NewWireableId = newWireableId;
	}
}
