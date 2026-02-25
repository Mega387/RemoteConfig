using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class RemoteConfigLoader : MonoBehaviour
{
    public string configUrl = "https://docs.google.com/spreadsheets/d/e/2PACX-1vR-9GBhfPJtWnhGwNaGd1h1Myye9VOx8Gwc-BM8kGclgIMFKORu5sQOlwZsIGhQYYtZc4ZlkMD5Ev8M/pub?output=csv";
    public weapon weapon;
    private string localFileName = "weapon_config.csv";
    private float defaultDamage = 10f;
    private float defaultCooldown = 1f;

    private void Start()
    {
        StartCoroutine(LoadConfig());
    }

    IEnumerator LoadConfig()
    {
        UnityWebRequest request = UnityWebRequest.Get(configUrl);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Ошибка загрузки с сервера: " + request.error);
            LoadLocalCopy();
        }
        else
        {
            string csvData = request.downloadHandler.text;

            if (ParseAndApply(csvData))
            {
                SaveLocalCopy(csvData);
            }
            else
            {
                Debug.LogError("Ошибка");
                LoadLocalCopy();
            }
        }
    }
    bool ParseAndApply(string csv)
    {
        csv = csv.Replace("\r", "");
        //--------------------------------------------------------
        string[] lines = csv.Split('\n');

        if (lines.Length < 2)
            return false;

        string dataLine = lines[1].Trim();
        
        string[] values = dataLine.Split(',');
        //--------------------------------------------------------
        if (values.Length < 3)
            return false;

        string damageStr = values[1].Trim();
        string cooldownStr = values[2].Trim();
        if (!float.TryParse(damageStr, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out float damage))
            return false;

        if (!float.TryParse(cooldownStr, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out float cooldown))
            return false;

        if (damage < 0 || cooldown <= 0)
            return false;

        weapon.ApplyConfig(damage, cooldown);

        return true;
    }
    void SaveLocalCopy(string data)
    {
        string path = Path.Combine(Application.persistentDataPath, localFileName);

        File.WriteAllText(path, data);

        Debug.Log($"Конфиг сохранен локально: [{path}]");
    }
    void LoadLocalCopy()
    {
        string path = Path.Combine(Application.persistentDataPath, localFileName);

        if (File.Exists(path))
        {
            string localData = File.ReadAllText(path);

            Debug.Log("Загружена локальная копия");

            if (!ParseAndApply(localData))
            {
                UseDefault();
            }
        }
        else
        {
            Debug.LogError("локальной копии нет используются дефолтные значения");
            UseDefault();
        }
    }
    void UseDefault()
    {
        weapon.ApplyConfig(defaultDamage, defaultCooldown);
    }
}