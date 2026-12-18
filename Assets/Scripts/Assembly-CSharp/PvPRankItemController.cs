using Glu.Plugins.ASocial;
using UnityEngine;

public class PvPRankItemController : MonoBehaviour
{
	private Transform _trans;

	public SpriteBase _bg;

	public SpriteText _score;

	public SpriteText _rank;

	public GameObject _name;

	public SpriteText _failText;

	private void Awake()
	{
		_trans = base.transform;
	}

	public void setPosition(Vector3 v)
	{
		_trans.localPosition = new Vector3(v.x, v.y, v.z);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public float getHeight()
	{
		return _bg.height;
	}

	public void setScore(int score)
	{
		_score.Text = score + string.Empty;
	}

	public void setMaterial(Material mat)
	{
		_name.GetComponent<Renderer>().material = mat;
	}

	public void setRank(int rank, bool fillName = false, bool allTimeRank = false)
	{
		_rank.Text = "#" + rank;
		if (fillName)
		{
			int num = ((!allTimeRank) ? PvPManager.Instance.Rank : PvPManager.Instance.AllTimeRank);
			if (rank - 1 != num)
			{
				_failText.Text = LanguageTextManager.GetString("IDS_PLAYER_ANDROID") + rank;
			}
			else if (!string.IsNullOrEmpty(PlayGameServices.GetDisplayName()))
			{
				_failText.Text = PlayGameServices.GetDisplayName();
			}
			else
			{
				_failText.Text = LanguageTextManager.GetString("IDS_PLAYER_ANDROID") + rank;
			}
		}
	}
}
