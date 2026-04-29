using System.IO;
using UnityEngine;

namespace GMS
{
    [System.Serializable]
    public class SaveData
    {
        public bool isFirst;
    }

    public class SaveDataManager : MonoSingleton<SaveDataManager> 
    {
        private string path;
        public bool isFirst = true;

        [ContextMenu("FileReset")]
        public void FileReset()
        {
            File.Delete(System.IO.Path.Combine(Application.persistentDataPath, "database.json"));
        }

        private void Awake()
        {
            path = System.IO.Path.Combine(Application.persistentDataPath, "database.json");
            JsonLoad();
        }

        public void JsonLoad()
        {
            SaveData saveData = new SaveData();

            try
            {
                string loadJson = File.ReadAllText(path);
                saveData = JsonUtility.FromJson<SaveData>(loadJson);

                isFirst = saveData.isFirst;
            }
            catch
            {
                File.CreateText(path);
            }
        }

        private void OnDestroy()
        {
            JsonSave();
        }

        public void JsonSave()
        {
            SaveData saveData = new SaveData();

            saveData.isFirst = isFirst;



            string json = JsonUtility.ToJson(saveData, true);

            File.WriteAllText(path, json);
        }

        private void OnApplicationQuit()
        {
            JsonSave();
        }
    }
}
