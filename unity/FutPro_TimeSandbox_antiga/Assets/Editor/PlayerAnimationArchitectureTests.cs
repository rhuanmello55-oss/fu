using System;
using FutPro;
using UnityEditor;
using UnityEngine;

namespace FutPro.Editor
{
    public sealed class PlayerAnimationArchitectureTests
    {
        static int assertions;

        [MenuItem("FUT PRO/Animation Rebuild/Run Automated Tests")]
        public static void Run()
        {
            new PlayerAnimationArchitectureTests().RunAssertions();
        }

        void RunAssertions()
        {
            assertions = 0;
            try
            {
                TestEightDirectionsAndSpeedBands();
                TestExplicitActionsAndOrigins();
                TestOneShotLifecycleAndPriority();
                TestClipCoverageAndKnownGaps();
                Debug.Log("[AnimationRebuild] PASS: " + assertions + " assertions. Covers motion classification, explicit action sources, one-shot lifecycle, and clip coverage.");
            }
            catch (Exception exception)
            {
                Debug.LogError("[AnimationRebuild] FAIL after " + assertions + " assertions: " + exception);
                throw;
            }
        }

        void TestEightDirectionsAndSpeedBands()
        {
            Assert(Motion(0f, 2f, 2f).State == PlayerAnimationState.Jog, "forward jog");
            Assert(Motion(0f, -2f, 2f).State == PlayerAnimationState.Backward, "backward");
            Assert(Motion(2f, 0f, 2f).State == PlayerAnimationState.StrafeRight, "right strafe");
            Assert(Motion(-2f, 0f, 2f).State == PlayerAnimationState.StrafeLeft, "left strafe");
            Assert(Motion(2f, 2f, 2.83f).State == PlayerAnimationState.DirectionChange, "forward-right diagonal");
            Assert(Motion(-2f, 2f, 2.83f).State == PlayerAnimationState.DirectionChange, "forward-left diagonal");
            Assert(Motion(2f, -2f, 2.83f).State == PlayerAnimationState.DirectionChange, "backward-right diagonal");
            Assert(Motion(-2f, -2f, 2.83f).State == PlayerAnimationState.DirectionChange, "backward-left diagonal");
            Assert(Motion(0f, 0f, 0.8f).State == PlayerAnimationState.Walk, "walk band");
            Assert(Motion(0f, 0f, 4f).State == PlayerAnimationState.Run, "run band");
            Assert(Motion(0f, 0f, 5.8f).State == PlayerAnimationState.Sprint, "sprint band");

            var stop = new PlayerLocomotion();
            stop.Evaluate(Player(0f, 2f, 2f, null));
            Assert(stop.Evaluate(Player(0f, 0f, 0f, null)).State == PlayerAnimationState.Stop, "moving-to-stop edge");
        }

        void TestExplicitActionsAndOrigins()
        {
            var actions = new PlayerActionController();
            var match = new MatchState { control = 4 };
            var controlled = Player(0f, 0f, 0f, "passe");
            controlled.index = 4;
            var request = actions.Evaluate(controlled, false, false, match);
            Assert(request.State == PlayerAnimationState.Pass && request.Origin == PlayerAnimationActionOrigin.ControlledPlayer, "controlled pass origin");

            controlled.index = 7;
            request = actions.Evaluate(controlled, false, false, match);
            Assert(request.State == PlayerAnimationState.Pass && request.Origin == PlayerAnimationActionOrigin.MatchAI, "AI pass origin");

            var noActionNearBall = Player(0f, 0f, 0f, null);
            request = actions.Evaluate(noActionNearBall, true, false, match);
            Assert(!request.IsValid, "no action is inferred from possession or proximity");

            noActionNearBall.action = "drible";
            request = actions.Evaluate(noActionNearBall, false, false, match);
            Assert(!request.IsValid, "dribble requires possession");
            request = actions.Evaluate(noActionNearBall, true, false, match);
            Assert(request.State == PlayerAnimationState.Dribble, "explicit dribble with possession");

            var keeper = Player(0f, 0f, 0f, "mergulho");
            request = actions.Evaluate(keeper, false, true, match);
            Assert(request.State == PlayerAnimationState.KeeperDive && request.Origin == PlayerAnimationActionOrigin.GoalkeeperLogic, "goalkeeper action origin");
        }

