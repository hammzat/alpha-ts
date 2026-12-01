using System.Runtime.Serialization;

namespace EFT_Launcher;

[DataContract]
internal class LoginRequestData
{
	[DataMember]
	public string email;

	[DataMember]
	public string pass;
}
