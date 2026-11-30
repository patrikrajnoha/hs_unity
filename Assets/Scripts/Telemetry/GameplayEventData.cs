using System;
using UnityEngine;

// Local gameplay measurements. Item and actor IDs identify authored content.
[Serializable]
public sealed class GameplayEventData
{
    public string missionId, objectiveId, dialogueId, choice, signal, itemId, reason, strategy, rank, mode;
    public int missionNumber, attempt, score, totalScore, penalties, failures, mistakes, retries, detections;
    public float elapsed, duration, objectiveSeconds, navigationSeconds, efficiency;
    public bool completed, hasPosition;
    public Vector3 position, rotation;
    public string cameraMode, activity, actorId, playStyle, playStyleModel;
    public int quantity, policeEscapes, policeArrests, saleAttempts, salesCompleted, cameraSwitches;
    public int missionObjectives, exploredSectors, sectorX, sectorZ;
    public long cash, unitsSold, saleIncome, warehouseCashSpent;
    public double sessionSeconds, activePlaySeconds, idleSeconds, missionSeconds, freeRoamSeconds;
    public bool usedFps, usedTps;

    public const string PlayStyleModel = "yee_advancement_discovery_v1";

    public static string ClassifyPlayStyle(double missionSeconds, double freeRoamSeconds, int objectives, int sectors)
    {
        // Local playtest rules inspired by Yee's Advancement and Discovery dimensions (2006).
        double total = missionSeconds + freeRoamSeconds;
        if (total < 120) return "insufficient_data";

        bool progressed = objectives >= 2;
        bool explored = sectors >= 4;
        if (progressed && missionSeconds >= total * 0.65) return "mission_focused";
        if (explored && freeRoamSeconds >= total * 0.65) return "exploration_focused";
        return progressed && explored ? "mixed" : "insufficient_data";
    }
}