        void TestOneShotLifecycleAndPriority()
        {
            var machine = new PlayerAnimationStateMachine();
            machine.Commit(PlayerAnimationState.Pass);
            var none = new PlayerAnimationActionRequest(PlayerAnimationState.None, PlayerAnimationActionOrigin.None, null);
            Assert(machine.Resolve(PlayerAnimationState.Idle, none, true) == PlayerAnimationState.Pass, "pass held until clip completion");
            Assert(machine.Resolve(PlayerAnimationState.Idle, none, false) == PlayerAnimationState.Idle, "completed action returns to locomotion");

            var tackle = new PlayerAnimationActionRequest(PlayerAnimationState.Tackle, PlayerAnimationActionOrigin.MatchAI, "carrinho");
            Assert(machine.Resolve(PlayerAnimationState.Idle, tackle, true) == PlayerAnimationState.Tackle, "higher-priority tackle can interrupt");
            var pass = new PlayerAnimationActionRequest(PlayerAnimationState.Pass, PlayerAnimationActionOrigin.MatchAI, "passe");
            machine.Commit(PlayerAnimationState.Shoot);
            Assert(machine.Resolve(PlayerAnimationState.Idle, pass, true) == PlayerAnimationState.Shoot, "lower-priority action does not interrupt");
            Assert(machine.Resolve(PlayerAnimationState.Idle, pass, false) == PlayerAnimationState.Pass, "new action starts after current completes");
        }

        void TestClipCoverageAndKnownGaps()
        {
            string state;
            float rate;
            bool dedicated;
            var motion = new PlayerLocomotionFrame(PlayerAnimationState.Jog, 2.6f, 2.6f, 0f);
            Assert(PlayerAnimationController.ResolveControllerState(PlayerAnimationState.Jog, motion, false, out state, out rate, out dedicated) && state == "Run" && dedicated, "forward jog has installed clip");
            Assert(!PlayerAnimationController.ResolveControllerState(PlayerAnimationState.Walk, motion, false, out state, out rate, out dedicated), "walk is an explicit clip gap");
            Assert(!PlayerAnimationController.ResolveControllerState(PlayerAnimationState.StrafeLeft, motion, false, out state, out rate, out dedicated), "left strafe is an explicit clip gap");
            Assert(!PlayerAnimationController.ResolveControllerState(PlayerAnimationState.StrafeRight, motion, false, out state, out rate, out dedicated), "right strafe is an explicit clip gap");
            Assert(!PlayerAnimationController.ResolveControllerState(PlayerAnimationState.Backward, motion, false, out state, out rate, out dedicated), "backward is an explicit clip gap");
            Assert(PlayerAnimationController.ResolveControllerState(PlayerAnimationState.Sprint, motion, false, out state, out rate, out dedicated) && state == "Run" && !dedicated, "sprint is disclosed forward-jog fallback");
            Assert(PlayerAnimationController.ResolveControllerState(PlayerAnimationState.KeeperSidestep, motion, true, out state, out rate, out dedicated) && state == "Sidestep" && dedicated, "goalkeeper sidestep clip exists");
        }

        PlayerLocomotionFrame Motion(float vx, float vz, float speed)
        {
            var player = Player(0f, vx, vz, null);
            player.speed = speed;
            return new PlayerLocomotion().Evaluate(player);
        }

        MatchPlayer Player(float direction, float vx, float vz, string action)
        {
            return new MatchPlayer { team = 0, index = 0, dir = direction, vx = vx, vz = vz,
                                     speed = Mathf.Sqrt(vx * vx + vz * vz), action = action };
        }

        void Assert(bool condition, string name)
        {
            assertions++;
            if (!condition) throw new InvalidOperationException("Assertion failed: " + name);
        }
    }
}
