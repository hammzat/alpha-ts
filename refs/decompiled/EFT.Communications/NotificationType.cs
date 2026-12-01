namespace EFT.Communications;

public enum NotificationType
{
	[_E065("ping")]
	Ping,
	[_E065("channel_deleted")]
	Channel_Deleted,
	[_E065("trader_supply")]
	Trader_Supply,
	[_E065("groupMatchInviteAccept")]
	GroupMatchInviteAccept,
	[_E065("groupMatchInviteDecline")]
	GroupMatchInviteDecline,
	[_E065("groupMatchWasRemoved")]
	GroupMatchWasRemoved,
	[_E065("groupMatchNowYouLeader")]
	GroupMatchNowYouLeader,
	[_E065("groupMatchUserLeave")]
	GroupMatchUserLeave,
	[_E065("groupMaxCountReached")]
	GroupMaxCountReached,
	[_E065("groupMatchStartGame")]
	GroupMatchStartGame
}
