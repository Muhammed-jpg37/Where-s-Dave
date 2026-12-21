// AI-assisted: written with Claude (Opus 5.5): developer overlay with Dave's state and needs; later changed with Codex. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.AI
{
    /// <summary>
    /// Developer overlay for Dave (editor and development builds only): state, target, timer,
    /// remaining path. Needs are shown from Phase 7. F1 shows it together with GameDebugOverlay.
    /// </summary>
    [RequireComponent(typeof(DaveBrain))]
    public class DaveDebugOverlay : MonoBehaviour
    {
        [SerializeField] bool show = true;
        [SerializeField] Vector2 screenPosition = new Vector2(10f, 10f);

        DaveBrain _brain;
        GUIStyle _style;

        void Awake() => _brain = GetComponent<DaveBrain>();

        void OnGUI()
        {
            // Debug builds only (the editor counts as one); release builds never draw it.
            if (!show || _brain == null || !WhereIsDave.Core.GameDebugOverlay.Visible) return;
            _style ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = 13, richText = true };

            var agent = _brain.Agent;
            string target = _brain.TargetStop != null && _brain.TargetStop.Definition != null ? _brain.TargetStop.Definition.displayName : "-";
            string at = _brain.CurrentStop != null && _brain.CurrentStop.Definition != null ? _brain.CurrentStop.Definition.displayName : "-";
            string path = agent != null && agent.isOnNavMesh && !agent.pathPending && !float.IsInfinity(agent.remainingDistance) ? $"{agent.remainingDistance:F1} m" : "-";
            string text =
                "<b>DAVE (debug)</b>\n" +
                $"State: <b>{_brain.State}</b>   time left: {_brain.StateTimeLeft:F1} s\n" +
                $"Target: {target}   path left: {path}\n" +
                $"At / last stop: {at}\n" +
                (_brain.Utility == null ? "" : $"Food {_brain.Utility.Needs.hunger:F2}   Rest {_brain.Utility.Needs.sleep:F2}   Cur {_brain.Utility.Needs.curiosity:F2}   Soc {_brain.Utility.Needs.sociability:F2}");
            GUI.Box(new Rect(screenPosition.x, screenPosition.y, 330f, 92f), text, _style);
        }
    }
}
