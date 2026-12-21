// AI-assisted: written with Codex: idle and walk animation, sleeping and eating poses; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;
using UnityEngine.AI;

namespace WhereIsDave.AI
{
    /// <summary>
    /// Idle and walk come from the model's clips. The model has no eating or sleeping clip, so these two
    /// poses are bent into the skeleton after the animator ran: lying with stretched legs, and a bowed head.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class DaveVisualAnimation : MonoBehaviour
    {
        static readonly int Moving = Animator.StringToHash("Moving");
        const string Neck = "Bone.002", Tail = "Bone.004";
        static readonly string[] FrontLegs = { "Bone.014", "Bone.017" }, BackLegs = { "Bone.008", "Bone.011" };
        [SerializeField] Animator animator;
        NavMeshAgent agent;
        DaveBrain cat;
        Transform neck, tail, collar, model;
        Transform[] front, back, bent;
        Quaternion[] clean, posed;
        Vector3 collarOffset, modelRest, collarRest;
        Quaternion collarTurn, collarRestTurn;
        /// <summary>0 = standing, 1 = fully in the pose.</summary>
        public float SleepPose { get; private set; }
        public float EatPose { get; private set; }

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            cat = GetComponent<DaveBrain>();
            if (!animator) return;
            // Otherwise the first frame on screen shows the cat without its pose.
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            neck = Find(Neck);
            tail = Find(Tail);
            front = System.Array.ConvertAll(FrontLegs, Find);
            back = System.Array.ConvertAll(BackLegs, Find);
            bent = new[] { neck, tail, front[0], front[1], back[0], back[1] };
            clean = new Quaternion[bent.Length];
            posed = new Quaternion[bent.Length];
            model = animator.transform;
            modelRest = model.localPosition;
            collar = transform.Find("Collar");
            if (!collar || !neck) return;
            collarRest = collar.localPosition;
            collarRestTurn = collar.localRotation;
            collarOffset = neck.InverseTransformPoint(collar.position);
            collarTurn = Quaternion.Inverse(neck.rotation) * collar.rotation;
        }

        Transform Find(string bone)
        {
            foreach (var part in animator.GetComponentsInChildren<Transform>(true)) if (part.name == bone) return part;
            return null;
        }

        void LateUpdate()
        {
            if (!animator) return;
            bool moving = agent.isOnNavMesh && agent.velocity.sqrMagnitude > 0.01f;
            animator.SetBool(Moving, moving);
            if (!cat || !cat.Settings || !neck) return;
            var settings = cat.Settings;
            // He looks up as soon as something catches his attention.
            bool calm = !moving && cat.Reaction == DaveAwareness.Unaware;
            float step = Time.deltaTime / settings.poseTime;
            SleepPose = Mathf.MoveTowards(SleepPose, calm && cat.IsSleeping ? 1 : 0, step);
            EatPose = Mathf.MoveTowards(EatPose, calm && cat.IsEating ? 1 : 0, step);
            Pose(settings, Mathf.SmoothStep(0, 1, SleepPose), Mathf.SmoothStep(0, 1, EatPose));
        }

        void Pose(DaveSettings settings, float sleep, float eat)
        {
            model.localPosition = modelRest + Vector3.down * settings.sleepDrop * sleep;
            // If the animator left a bone alone (game paused), undo our own bend first, or it would add up.
            for (int i = 0; i < bent.Length; i++)
            {
                if (!bent[i]) continue;
                if (bent[i].localRotation == posed[i]) bent[i].localRotation = clean[i];
                clean[i] = bent[i].localRotation;
            }
            if (sleep > 0 || eat > 0)
            {
                foreach (var leg in front) Bend(leg, -settings.sleepLegs * sleep);
                foreach (var leg in back) Bend(leg, -settings.sleepLegs * sleep);
                Bend(tail, -settings.sleepTail * sleep);
                float nibble = Mathf.Sin(Time.time * 9) * settings.eatNibble;
                Bend(neck, settings.sleepNeck * sleep + (settings.eatNeck + nibble) * eat);
            }
            for (int i = 0; i < bent.Length; i++) if (bent[i]) posed[i] = bent[i].localRotation;
            if (!collar) return;
            float weight = Mathf.Max(sleep, eat);
            collar.localPosition = Vector3.Lerp(collarRest, transform.InverseTransformPoint(neck.TransformPoint(collarOffset)), weight);
            collar.localRotation = Quaternion.Slerp(collarRestTurn, Quaternion.Inverse(transform.rotation) * neck.rotation * collarTurn, weight);
        }

        /// <summary>Turns a bone around the cat's left-right axis; positive bends forward and down.</summary>
        void Bend(Transform bone, float degrees)
        {
            if (bone) bone.rotation = Quaternion.AngleAxis(degrees, transform.right) * bone.rotation;
        }
    }
}
