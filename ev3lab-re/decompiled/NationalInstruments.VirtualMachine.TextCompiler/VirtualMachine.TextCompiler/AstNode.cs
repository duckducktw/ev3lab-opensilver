using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace VirtualMachine.TextCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class AstNode
{
	public Token Op { get; set; }

	public IList<AstNode> Children { get; private set; }

	public AstNode(Token token)
	{
		Op = token;
		Children = new List<AstNode>();
	}

	public AstNode(Token token, AstNode input1)
		: this(token)
	{
		Children.Add(input1);
	}

	public AstNode(Token token, AstNode input1, AstNode input2)
		: this(token, input1)
	{
		Children.Add(input2);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Op.Value);
		if (Op.TokenType == TokenType.Op)
		{
			bool flag = true;
			stringBuilder.Append("(");
			foreach (AstNode child in Children)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				else
				{
					flag = false;
				}
				stringBuilder.Append(child.ToString());
			}
			stringBuilder.Append(")");
		}
		return stringBuilder.ToString();
	}
}
