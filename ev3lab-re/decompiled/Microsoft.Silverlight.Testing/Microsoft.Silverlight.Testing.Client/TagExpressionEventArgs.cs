using System;

namespace Microsoft.Silverlight.Testing.Client;

public class TagExpressionEventArgs : EventArgs
{
	public string TagExpression { get; private set; }

	public bool HasTagExpression => string.IsNullOrEmpty(TagExpression);

	public TagExpressionEventArgs(string tagExpression)
	{
		TagExpression = tagExpression;
	}
}
