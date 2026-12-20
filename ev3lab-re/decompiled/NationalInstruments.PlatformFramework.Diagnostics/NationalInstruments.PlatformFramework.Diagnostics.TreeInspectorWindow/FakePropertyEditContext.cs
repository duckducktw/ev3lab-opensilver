using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

public class FakePropertyEditContext : IPropertyEditContext
{
	public void BeginEdit()
	{
	}

	public void Commit()
	{
	}

	public void Cancel()
	{
	}

	public void Rollback()
	{
	}

	public bool CanBatch(IPropertyEdit edit)
	{
		return true;
	}
}
