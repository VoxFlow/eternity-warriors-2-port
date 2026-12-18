public class GameCenterQueue
{
	public string[] _ids;

	public bool _isLoadPhoto;

	public int _id;

	public GameCenterQueue(string[] ids, bool isLoadPhoto, int id)
	{
		_ids = ids;
		_isLoadPhoto = isLoadPhoto;
		_id = id;
	}
}
