using System.Collections.Generic;

namespace NationalInstruments.X3.LauncherShared;

public class BatchUpdateMenuItemRequest : LauncherRequest
{
	public List<UpdateMenuItem> Updates { get; set; }
}
