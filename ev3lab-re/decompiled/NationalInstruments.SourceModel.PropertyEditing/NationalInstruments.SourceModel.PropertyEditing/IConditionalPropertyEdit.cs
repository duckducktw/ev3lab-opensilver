using System.Collections.Generic;

namespace NationalInstruments.SourceModel.PropertyEditing;

public interface IConditionalPropertyEdit
{
	bool ShouldPropertyEdit(IEnumerable<IPropertyEdit> selectedItems);
}
