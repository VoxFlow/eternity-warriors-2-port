public interface ISaveable
{
	void Save(SaveObject saveObject, SaveDocument document);

	void Load(SaveObject saveObject, SaveDocument document);
}
