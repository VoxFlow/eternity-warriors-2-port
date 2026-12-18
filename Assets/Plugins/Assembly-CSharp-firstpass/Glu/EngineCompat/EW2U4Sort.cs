// CD-038 (COMPAT_DEBT.md), SOURCE_FAITHFUL, 2026-11-13 (topic 27 L-API-24, fresh-context review): the shipped game sorts with
// List<T>.Sort(Comparison<T>), which in the shipped Mono 2.x corlib (Android 4.2.1 player, Data/Managed/mscorlib.dll) runs
// Array.Sort<T>(T[], int, Comparison<T>) -> Array.qsort<T>: middle pivot, two walls, swap when low <= high, recurse left then
// right (read from the shipped IL, Inventory/tools/ildump). Unity 6's corlib uses an introsort, so elements the comparison calls
// equal come out in another order (EW2RuleProbe v20b: 21 / 21 cases differ). The game's comparisons return 0 for distinct items
// (equal score, equal floor id, equal store order), so the inventory, loot-to-bag choice, level list and store order differed.
// This is the shipped algorithm, transcribed from the IL; Inventory/tools/p27_sort_oracle_check.py checks the same transcription
// against Unity 4.2.1's output (21 / 21 equal). Call sites: PlayerInventory.Sort / SortByScore, LevelManager (2),
// StoreUIController (1), PlayerCardListController (1). Mono wraps a comparison exception in InvalidOperationException; the
// game's comparisons do not throw, so that wrapper is not reproduced.
using System;
using System.Collections.Generic;

namespace Glu.EngineCompat
{
	public static class EW2U4Sort
	{
		public static void Sort<T>(List<T> list, Comparison<T> comparison)
		{
			if (comparison == null) throw new ArgumentNullException("comparison");
			int n = list.Count;
			if (n <= 1) return;
			T[] a = list.ToArray();
			QSort(a, 0, n - 1, comparison);
			for (int i = 0; i < n; i++) list[i] = a[i];
		}

		static void QSort<T>(T[] a, int low0, int high0, Comparison<T> cmp)
		{
			if (low0 >= high0) return;
			int low = low0, high = high0;
			int mid = low + (high - low) / 2;
			T pivot = a[mid];
			while (true)
			{
				while (low < high0 && cmp(a[low], pivot) < 0) ++low;
				while (high > low0 && cmp(pivot, a[high]) < 0) --high;
				if (low <= high)
				{
					T t = a[low]; a[low] = a[high]; a[high] = t;
					++low;
					--high;
				}
				else break;
			}
			if (low0 < high) QSort(a, low0, high, cmp);
			if (low < high0) QSort(a, low, high0, cmp);
		}
	}
}
