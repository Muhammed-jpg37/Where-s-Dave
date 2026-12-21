// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace WhereIsDave.Investigation
{
    /// <summary>
    /// The optional local language model: a llama.cpp server on this computer only (127.0.0.1).
    /// If the folder "DaveDialogue" (next to the game, or in the project root in the editor) holds the
    /// server and a .gguf model, the game starts it by itself and stops it on quit.
    /// Without it the game keeps using written lines.
    /// </summary>
    public static class LocalDialogue
    {
        const string Address = "http://127.0.0.1:18085";

        [Serializable] class Request
        {
            public string prompt;
            public int n_predict;
            public float temperature = .7f, top_p = .9f, repeat_penalty = 1.12f;
            public int repeat_last_n = 300; // long enough to see its own last answers, so it does not repeat them
            public string[] stop = { "<|im_end|>", "\n" };
        }
        [Serializable] class Reply { public string content = null; }

        static readonly HttpClient Client = new(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false }) { MaxResponseContentBufferSize = 65536 };
        static Process server;
        static bool starting;

        /// <summary>False in automated tests, so they never start the server.</summary>
        public static bool Enabled { get; set; } = true;
        public static bool Ready { get; private set; }
        public static string Folder => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "DaveDialogue"));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Ready = starting = false;
            Enabled = true;
            Application.quitting -= Stop;
            Application.quitting += Stop;
        }

        /// <summary>Finds or starts the server and warms it up. Safe to call more than once.</summary>
        public static async void Prepare()
        {
            if (!Enabled || Ready || starting) return;
            starting = true;
            try
            {
                if (!await Healthy() && !Launch()) return;
                for (int i = 0; i < 120 && !await Healthy(); i++) await Task.Delay(1000);
                using var limit = new CancellationTokenSource(60000);
                await Generate("Hello", 1, limit.Token); // the first request compiles GPU programs
                Ready = Enabled;
                Debug.Log("[Dialogue] Local model ready.");
            }
            catch (Exception problem) { Debug.Log("[Dialogue] No local model, using written lines. " + problem.Message); }
            finally { starting = false; }
        }

        static async Task<bool> Healthy()
        {
            try
            {
                using var limit = new CancellationTokenSource(2500);
                using var answer = await Client.GetAsync(Address + "/health", limit.Token);
                return answer.IsSuccessStatusCode;
            }
            catch (Exception) { return false; }
        }

        static bool Launch()
        {
            string exe = Path.Combine(Folder, "llama", "llama-server.exe");
            string model = Directory.Exists(Folder) ? Directory.GetFiles(Folder, "*.gguf").FirstOrDefault() : null;
            if (model == null || !File.Exists(exe)) return false;
            server = Process.Start(new ProcessStartInfo(exe,
                $"-m \"{model}\" --host 127.0.0.1 --port 18085 -c 4096 -np 1 -ngl 99 --no-webui")
                { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Folder });
            return server != null;
        }

        static void Stop()
        {
            Ready = false;
            try { if (server != null && !server.HasExited) server.Kill(); }
            catch (Exception) { /* already gone */ }
            server = null;
        }

        public static async Task<string> Generate(string prompt, int limit, CancellationToken token)
        {
            using var body = new StringContent(JsonUtility.ToJson(new Request { prompt = prompt, n_predict = limit }), Encoding.UTF8, "application/json");
            using var result = await Client.PostAsync(Address + "/completion", body, token);
            result.EnsureSuccessStatusCode();
            return JsonUtility.FromJson<Reply>(await result.Content.ReadAsStringAsync())?.content;
        }
    }
}
