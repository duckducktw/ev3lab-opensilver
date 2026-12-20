using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class BuddyProperties
{
	public BuddyReferenceDictionaryWrapper BuddyReferences { get; set; }

	public string BuddyOwner { get; set; }

	public bool BuddyVisible { get; set; }

	public bool BuddyLocked { get; set; }

	public Point BuddyOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
