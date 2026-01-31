using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ItemStats
{
    
    public static void CreateStats(List<StatBuff> statPoolData, List<StatBuff> statPool, int statAmount, List<StatBuff> guarenteedStats, Dictionary<StatType, int> itemStats)
    {
        //Add guarenteed
        foreach (StatBuff stat in guarenteedStats) itemStats.Add(stat.StatType, stat.amount);

        //Roll for additional stats
        if (statPoolData.Count > 0 && statAmount > 0)
        {
            statPool = new List<StatBuff>(statPoolData);
            AddStats(statAmount, statPool, itemStats);
        }
    }
    public static void CreateRandomStats(List<StatBuff> statPoolData, List<StatBuff> statPool, Vector2Int statAmount, Dictionary<StatType, int> itemStats)
    {
        int totalStats = UnityEngine.Random.Range(statAmount.x, statAmount.y + 1);
        //Roll for additional stats
        if (statPoolData.Count > 0 && totalStats > 0)
        {
            statPool = new List<StatBuff>(statPoolData);
            AddStats(totalStats, statPool, itemStats);
        }
    }
    public static void CreateResistances(List<StatusResistance> resistancePoolData, List<StatusResistance> resistancePool, Vector2Int resistanceAmount, List<StatusResistance> guarenteedResistances, List<StatusResistance> resistanceList)
    {
        //Add guarenteed
        foreach (StatusResistance resist in guarenteedResistances) resistanceList.Add(resist);

        int totalResistance = UnityEngine.Random.Range(resistanceAmount.x, resistanceAmount.y + 1);
        //Roll for additional resistances
        if (resistancePoolData.Count > 0 && totalResistance > 0)
        {
            resistancePool = new List<StatusResistance>(resistancePoolData);
            AddResistances(totalResistance, resistancePool, resistanceList);
        }
    }
    public static void AddStats(int addAmount, List<StatBuff> statPool, Dictionary<StatType, int> stats)
    {
        List<StatBuff> possible = new List<StatBuff>(statPool);
        List<StatBuff> added = new List<StatBuff>();
        int totalWeights = possible.Sum(item => item.weight);
        int randomWeight;
        int cumulative;
        if (possible.Count == 0 || possible.Count < addAmount) { Debug.Log("Amount of stats not supported in possible stats"); return; }
        while (added.Count < addAmount)
        {
            cumulative = 0;
            randomWeight = UnityEngine.Random.Range(0, totalWeights + 1);
            foreach (StatBuff stat in possible)
            {
                cumulative += stat.weight;
                if (randomWeight <= cumulative)
                {
                    added.Add(stat);
                    possible.Remove(stat);
                    totalWeights = possible.Sum(item => item.weight);
                    break;
                }
            }
        }
        foreach(StatBuff buff in added)
        {
            if (stats.ContainsKey(buff.StatType)) { stats[buff.StatType] += buff.amount; }
            else { stats.Add(buff.StatType, buff.amount); }
        }
    }
    public static void AddStats(int addAmount, List<StatBuff> statPool, Dictionary<StatType, int> stats, out List<StatBuff> added)
    {
        List<StatBuff> possible = new List<StatBuff>(statPool);
        added = new List<StatBuff>();
        int totalWeights = possible.Sum(item => item.weight);
        int randomWeight;
        int cumulative;
        if (possible.Count == 0 || possible.Count < addAmount) return;
        while (added.Count < addAmount)
        {
            cumulative = 0;
            randomWeight = UnityEngine.Random.Range(0, totalWeights + 1);
            foreach (StatBuff stat in possible)
            {
                cumulative += stat.weight;
                if (randomWeight <= cumulative)
                {
                    added.Add(stat);
                    possible.Remove(stat);
                    totalWeights = possible.Sum(item => item.weight);
                    break;
                }
            }
        }
        foreach (StatBuff buff in added)
        {
            if (stats.ContainsKey(buff.StatType)) { stats[buff.StatType] += buff.amount; }
            else { stats.Add(buff.StatType, buff.amount); }
        }

    }
    public static void AddResistances(int total, List<StatusResistance> resistancePool, List<StatusResistance> resistances)
    {
        int addedResistances = 0;
        while (addedResistances < total)
        {
            resistancePool.Shuffle();
            StatusResistance resistance = resistancePool[0];
            resistances.Add(resistance);
            resistancePool.Remove(resistance);
            addedResistances++;
        }
    }
}
[Serializable]
public class StatBuff
{
    public StatType StatType;
    public int weight;
    public int amount;
}
[Serializable]
public class ResistanceBuff
{
    public StatusResistance Resistance;
    public int addChance;
}
