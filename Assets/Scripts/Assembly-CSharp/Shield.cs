using System.Collections;
using UnityEngine;

public class Shield : MonoBehaviour
{
	public float _scale;

	public float _scaleSpeed;

	private Vector3 _finalScale;

	private bool _isEnable;

	[HideInInspector]
	public Transform thisTransform;

	public GameObject shieldPreb;

	private Transform shieldTransform;

	private void Start()
	{
		thisTransform = base.transform;
		_finalScale = Vector3.one * _scale;
	}

	private void Update()
	{
	}

	public void Show()
	{
		GameObject gameObject = GameManager.Instance.InstanceObjectLocal(shieldPreb, thisTransform.position, Quaternion.identity);
		shieldTransform = gameObject.transform;
		StartCoroutine(HandleOpen());
	}

	private IEnumerator HandleOpen()
	{
		shieldTransform.localScale = Vector3.zero;
		float scale = 0f;
		Vector3 scaleVec = Vector3.zero;
		while (scale < _scale && _scale - scale > 0.01f)
		{
			scale = Mathf.Lerp(scale, _scale, _scaleSpeed * Time.deltaTime);
			scaleVec.Set(scale, scale, scale);
			shieldTransform.localScale = scaleVec;
			yield return null;
		}
		shieldTransform.localScale.Scale(_finalScale);
	}

	public void Hide()
	{
		StopAllCoroutines();
		StartCoroutine(HandleHide());
	}

	private IEnumerator HandleHide()
	{
		if (shieldTransform != null)
		{
			shieldTransform.localScale.Scale(_finalScale);
			float scale = _scale;
			Vector3 scaleVec = Vector3.zero;
			while (scale > 0.01f)
			{
				scale = Mathf.Lerp(scale, 0f, _scaleSpeed * Time.deltaTime);
				scaleVec.Set(scale, scale, scale);
				shieldTransform.localScale = scaleVec;
				yield return null;
			}
			GameManager.Instance.DestoryObject(shieldTransform.gameObject);
		}
	}
}
