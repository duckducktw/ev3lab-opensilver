using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.NiDotComServices;

public class UserDetails
{
	public static readonly UserDetails Default = new UserDetails(string.Empty);

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Username", Justification = "TODO")]
	public string Username { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "username", Justification = "TODO")]
	public UserDetails(string username)
	{
		Username = username;
	}
}
