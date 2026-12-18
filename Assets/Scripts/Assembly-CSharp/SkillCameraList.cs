using UnityEngine;

public class SkillCameraList : ScriptableObject
{
	public SkillCamera[] _skillCameraList;

	private void OnEnable()
	{
	}

	public int AddSkillCamera()
	{
		SkillCamera[] array = ((_skillCameraList != null) ? new SkillCamera[_skillCameraList.Length + 1] : new SkillCamera[1]);
		int num = 0;
		while (_skillCameraList != null && num < _skillCameraList.Length)
		{
			array[num] = _skillCameraList[num];
			num++;
		}
		array[array.Length - 1] = new SkillCamera();
		array[array.Length - 1]._cameraName = "NewSkillCamera";
		array[array.Length - 1]._horizontalRotation = 0f;
		array[array.Length - 1]._verticalRotation = 0f;
		array[array.Length - 1]._radius = 0f;
		array[array.Length - 1]._fieldOfView = 0f;
		_skillCameraList = array;
		return array.Length - 1;
	}

	public int GetIndex(string name)
	{
		if (_skillCameraList != null)
		{
			for (int i = 0; i < _skillCameraList.Length; i++)
			{
				if (_skillCameraList[i]._cameraName == name)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public SkillCamera GetSkillCamera(int index)
	{
		if (_skillCameraList != null && index >= 0 && index < _skillCameraList.Length)
		{
			return _skillCameraList[index];
		}
		return null;
	}

	public SkillCamera GetSkillCamera(string name)
	{
		return GetSkillCamera(GetIndex(name));
	}
}
