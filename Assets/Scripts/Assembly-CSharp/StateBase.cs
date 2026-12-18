using UnityEngine;

public class StateBase : MonoBehaviour
{
	public StateCodeInfo[] _stateCodeInfo;

	public void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		for (int i = 0; i < _stateCodeInfo.Length; i++)
		{
			int state = (int)_stateCodeInfo[i]._state;
			stateCode[state].code = null;
			stateCode[state].code = new int[_stateCodeInfo[i]._aniName.Length];
			for (int j = 0; j < stateCode[state].code.Length; j++)
			{
				stateCode[state].code[j] = aniViewer.GetAniCode(_stateCodeInfo[i]._aniName[j]);
				switch (_stateCodeInfo[i]._state)
				{
				case EW_STATE_LIST.STATE_IDLE:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Loop);
					break;
				case EW_STATE_LIST.STATE_DIE:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Once);
					aniViewer.SetAniInitiative(stateCode[state].code[j], false);
					break;
				case EW_STATE_LIST.STATE_RUN:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Loop);
					break;
				case EW_STATE_LIST.STATE_STAND:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Once);
					break;
				case EW_STATE_LIST.STATE_BORN:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Once);
					break;
				case EW_STATE_LIST.STATE_IDLE_1:
				case EW_STATE_LIST.STATE_IDLE_DUAL1:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Once);
					break;
				case EW_STATE_LIST.STATE_IDLE_SPECIAL:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Loop);
					break;
				case EW_STATE_LIST.STATE_RUN_SPECIAL:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Once);
					break;
				case EW_STATE_LIST.STATE_FLY:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Once);
					break;
				case EW_STATE_LIST.STATE_TIRED:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Loop);
					break;
				case EW_STATE_LIST.STATE_TURN:
					aniViewer.SetAniLoop(stateCode[state].code[j], WrapMode.Once);
					break;
				}
			}
		}
	}
}
