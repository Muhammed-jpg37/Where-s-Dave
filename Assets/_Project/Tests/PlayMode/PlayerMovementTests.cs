// AI-assisted: written with Claude (Opus 5.5): tests for movement and jumping; later changed with Codex. See Docs/prompt_log.md.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WhereIsDave.Player;

namespace WhereIsDave.Tests
{
    /// <summary>Phase 1: walking / running speeds, no drift without input, camera-relative direction.</summary>
    public class PlayerMovementTests
    {
        class FakeInput : IPlayerInputSource
        {
            public Vector2 Move { get; set; }
            public bool RunHeld { get; set; }
            public bool JumpPressed { get; set; }
            public Vector2 Look => Vector2.zero;
            public bool LookIsPointerDelta => false;
        }

        GameObject _ground, _player, _camera;
        PlayerSettings _settings;
        FakeInput _input;
        PlayerController _controller;

        [SetUp]
        public void SetUp()
        {
            _ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            // Keep the flat test lane outside any loaded gameplay scene's colliders.
            var origin = new Vector3(300f, 0f, 0f);
            _ground.transform.position = origin + new Vector3(0f, -0.5f, 0f);
            _ground.transform.localScale = new Vector3(200f, 1f, 200f);

            _settings = ScriptableObject.CreateInstance<PlayerSettings>(); // defaults = GDD values
            _input = new FakeInput();
            _camera = new GameObject("TestCamera");

            _player = new GameObject("TestPlayer");
            _player.transform.position = origin + new Vector3(0f, 0.05f, 0f);
            var cc = _player.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0f, 0.9f, 0f);
            Physics.SyncTransforms();
            _controller = _player.AddComponent<PlayerController>();
            _controller.Configure(_settings, _input, _camera.transform);
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_player);
            Object.Destroy(_ground);
            Object.Destroy(_camera);
            Object.Destroy(_settings);
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        IEnumerator MeasureSpeed(float accelerateSeconds, float sampleSeconds, System.Action<float, Vector3> result)
        {
            yield return new WaitForSeconds(accelerateSeconds);
            Vector3 start = Flat(_player.transform.position);
            float t0 = Time.time;
            yield return new WaitForSeconds(sampleSeconds);
            Vector3 delta = Flat(_player.transform.position) - start;
            result(delta.magnitude / (Time.time - t0), delta);
        }

        [UnityTest]
        public IEnumerator Walk_ReachesWalkSpeed_AfterOneSecond()
        {
            yield return new WaitForSeconds(0.2f); // settle on the ground
            _input.Move = Vector2.up;
            float speed = 0f; Vector3 delta = default;
            yield return MeasureSpeed(1f, 0.5f, (s, d) => { speed = s; delta = d; });
            Debug.Log($"[PLAYER_TEST] walk speed {speed:F2} m/s");
            Assert.AreEqual(_settings.walkSpeed, speed, 0.25f);
            Assert.AreEqual(_settings.walkSpeed, _controller.HorizontalSpeed, 0.05f);
            Assert.IsFalse(_controller.IsRunning);
            Assert.Greater(delta.z, 0f, "forward input should move +Z with an unrotated camera");
        }

        [UnityTest]
        public IEnumerator Run_ReachesRunSpeed_AfterOneSecond()
        {
            yield return new WaitForSeconds(0.2f);
            _input.Move = Vector2.up;
            _input.RunHeld = true;
            float speed = 0f;
            yield return MeasureSpeed(1f, 0.5f, (s, d) => speed = s);
            Debug.Log($"[PLAYER_TEST] run speed {speed:F2} m/s");
            Assert.AreEqual(_settings.runSpeed, speed, 0.3f);
            Assert.IsTrue(_controller.IsRunning);
        }

        [UnityTest]
        public IEnumerator NoInput_NoHorizontalMovement()
        {
            yield return new WaitForSeconds(0.2f);
            Vector3 start = Flat(_player.transform.position);
            yield return new WaitForSeconds(1f);
            float drift = (Flat(_player.transform.position) - start).magnitude;
            Assert.Less(drift, 0.01f);
            Assert.IsTrue(_player.GetComponent<CharacterController>().isGrounded, "player should stand on the ground");
        }

        IEnumerator PressJumpOneFrame()
        {
            _input.JumpPressed = true;
            yield return null;
            _input.JumpPressed = false;
        }

        [UnityTest]
        public IEnumerator Jump_ReachesJumpHeight_AndLands()
        {
            yield return new WaitForSeconds(0.3f);
            float groundY = _player.transform.position.y;
            yield return PressJumpOneFrame();
            float apex = groundY;
            for (float t = 0f; t < 1.2f; t += Time.deltaTime)
            {
                apex = Mathf.Max(apex, _player.transform.position.y);
                yield return null;
            }
            float height = apex - groundY;
            Debug.Log($"[PLAYER_TEST] jump apex {height:F2} m");
            Assert.AreEqual(_settings.jumpHeight, height, 0.12f);
            Assert.IsTrue(_controller.IsGrounded, "player should land again");
            Assert.AreEqual(groundY, _player.transform.position.y, 0.05f);
        }

        [UnityTest]
        public IEnumerator Jump_NoDoubleJumpInTheAir()
        {
            yield return new WaitForSeconds(0.3f);
            float groundY = _player.transform.position.y;
            int jumps = 0;
            _controller.Jumped += () => jumps++;
            yield return PressJumpOneFrame();
            yield return new WaitForSeconds(0.25f);  // in the air, past coyote time
            yield return PressJumpOneFrame();
            float apex = groundY;
            for (float t = 0f; t < 1.2f; t += Time.deltaTime)
            {
                apex = Mathf.Max(apex, _player.transform.position.y);
                yield return null;
            }
            Assert.AreEqual(1, jumps, "second press in the air must not jump");
            Assert.LessOrEqual(apex - groundY, _settings.jumpHeight + 0.12f);
        }

        [UnityTest]
        public IEnumerator Movement_IsCameraRelative()
        {
            _camera.transform.rotation = Quaternion.Euler(20f, 90f, 0f); // camera looks towards +X
            yield return new WaitForSeconds(0.2f);
            _input.Move = Vector2.up;
            Vector3 delta = default;
            yield return MeasureSpeed(0.5f, 0.5f, (s, d) => delta = d);
            Assert.Greater(delta.x, 0.5f);
            Assert.Less(Mathf.Abs(delta.z), 0.05f);
            Assert.Greater(Vector3.Dot(_player.transform.forward, Vector3.right), 0.99f, "body should face the move direction");
        }
    }
}
