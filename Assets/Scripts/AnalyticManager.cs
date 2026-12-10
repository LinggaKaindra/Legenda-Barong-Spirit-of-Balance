using UnityEngine;
using System;
using System.IO;
using System.Globalization;

public class AnalyticsManager : MonoBehaviour
{
    public static AnalyticsManager Instance;

    private string filePath;
    private string separator;

    private DateTime startDateTime;
    private float gameStartTime;

    // Statistics
    private int totalDamageTaken = 0;
    private int totalSkillUsed = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        separator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;

        filePath = Path.Combine(
            Application.persistentDataPath,
            "GameAnalytics.csv");

        startDateTime = DateTime.Now;
        gameStartTime = Time.time;

        if (!File.Exists(filePath))
        {
            string header = string.Join(separator,
                "Start Time",
                "End Time",
                "Session Duration (Seconds)",
                "Player Damage Total",
                "Skill Use Total");

            File.WriteAllText(filePath, header + Environment.NewLine);
        }

        Debug.Log("Analytics File:");
        Debug.Log(filePath);
    }

    public void AddDamageTaken(int damage)
    {
        totalDamageTaken += damage;
    }

    public void AddSkillUse()
    {
        totalSkillUsed++;
    }

    public void ExportSession()
    {
        float duration = Time.time - gameStartTime;

        string line = string.Join(separator,
            startDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            duration.ToString("F2"),
            totalDamageTaken.ToString(),
            totalSkillUsed.ToString());

        try
        {
            File.AppendAllText(filePath, line + Environment.NewLine);

            Debug.Log("Analytics exported successfully.");
            Debug.Log(line);
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to export analytics: " + e.Message);
        }
    }

    private void OnApplicationQuit()
    {
        ExportSession();
    }
}