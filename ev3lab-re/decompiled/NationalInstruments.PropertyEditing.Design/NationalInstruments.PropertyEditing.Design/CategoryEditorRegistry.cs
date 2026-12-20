using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(CategoryEditorRegistry))]
public class CategoryEditorRegistry
{
	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<CategoryEditor, ICategoryEditorMetadataView>> CategoryEditors { get; set; }

	public IEnumerable<CategoryEditor> GetCategoryEditorsForCategory(Category category)
	{
		return from editor in CategoryEditors
			where editor.Metadata.TargetCategory == category.CategoryName
			select editor.Value;
	}
}
