// AI-assisted: written with Claude (Opus 5.5): starts the local language model and sends it requests. See Docs/prompt_log.md.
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
    /// The local language model: a llama.cpp server on this computer only (127.0.0.1).
    /// The folder "DaveDialogue" (project root in the editor, next to the game in a build, copied there by
    /// DialogueBuildStep) holds the server and two models. The game starts it by itself and stops it on quit.
    /// If nothing works, the game keeps using written lines.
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
        static int session; // grows when the game stops, so an old Prepare() gives up

        const string Large = "qwen3-4b-00001-of-00002.gguf", Small = "qwen3-1.7b.gguf";
        const int LargeModelMemory = 7000; // MB of system memory
        const float SlowAnswer = 7f;       // seconds; slower computers get the small model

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

        /// <summary>
        /// Finds or starts the server and warms it up. Safe to call more than once.
        /// Tries the large model first; a computer that is too slow for it gets the small one.
        /// </summary>
        public static async void Prepare()
        {
            if (!Enabled || Ready || starting) return;
            starting = true;
            int run = ++session;
            try
            {
                if (await Healthy()) { Ready = Enabled && await AnswerTime() >= 0 && run == session; return; }
                bool enoughMemory = SystemInfo.systemMemorySize >= LargeModelMemory;
                foreach (var (model, options) in new[] { (Large, ""), (Small, ""), (Small, "--device none") })
                {
                    if (model == Large && !enoughMemory) continue;
                    if (!Launch(model, options)) continue;
                    for (int i = 0; i < 90 && run == session && !server.HasExited && !await Healthy(); i++) await Task.Delay(1000);
                    if (run != session) return;
                    float seconds = server.HasExited ? -1 : await AnswerTime();
                    if (run != session) return;
                    bool last = options.Length > 0;
                    if (seconds >= 0 && (seconds <= SlowAnswer || last))
                    {
                        Ready = Enabled;
                        Debug.Log($"[Dialogue] {model} ready, {seconds:0.0} s per answer.");
                        return;
                    }
                    Kill();
                }
                Debug.Log("[Dialogue] No local model, using written lines.");
            }
            catch (Exception problem) { Debug.Log("[Dialogue] No local model, using written lines. " + problem.Message); }
            finally { if (run == session) starting = false; }
        }

        /// <summary>Seconds for a typical answer, or -1. The first request only warms up (it compiles GPU programs).</summary>
        static async Task<float> AnswerTime()
        {
            try
            {
                using var limit = new CancellationTokenSource(60000);
                await Generate("Hello", 1, limit.Token);
                var clock = Stopwatch.StartNew();
                await Generate(string.Concat(Enumerable.Repeat("The neighbors talk about fish, gardens and the weather. ", 25)), 30, limit.Token);
                return (float)clock.Elapsed.TotalSeconds;
            }
            catch (Exception) { return -1; }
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

        static bool Launch(string model, string options)
        {
            string exe = Path.Combine(Folder, "llama", "llama-server.exe"), file = Path.Combine(Folder, model);
            // A clone without Git LFS holds tiny text pointers instead of the real files.
            if (!Real(exe) || !Real(file)) return false;
            server = Process.Start(new ProcessStartInfo(exe,
                $"-m \"{file}\" --host 127.0.0.1 --port 18085 -c 4096 -np 1 --no-webui {options}")
                { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Folder });
            return server != null;
        }

        static bool Real(string file) => File.Exists(file) && new FileInfo(file).Length > 10000;

        static void Stop()
        {
            session++;
            Ready = false;
            Kill();
        }

        static void Kill()
        {
            try { if (server != null && !server.HasExited) { server.Kill(); server.WaitForExit(3000); } }
            catch (Exception) { /* already gone */ }
            server = null;
        }

        public static Task<string> Generate(string prompt, int limit, CancellationToken token) =>
            Send(new Request { prompt = prompt, n_predict = limit }, token);

        /// <summary>One word, always the most likely one. No repeat penalty: it would punish the labels in the examples.</summary>
        public static Task<string> Classify(string prompt, CancellationToken token) =>
            Send(new Request { prompt = prompt, n_predict = 4, temperature = 0, repeat_penalty = 1 }, token);

        static async Task<string> Send(Request request, CancellationToken token)
        {
            using var body = new StringContent(JsonUtility.ToJson(request), Encoding.UTF8, "application/json");
            using var result = await Client.PostAsync(Address + "/completion", body, token);
            result.EnsureSuccessStatusCode();
            return JsonUtility.FromJson<Reply>(await result.Content.ReadAsStringAsync())?.content;
        }
    }
}
