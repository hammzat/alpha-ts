using System.Runtime.Serialization;

namespace EFT_Launcher;

[DataContract]
internal class Login
{
	[DataMember]
	public string email;

	[DataMember]
	public string password;

	[DataMember]
	public bool toggle;
}
