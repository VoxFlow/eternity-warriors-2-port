using System;

[Serializable]
public class DragonLevelData
{
	public float[] DragonDamagePercent = new float[9];

	public string[] dragonTips = new string[9];

	public float DelaySpawnCrystalTime = 2f;

	public int NeedSpawnMoreCrystal_1 = 8;

	public int NeedSpawnMoreCrystal_2 = 8;

	public int[] WaveEnemys = new int[4];
}
