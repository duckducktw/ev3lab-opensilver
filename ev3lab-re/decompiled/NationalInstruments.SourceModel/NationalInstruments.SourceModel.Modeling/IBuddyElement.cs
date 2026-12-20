using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IBuddyElement
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	ICollection<Element> GetBuddyElementList();

	void AddBuddyElement(Element element, string buddyType);

	bool HasBuddy(string buddyType);

	Element GetBuddyElement(string buddyType);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	Element GetOwnerElement();

	void SetOwnerElement(Element owner);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	bool GetBuddyElementVisible();

	void SetBuddyElementVisible(bool visible);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	bool GetBuddyElementLocked();

	void SetBuddyElementLocked(bool locked);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	Point GetBuddyElementOffset();

	void SetBuddyElementOffset(Point offset);
}
