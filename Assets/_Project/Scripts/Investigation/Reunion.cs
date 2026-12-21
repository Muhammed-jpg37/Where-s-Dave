// AI-assisted: written with Claude (Opus 5.5): the final picture at Kaelen's door. See Docs/prompt_log.md.
using Unity.Cinemachine;
using UnityEngine;
using WhereIsDave.AI;
using WhereIsDave.Core;

namespace WhereIsDave.Investigation
{
    /// <summary>The last picture: Dave, Kaelen and the kittens together at her door behind the ending text.</summary>
    public sealed class Reunion : MonoBehaviour
    {
        GameManager game;
        DaveBrain cat;

        public void Bind(GameManager manager, DaveBrain dave)
        {
            game = manager;
            cat = dave;
            game.GameWon += Show;
        }

        void OnDestroy()
        {
            if (game) game.GameWon -= Show;
        }

        void Show()
        {
            var view = Camera.main;
            var kaelen = GameObject.Find("Kaelen");
            if (!view || !kaelen) return;
            Vector3 home = ParkLayout.Home, front = ParkLayout.HomeFront, right = Vector3.Cross(front, Vector3.up);
            if (view.TryGetComponent<CinemachineBrain>(out var brain)) brain.enabled = false;
            Vector3 target = home + front * .9f;
            // Looks down so that everybody stands in the upper half; the ending text covers the lower one.
            view.transform.position = target + front * 5f + Vector3.up * 2f;
            view.transform.rotation = Quaternion.LookRotation(Quaternion.AngleAxis(28f, right) * -front);
            kaelen.transform.SetPositionAndRotation(target - right * .75f, Quaternion.LookRotation(front + right * .5f));
            cat.Agent.enabled = false;
            cat.enabled = false;
            if (cat.TryGetComponent<DaveTrail>(out var signs)) signs.enabled = false; // no activity sign over him now
            cat.transform.SetPositionAndRotation(target + right * .1f + front * .5f, Quaternion.LookRotation(front - right * .7f));
            var nest = FindAnyObjectByType<KittenNest>();
            if (nest) nest.transform.SetPositionAndRotation(target + right * 1.15f + front * .4f, Quaternion.LookRotation(front));
            var body = GetComponent<CharacterController>();
            if (body) body.enabled = false; // a CharacterController blocks teleporting
            transform.SetPositionAndRotation(target - right * 2.1f + front * .3f, Quaternion.LookRotation(right + front * .3f));
            if (body) body.enabled = true;
        }
    }
}
