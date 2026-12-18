public class LobbyInfo
{
	public string Name;

	public LobbyType Type;

	public int UserCount;

	public int GameCount;

	public LobbyInfo(string name, byte type, int users, int games)
	{
		Name = name;
		Type = (LobbyType)type;
		UserCount = users;
		GameCount = games;
	}

	public override bool Equals(object obj)
	{
		LobbyInfo lobbyInfo = obj as LobbyInfo;
		return lobbyInfo != null && lobbyInfo.Type == Type && lobbyInfo.Name.Equals(Name);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();   // CS0659: the inherited hash, as before (2026-11-18)
	}

	public override string ToString()
	{
		return string.Format("{0}({1})): {2} users {3} games", (!string.IsNullOrEmpty(Name)) ? Name : "default lobby", (byte)Type, UserCount, GameCount);
	}
}
