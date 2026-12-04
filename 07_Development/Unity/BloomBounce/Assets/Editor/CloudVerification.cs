using System;
using System.IO;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEditor;
namespace BloomBounce.Editor
{
    public static class CloudVerification
    {
        static void Check(bool pass, string message) { if (!pass) throw new Exception(message); }
        public static void RunAll()
        {
            var levels=JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Levels").text).levels;
            var local=new Campaign(levels).data; var remote=new Campaign(levels).data;
            local.earned.Add(levels[0].id); remote.earned.Add(levels[1].id);
            local.cards.Add("Pip"); remote.cards.Add("Nori");
            remote.progress[0].firstTry=FirstTry.Recorded; remote.progress[0].gardenRating=81;
            local.progress[0].firstTry=FirstTry.Recorded; local.progress[0].gardenRating=140;
            var merged=CloudProgress.Merge(levels,local,remote);
            Check(merged.earned.Contains(levels[0].id)&&merged.earned.Contains(levels[1].id),"Offline rewards were lost");
            Check(merged.cards.Contains("Pip")&&merged.cards.Contains("Nori"),"Cards were lost");
            Check(merged.progress[0].gardenRating==81,"Retry replaced first result");
            Check(merged.unopenedCards.Contains("Nori")&&!merged.unopenedCards.Contains("Pip"),"Reveal replayed an existing card");
            string uid="Abcdef0123456789Abcdef01234567";
            Check(CloudProgress.TryPlayerId(CloudProgress.PlayerCode(uid),out var actual)&&actual==uid,"Player ID round trip failed");
            Check(!CloudProgress.TryPlayerId("../../another-account",out _),"Unsafe account path accepted");
            CloudSetup.Configure();
            Directory.CreateDirectory("Logs/BackendSetup");
            File.WriteAllText("Logs/BackendSetup/core-verification.txt","PASS: reward union, card reveal, first-result retention, exact player ID and path validation.");
            Debug.Log("Bloom cloud core verification passed.");
        }
        public static void RunAndExit() { try { RunAll(); EditorApplication.Exit(0); } catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); } }
    }
}
