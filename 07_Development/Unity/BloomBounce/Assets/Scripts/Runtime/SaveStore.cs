using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using BloomBounce.Core;
using UnityEngine;

namespace BloomBounce
{
    // Alternating verified slots retain the previous complete save if a write is interrupted.
    public sealed class SaveStore
    {
        [Serializable] class Envelope { public long sequence; public string payload, checksum; }
        readonly string directory;
        long sequence;
        public string LastError { get; private set; }
        public SaveStore(string directory) { this.directory = directory; }
        static string Hash(string value)
        {
            using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(value)));
        }
        public SaveData Load()
        {
            Envelope best = null; LastError = null;
            for (int slot = 0; slot < 2; slot++)
            {
                try
                {
                    string file = Path.Combine(directory, "progress-" + slot + ".json");
                    if (!File.Exists(file)) continue;
                    if (new FileInfo(file).Length > 262144) continue;
                    var candidate = JsonUtility.FromJson<Envelope>(File.ReadAllText(file));
                    if (candidate == null || candidate.sequence < 1 || string.IsNullOrEmpty(candidate.payload) || candidate.checksum != Hash(candidate.payload)) continue;
                    var parsed = JsonUtility.FromJson<SaveData>(candidate.payload);
                    if (parsed == null || parsed.schema != 1) continue;
                    if (best == null || candidate.sequence > best.sequence) best = candidate;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) { LastError = "A damaged save was skipped."; }
            }
            sequence = best?.sequence ?? 0;
            return best == null ? null : JsonUtility.FromJson<SaveData>(best.payload);
        }
        public bool Write(SaveData data)
        {
            try
            {
                Directory.CreateDirectory(directory);
                string payload = JsonUtility.ToJson(data);
                long next = sequence + 1;
                string json = JsonUtility.ToJson(new Envelope { sequence = next, payload = payload, checksum = Hash(payload) });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                using (var stream = new FileStream(Path.Combine(directory, "progress-" + (next % 2) + ".json"), FileMode.Create, FileAccess.Write, FileShare.None))
                { stream.Write(bytes, 0, bytes.Length); stream.Flush(true); }
                sequence = next; LastError = null; return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { LastError = "Progress could not be saved on this device. Keep the app open and try again."; Debug.LogWarning(LastError + " " + ex.Message); return false; }
        }
    }
}
