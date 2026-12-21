// AI-assisted: written with Codex: free camera and measuring tools for development. See Docs/prompt_log.md.
using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using WhereIsDave.Core;
using WhereIsDave.Player;

namespace WhereIsDave.Dev
{
    public sealed partial class DevPanel
    {
        bool flying, showDistance, showMesh, showRoute;
        bool brainEnabled, orbitEnabled;
        CinemachineBrain brain;
        PlayerCameraController orbit;
        Transform view;
        Pose previousPose;
        float yaw, pitch, nextPathUpdate;
        Label telemetry;
        Mesh wire;
        Material meshInk, routeInk;
        MeshRenderer surface;
        LineRenderer route;
        readonly Vector3[] corners = new Vector3[256];

        void Option(VisualElement parent, string title, bool value, Action<bool> setter)
        {
            var control = new Toggle(title) { value = value, name = title };
            control.AddToClassList("option");
            control.RegisterValueChangedCallback(e => setter(e.newValue));
            parent.Add(control);
        }

        void Tools()
        {
            Text(content, "INSPECTION", "heading");
            var first = Box(content, "row");
            Option(first, "Free camera", flying, Fly);
            Option(first, "NavMesh", showMesh, DrawMesh);
            var second = Box(content, "row");
            Option(second, "Dave route", showRoute, DrawRoute);
            Option(second, "Distance", showDistance, v => showDistance = v);
            Text(content, "Fly   /   WASD + mouse     Q/E height     Shift boost", "hint");
        }

        void Fly(bool active)
        {
            if (active == flying) return;
            if (active)
            {
                view = Camera.main.transform;
                previousPose = new Pose(view.position, view.rotation);
                yaw = view.eulerAngles.y;
                pitch = Mathf.DeltaAngle(0, view.eulerAngles.x);
                brain = view.GetComponent<CinemachineBrain>();
                orbit = FindAnyObjectByType<PlayerCameraController>();
                brainEnabled = brain && brain.enabled;
                orbitEnabled = orbit && orbit.enabled;
                if (brainEnabled) brain.enabled = false;
                if (orbitEnabled) orbit.enabled = false;
            }
            else
            {
                if (view) view.SetPositionAndRotation(previousPose.position, previousPose.rotation);
                if (brainEnabled && brain) brain.enabled = true;
                if (orbitEnabled && orbit) orbit.enabled = true;
            }
            flying = active;
            UpdateCursor();
        }

        void Pilot()
        {
            var keys = Keyboard.current;
            if (!view || keys == null || game.State != GameState.Playing || !Application.isFocused) return;
            var delta = Mouse.current?.delta.ReadValue() ?? Vector2.zero;
            yaw += delta.x * .12f;
            pitch = Mathf.Clamp(pitch - delta.y * .12f, -88, 88);
            view.rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 input = view.right * (keys.dKey.ReadValue() - keys.aKey.ReadValue())
                + view.forward * (keys.wKey.ReadValue() - keys.sKey.ReadValue())
                + Vector3.up * (keys.eKey.ReadValue() - keys.qKey.ReadValue());
            view.position += Vector3.ClampMagnitude(input, 1) *
                (keys.leftShiftKey.isPressed ? 20f : 6f) * Time.unscaledDeltaTime;
        }

        GameObject Child(string title)
        {
            var child = new GameObject(title);
            child.transform.SetParent(transform, false);
            return child;
        }

        static Material Ink(Color tint)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.color = tint;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", tint);
            return material;
        }

        void DrawMesh(bool active)
        {
            showMesh = active;
            if (!active) { if (surface) surface.enabled = false; return; }
            if (!surface)
            {
                var obj = Child("NavMesh wire");
                wire = new Mesh { name = "Walkable triangles", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                obj.AddComponent<MeshFilter>().sharedMesh = wire;
                surface = obj.AddComponent<MeshRenderer>();
                surface.sharedMaterial = meshInk = Ink(new Color(.04f,.86f,.72f));
                surface.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var data = NavMesh.CalculateTriangulation();
            for (int i = 0; i < data.vertices.Length; i++) data.vertices[i] += Vector3.up * .06f;
            var edges = new int[data.indices.Length * 2];
            for (int i = 0; i < data.indices.Length; i++)
            {
                edges[i*2] = data.indices[i];
                edges[i*2+1] = data.indices[i%3 == 2 ? i-2 : i+1];
            }
            wire.Clear();
            wire.vertices = data.vertices;
            wire.SetIndices(edges, MeshTopology.Lines, 0);
            surface.enabled = true;
        }

        void DrawRoute(bool active)
        {
            showRoute = active;
            if (!active) { if (route) route.enabled = false; return; }
            if (!route)
            {
                route = Child("Dave path").AddComponent<LineRenderer>();
                route.sharedMaterial = routeInk = Ink(new Color(1f,.46f,.055f));
                route.widthMultiplier = .11f;
                route.numCornerVertices = 4;
                route.numCapVertices = 4;
                route.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            route.enabled = true;
            nextPathUpdate = 0;
            RefreshRoute();
        }

        void RefreshRoute()
        {
            if (!showRoute || Time.unscaledTime < nextPathUpdate) return;
            nextPathUpdate = Time.unscaledTime + .1f;
            var agent = dave.Agent;
            int count = agent && agent.isOnNavMesh && agent.hasPath && !agent.pathPending
                ? agent.path.GetCornersNonAlloc(corners) : 0;
            route.positionCount = count;
            for (int i = 0; i < count; i++)
                route.SetPosition(i, corners[i] + Vector3.up * .16f);
        }

        void InspectWorld()
        {
            if (!open && flying) Pilot();
            RefreshRoute();
            if (telemetry == null) return;
            bool visible = !open && (showDistance || flying || showRoute);
            telemetry.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (!visible) return;
            telemetry.text = (flying ? "FREE CAM    /    F1      " : "")
                + (showDistance ? $"DAVE   {Distance:0.0} m      " : "")
                + (showRoute ? (route.positionCount > 1 ? "PATH   /   LIVE" : "PATH   /   IDLE") : "");
        }

        float Distance => Vector3.Distance(player.transform.position, dave.transform.position);
    }
}
