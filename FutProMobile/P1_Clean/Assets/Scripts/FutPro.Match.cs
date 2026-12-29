using UnityEngine;
using FutPro.Gameplay;

namespace FutPro
{
    public class MatchPlayer
    {
        public PlayerDto info;
        public int team;
        public int index;
        public float x;
        public float z;
        public float vx;
        public float vz;
        public float homeX;
        public float homeZ;
        public float dir;
        public float speed;
        public string action;
        public float actionTime;
        public float think;
        // Fase 7B: contato pendente individual (independente por jogador).
        public bool pendingActive;
        public string pendingAction;
        public string pendingKind;
        public int pendingToken;
        public float pendingTargetX;
        public float pendingTargetZ;
        public float pendingSpeed;
        public float pendingLift;
        public float pendingCurve;
        public int pendingReceiver = -1;
        public float pendingAge;
    }

    public class MatchState
    {
        public MatchPlayer[] players = new MatchPlayer[22];
        public float ballX;
        public float ballZ;
        public float ballVx;
        public float ballVz;
        public float ballY = 0.22f;
        public float ballVy;
        public int owner = -1;
        public string phase = "primeiro";
        public float time;
        public float duration = 180f;
        public int homeGoals;
        public int awayGoals;
        public int control = 9;
        public float inputX;
        public float inputZ;
        public bool sprint;
        public int mentality;
        public string banner;
        public float bannerUntil;
        public int lastTouch = -1;
        public float freezeUntil;
        public float switchLock;
        public float stealLock;
        public float dribbleLock;
        // Fase 7B: contato/curva da bola solta.
        public int contactSeq;
        public float ballCurve;
        public int passReceiver = -1;
        public int touchLockSlot = -1;
        public float touchLockUntil;
    }

    public static class MatchSim
    {
        public const float HalfLength = 50f;
        public const float HalfWidth = 34f;
        public const float GoalHalf = 3.66f;
        public const float GoalHeight = 2.44f;
        public const float BallRadius = 0.22f;

        static readonly float[] HomeX = { -47, -30, -30, -27, -27, -15, 0, 0, 20, 24, 20 };
        static readonly float[] HomeZ = { 0, -9, 9, -24, 24, 0, -12, 12, -16, 0, 16 };

        public static MatchState Create(PlayerDto[] home, PlayerDto[] away)
        {
            var match = new MatchState();
            for (var team = 0; team < 2; team++)
            {
                var source = team == 0 ? home : away;
                var sign = team == 0 ? 1f : -1f;
                for (var i = 0; i < 11; i++)
                {
                    var slot = team * 11 + i;
                    match.players[slot] = new MatchPlayer
                    {
                        info = source[i],
                        team = team,
                        index = i,
                        x = HomeX[i] * sign,
                        z = HomeZ[i] * sign,
                        homeX = HomeX[i] * sign,
                        homeZ = HomeZ[i] * sign,
                        dir = sign > 0f ? Mathf.PI * 0.5f : -Mathf.PI * 0.5f
                    };
                }
            }
            KickOff(match, 9);
            return match;
        }

        public static void Step(MatchState match, float delta)
        {
            if (match.phase != "primeiro" && match.phase != "segundo") return;
            var stepStart = Time.realtimeSinceStartup;
            var dt = Mathf.Clamp(delta, 0f, 0.05f);
            match.time += dt;
            if (match.phase == "primeiro" && match.time >= match.duration * 0.5f)
            {
                match.time = match.duration * 0.5f;
                match.phase = "intervalo";
                match.banner = "INTERVALO";
                match.bannerUntil = match.time + 2f;
                return;
            }
            if (match.time >= match.duration)
            {
                match.time = match.duration;
                match.phase = "fim";
                match.banner = "FIM DE JOGO";
                match.bannerUntil = match.time + 3f;
                return;
            }

            if (match.switchLock > 0f) match.switchLock -= dt;
            if (match.stealLock > 0f) match.stealLock -= dt;
            if (match.dribbleLock > 0f) match.dribbleLock -= dt;

            var frozen = match.time < match.freezeUntil;
            for (var i = 0; i < match.players.Length; i++)
            {
                var player = match.players[i];
                if (player.actionTime > 0f)
                    player.actionTime = Mathf.Max(0f, player.actionTime - dt);
                if (player.action == "drible" && match.owner != i)
                    player.actionTime = 0f;
                if (player.actionTime <= 0f)
                    player.action = null;
                if (player.think > 0f) player.think -= dt;
                if (frozen)
                {
                    player.vx = player.vz = 0f;
                    player.speed = 0f;
                    continue;
                }
                Drive(match, i, dt);
            }

            ResolvePlayerOverlaps(match);

            if (frozen) return;

            UpdatePendingContacts(match, dt);
            if (match.owner >= 0) CarryBall(match, dt);
            else FreeBall(match, dt);

            AutoSwitch(match);
            AiTelemetry.EndStep(Time.realtimeSinceStartup - stepStart);
        }

        // Lightweight deterministic body separation. Gameplay remains the
        // authority; this only removes impossible interpenetration between
        // nearby players after their individual movement decisions.
        static void ResolvePlayerOverlaps(MatchState match)
        {
            const float minDistance = 0.72f;
            for (var i = 0; i < match.players.Length; i++)
            {
                var a = match.players[i];
                for (var j = i + 1; j < match.players.Length; j++)
                {
                    var b = match.players[j];
                    var dx = b.x - a.x;
                    var dz = b.z - a.z;
                    var sqr = dx * dx + dz * dz;
                    if (sqr >= minDistance * minDistance) continue;

                    var distance = Mathf.Sqrt(sqr);
                    var nx = distance > 0.001f ? dx / distance : (i % 2 == 0 ? 1f : -1f);
                    var nz = distance > 0.001f ? dz / distance : 0f;
                    var push = (minDistance - distance) * 0.5f;
                    a.x = Mathf.Clamp(a.x - nx * push, -HalfLength + 0.4f, HalfLength - 0.4f);
                    a.z = Mathf.Clamp(a.z - nz * push, -HalfWidth + 0.4f, HalfWidth - 0.4f);
                    b.x = Mathf.Clamp(b.x + nx * push, -HalfLength + 0.4f, HalfLength - 0.4f);
                    b.z = Mathf.Clamp(b.z + nz * push, -HalfWidth + 0.4f, HalfWidth - 0.4f);
                }
            }
        }

        // Fase 7B: Kick apenas agenda o contato (animação primeiro); a bola é
        // lançada por TryExecutePendingContact no momento do contato.
        public static bool Kick(MatchState match, string kind)
        {
            if (match == null || match.owner != match.control || match.time < match.freezeUntil) return false;
            var player = match.players[match.control];
            if (player.pendingActive) return false;
            var shoot = kind != null && kind.StartsWith("chute") || kind == "super_chute" || kind == "cavadinha";
            float x;
            float z;
            float speed;
            float lift;
            float curve = 0f;
            var receiver = -1;
            if (shoot)
            {
                var goalX = player.team == 0 ? HalfLength : -HalfLength;
                var aim = Mathf.Clamp(match.inputZ, -1f, 1f);
                x = goalX;
                if (UseModularGameplay)
                {
                    var shotKind = kind == "chute_colocado" ? ShotKind.Finesse
                        : kind == "super_chute" ? ShotKind.Power
                        : kind == "cavadinha" ? ShotKind.Chip
                        : kind == "cabeceio" ? ShotKind.Header
                        : ShotKind.Normal;
                    z = Mathf.Clamp(player.z * 0.2f + aim * 2.8f, -3.1f, 3.1f);
                    var traj = PassingAndShooting.ComputeShot(
                        new Vector3(player.x, 0f, player.z),
                        new Vector3(x, 0f, z),
                        shotKind,
                        player.info != null ? player.info.chute : 70);
                    speed = new Vector2(traj.velocity.x, traj.velocity.z).magnitude;
                    lift = traj.velocity.y;
                }
                else
                {
                    var power = 22f + player.info.chute * 0.08f + (match.sprint ? 3f : 0f);
                    var error = 0.75f;
                if (kind == "chute_colocado")
                {
                    speed = power * 0.82f;
                    lift = 2.6f;
                    z = Mathf.Clamp(player.z * 0.18f + aim * 2.6f, -2.7f, 2.7f);
                    error = 0.35f;
                }
                else if (kind == "super_chute")
                {
                    speed = power * 1.28f;
                    lift = 2.2f;
                    z = Mathf.Clamp(player.z * 0.22f + aim * 3.1f, -3.3f, 3.3f);
                    error = 1.25f;
                }
                else if (kind == "chute_folha")
                {
                    speed = power * 0.95f;
                    lift = 2.0f;
                    z = Mathf.Clamp(player.z * 0.18f + aim * 2.4f, -3.0f, 3.0f);
                    curve = (aim >= 0f ? 1f : -1f) * 5.5f;
                    error = 1.0f;
                }
                else if (kind == "cavadinha")
                {
                    speed = power * 0.55f;
                    lift = 6.8f;
                    z = Mathf.Clamp(player.z * 0.15f + aim * 2.0f, -2.6f, 2.6f);
                    error = 0.9f;
                }
                else
                {
                    speed = power;
                    lift = Mathf.Abs(aim) > 0.55f ? 2.4f : 3.6f + player.info.chute * 0.012f;
                    z = Mathf.Clamp(player.z * 0.18f + aim * 2.8f, -3.1f, 3.1f);
                }
                // Precisão: atributo do jogador menos penalidade por finalizar em movimento.
                error *= 1.3f - player.info.chute * 0.005f;
                error += player.speed * 0.10f + (match.sprint ? 0.35f : 0f);
                z += Random.Range(-error, error);
                }
            }
            else
            {
                var through = kind == "enfiada" || kind == "enfiada_alta";
                var mate = PickPassTarget(match, player, through, kind == "passe_longo", kind == "cruzamento");
                if (mate < 0) return false;
                receiver = mate;
                var target = match.players[mate];
                var attack = player.team == 0 ? 1f : -1f;
                float lead;
                switch (kind)
                {
                    case "enfiada": lead = 5.5f + target.speed * 0.35f; speed = 18f + player.info.passe * 0.05f; lift = 2.1f; break;
                    case "enfiada_alta": lead = 5.0f + target.speed * 0.3f; speed = 19f + player.info.passe * 0.05f; lift = 3.6f; break;
                    case "passe_longo": lead = 2.0f; speed = 20f + player.info.passe * 0.06f; lift = 3.4f; break;
                    case "passe_rasteiro": lead = 0.8f; speed = 17f + player.info.passe * 0.055f; lift = 0.12f; break;
                    case "passe_elevado": lead = 1.6f; speed = 15f + player.info.passe * 0.045f; lift = 3.2f; break;
                    case "cruzamento":
                        lead = 0f;
                        speed = 17f + player.info.passe * 0.05f;
                        lift = 4.4f;
                        break;
                    default: // passe / passe_curto
                        lead = 1.1f; speed = 13.5f + player.info.passe * 0.045f; lift = 0.85f; break;
                }
                if (kind == "cruzamento")
                {
                    // Alvo: zona de gol, não o pé do companheiro.
                    x = attack * (HalfLength - 6.5f);
                    z = Mathf.Clamp(target.z * 0.3f + match.inputZ * 1.5f, -3.2f, 3.2f);
                }
                else
                {
                    x = target.x + attack * lead;
                    z = target.z + target.vz * 0.18f;
                }
                // Precisão do passe pelo atributo: erro lateral no alvo.
                var dist = Mathf.Sqrt((x - player.x) * (x - player.x) + (z - player.z) * (z - player.z));
                var spread = (100f - player.info.passe) * 0.018f * (dist / 15f);
                z += Random.Range(-spread, spread);
            }
            BeginPendingKick(match, match.control, kind, shoot ? "chute" : "passe", x, z, speed, lift, curve, receiver);
            player.action = shoot ? "chute" : "passe";
            player.actionTime = shoot ? 0.42f : 0.40f;
            return true;
        }

        static void BeginPendingKick(MatchState match, int slot, string kind, string action,
            float x, float z, float speed, float lift, float curve, int receiver)
        {
            var player = match.players[slot];
            match.contactSeq++;
            player.pendingActive = true;
            player.pendingAction = action;
            player.pendingKind = kind;
            player.pendingToken = match.contactSeq;
            player.pendingTargetX = x;
            player.pendingTargetZ = z;
            player.pendingSpeed = speed;
            player.pendingLift = lift;
            player.pendingCurve = curve;
            player.pendingReceiver = receiver;
            player.pendingAge = 0f;
        }

        static void CancelPending(MatchPlayer player)
        {
            player.pendingActive = false;
            player.pendingAction = null;
            player.pendingKind = null;
            player.pendingReceiver = -1;
            player.pendingAge = 0f;
        }

        // Chamado pelo FutProActor no contato (Animation Event/marcador) ou pelo
        // failsafe da simulação. Token impede evento antigo/duplicado.
        public static bool TryExecutePendingContact(MatchState match, int slot, int token)
        {
            return TryExecutePendingContact(match, slot, token, false);
        }

        static bool TryExecutePendingContact(MatchState match, int slot, int token, bool ignoreAction)
        {
            if (match == null || slot < 0 || slot >= match.players.Length) return false;
            var player = match.players[slot];
            if (!player.pendingActive || player.pendingToken != token) return false;
            if (match.phase != "primeiro" && match.phase != "segundo") { CancelPending(player); return false; }
            if (match.time < match.freezeUntil) { CancelPending(player); return false; }
            if (match.owner != slot) { CancelPending(player); return false; }
            if (!ignoreAction && player.action != player.pendingAction) { CancelPending(player); return false; }
            var kind = player.pendingKind;
            var x = player.pendingTargetX;
            var z = player.pendingTargetZ;
            var speed = player.pendingSpeed;
            var lift = player.pendingLift;
            var curve = player.pendingCurve;
            var receiver = player.pendingReceiver;
            CancelPending(player);
            KickToward(match, slot, x, z, speed, lift, curve, receiver);
            return true;
        }

        static void UpdatePendingContacts(MatchState match, float dt)
        {
            for (var i = 0; i < match.players.Length; i++)
            {
                var player = match.players[i];
                if (!player.pendingActive) continue;
                // Cancela se perdeu a bola ou se outra ação assumiu; ação expirada
                // (null) apenas aguarda o failsafe abaixo.
                if (match.owner != i || (player.action != null && player.action != player.pendingAction))
                {
                    CancelPending(player);
                    continue;
                }
                player.pendingAge += dt;
                var def = BallContactDefinitions.ForAction(player.pendingAction);
                var failsafe = def != null ? def.FailsafeSeconds : 0.65f;
                if (player.pendingAge >= failsafe)
                    TryExecutePendingContact(match, i, player.pendingToken, true);
            }
        }

        public static bool Dribble(MatchState match, string kind)
        {
            if (match == null || match.owner != match.control || match.dribbleLock > 0f || match.time < match.freezeUntil) return false;
            var player = match.players[match.control];
            var forward = new Vector2(Mathf.Sin(player.dir), Mathf.Cos(player.dir));
            var right = new Vector2(Mathf.Cos(player.dir), -Mathf.Sin(player.dir));
            Vector2 burst;
            if (kind == "esquerda") burst = -right;
            else if (kind == "direita") burst = right;
            else if (kind == "tras") burst = -forward;
            else if (kind == "frente") burst = forward;
            else burst = (forward + right * (Random.value > 0.5f ? 0.7f : -0.7f)).normalized;
            var skill = 3.4f + player.info.drible * 0.02f;
            player.vx += burst.x * skill;
            player.vz += burst.y * skill;
            // Fase 2: Impulso físico na bola ao driblar (sem teleporte instantâneo)
            match.ballVx = player.vx + burst.x * 3.8f;
            match.ballVz = player.vz + burst.y * 3.8f;
            player.action = "drible";
            player.actionTime = 0.38f;
            match.dribbleLock = 0.42f;
            match.stealLock = 0.28f;
            return true;
        }

        public static void Slide(MatchState match)
        {
            if (match == null || match.owner == match.control || match.time < match.freezeUntil) return;
            var player = match.players[match.control];
            player.action = "carrinho";
            player.actionTime = 0.55f;
            player.vx += Mathf.Sin(player.dir) * 7.5f;
            player.vz += Mathf.Cos(player.dir) * 7.5f;
            if (match.owner >= 0)
            {
                var owner = match.players[match.owner];
                if (owner.team != player.team && Distance(player, owner) < 1.7f)
                    Steal(match, match.control);
            }
            else if (DistanceToBall(player, match) < 1.45f && match.ballY < 1.1f)
            {
                match.owner = match.control;
                match.lastTouch = match.control;
                match.ballVx = match.ballVz = 0f;
            }
        }

        public static void Switch(MatchState match)
        {
            if (match == null) return;
            match.control = BestSwitch(match, true);
            match.switchLock = 0.35f;
        }

        public static void StartSecondHalf(MatchState match)
        {
            match.phase = "segundo";
            match.time = match.duration * 0.5f;
            KickOff(match, 20);
        }

        static void Drive(MatchState match, int index, float dt)
        {
            var player = match.players[index];
            var aiStart = Time.realtimeSinceStartup;
            var beforePosition = new Vector2(player.x, player.z);
            var beforeDirection = player.dir;
            var beforeState = player.action ?? "locomotion";
            float targetX;
            float targetZ;
            float maxSpeed;
            var pace = Pace(player);
            var reason = index == match.control ? "controlled_input" : "formation";
            if (index == match.control)
            {
                // Input is already normalized by the joystick layer: X=horizontal,
                // Z=vertical. Drive directly from that vector so diagonals preserve
                // their direction and releasing the stick produces a clean stop.
                var input = Vector2.ClampMagnitude(new Vector2(match.inputX, match.inputZ), 1f);
                var push = input.magnitude;
                var sprint = match.sprint && push > 0.12f;
                var walkOrRun = push < 0.55f ? 0.58f : 1f;
                maxSpeed = pace * (sprint ? 1.42f : walkOrRun) * push;
                if (push <= 0.04f)
                {
                    player.vx = 0f;
                    player.vz = 0f;
                    player.speed = 0f;
                }
                targetX = player.x + input.x;
                targetZ = player.z + input.y;
            }
            else
            {
                Think(match, player, out targetX, out targetZ, out maxSpeed);
                var owner = match.owner >= 0 ? match.players[match.owner] : null;
                if (player.index == 0) reason = "goalkeeper";
                else if (owner != null && owner.team != player.team && DistanceToBall(player, match) < 16f) reason = "press_ball_carrier";
                else if (owner == null && DistanceToBall(player, match) < 18f && Nearest(match, player.team) == Slot(player)) reason = "chase_free_ball";
                else if (owner != null && owner.team == player.team && match.owner == Slot(player)) reason = "on_ball";
                else reason = "formation_support";
            }

            AiTelemetry.Record(match, index, targetX, targetZ, reason, Time.realtimeSinceStartup - aiStart,
                beforePosition, beforeDirection, beforeState);

            var dx = targetX - player.x;
            var dz = targetZ - player.z;
            var dist = Mathf.Sqrt(dx * dx + dz * dz);
            var desiredVx = 0f;
            var desiredVz = 0f;
            if (dist > 0.05f && maxSpeed > 0.05f)
            {
                var arrive = Mathf.Clamp01(dist / 2.4f);
                desiredVx = dx / dist * maxSpeed * arrive;
                desiredVz = dz / dist * maxSpeed * arrive;
            }
            // Fase 1: Aceleração/frenagem realista + perda de velocidade em giros fechados
            var wantSpeed = Mathf.Sqrt(desiredVx * desiredVx + desiredVz * desiredVz);
            var turnPenalty = 1f;
            if (player.speed > 2.5f && wantSpeed > 0.5f)
            {
                var curDir = new Vector2(player.vx, player.vz).normalized;
                var wantDir = new Vector2(desiredVx, desiredVz).normalized;
                var dot = Vector2.Dot(curDir, wantDir);
                turnPenalty = Mathf.Lerp(0.55f, 1f, (dot + 1f) * 0.5f);
            }
            var accel = wantSpeed > player.speed ? 11.5f * turnPenalty : 18.5f;
            player.vx = Mathf.MoveTowards(player.vx, desiredVx * turnPenalty, accel * dt);
            player.vz = Mathf.MoveTowards(player.vz, desiredVz * turnPenalty, accel * dt);
            player.x = Mathf.Clamp(player.x + player.vx * dt, -HalfLength + 0.4f, HalfLength - 0.4f);
            player.z = Mathf.Clamp(player.z + player.vz * dt, -HalfWidth + 0.4f, HalfWidth - 0.4f);
            ApplyBodySeparation(match, index);
            player.speed = Mathf.Sqrt(player.vx * player.vx + player.vz * player.vz);
            if (player.speed > 0.35f)
            {
                var want = Mathf.Atan2(player.vx, player.vz);
                var turnRate = Mathf.Lerp(12f, 5.5f, Mathf.Clamp01(player.speed / 9f));
                player.dir = Mathf.LerpAngle(player.dir * Mathf.Rad2Deg, want * Mathf.Rad2Deg, 1f - Mathf.Exp(-turnRate * dt)) * Mathf.Deg2Rad;
            }
            AiTelemetry.AfterDrive(match, index, new Vector2(player.x, player.z), player.dir, player.action ?? "locomotion", dt);
        }

        static void ApplyBodySeparation(MatchState match, int index)
        {
            var p = match.players[index];
            const float minDist = 0.78f;
            for (var i = 0; i < match.players.Length; i++)
            {
                if (i == index) continue;
                var other = match.players[i];
                var dx = p.x - other.x;
                var dz = p.z - other.z;
                var d2 = dx * dx + dz * dz;
                if (d2 > 0.0001f && d2 < minDist * minDist)
                {
                    var d = Mathf.Sqrt(d2);
                    var push = (minDist - d) * 0.5f;
                    p.x = Mathf.Clamp(p.x + (dx / d) * push, -HalfLength + 0.4f, HalfLength - 0.4f);
                    p.z = Mathf.Clamp(p.z + (dz / d) * push, -HalfWidth + 0.4f, HalfWidth - 0.4f);
                }
            }
        }

        static void Think(MatchState match, MatchPlayer player, out float targetX, out float targetZ, out float maxSpeed)
        {
            var pace = Pace(player);
            maxSpeed = pace * 0.86f;
            var sign = player.team == 0 ? 1f : -1f;
            var attackX = sign * HalfLength;
            if (player.index == 0)
            {
                KeepGoal(match, player, out targetX, out targetZ, out maxSpeed);
                return;
            }

            var owner = match.owner >= 0 ? match.players[match.owner] : null;
            var ourBall = owner != null && owner.team == player.team;
            var theirBall = owner != null && owner.team != player.team;
            var nearest = Nearest(match, player.team) == Slot(player);
            var ballDist = DistanceToBall(player, match);

            if (match.owner == Slot(player))
            {
                OnBallAi(match, player, attackX, out targetX, out targetZ, out maxSpeed);
                return;
            }

            if (theirBall && nearest && ballDist < 16f)
            {
                targetX = owner.x;
                targetZ = owner.z;
                maxSpeed = pace * 0.98f;
                if (ballDist < 1.15f && match.stealLock <= 0f) TryTackle(match, Slot(player));
                return;
            }

            if (match.owner < 0 && nearest && ballDist < 18f)
            {
                targetX = match.ballX + match.ballVx * 0.18f;
                targetZ = match.ballZ + match.ballVz * 0.18f;
                maxSpeed = pace;
                return;
            }

            var shiftX = Mathf.Clamp(match.ballX * 0.34f, -18f, 18f);
            var shiftZ = Mathf.Clamp(match.ballZ * 0.28f, -10f, 10f);
            var mentality = player.team == 0 ? match.mentality * 6.5f : -match.mentality * 2.5f;
            targetX = player.homeX + shiftX + mentality;
            targetZ = player.homeZ + shiftZ;

            // Fase 4: Apoio ofensivo / infiltração quando o time tem a posse
            if (ourBall && player.index >= 7)
            {
                targetX += sign * (player.index >= 9 ? 9.5f : 6f);
                maxSpeed = pace * 0.94f;
            }
            // Fase 4: Compactação defensiva e cobertura do segundo marcador
            else if (theirBall)
            {
                if (player.index <= 4)
                {
                    targetX -= sign * 5.5f;
                    targetZ = Mathf.Lerp(targetZ, match.ballZ * 0.55f, 0.35f);
                    maxSpeed = pace * 0.90f;
                }
                else if (ballDist < 22f)
                {
                    // Cobertura: fecha a linha de passe entre o portador e o próprio gol
                    var ownGoalX = -sign * HalfLength;
                    targetX = Mathf.Lerp(owner.x, ownGoalX, 0.32f);
                    targetZ = Mathf.Lerp(owner.z, 0f, 0.25f) + (player.homeZ * 0.25f);
                    maxSpeed = pace * 0.92f;
                }
            }
            {
                targetX -= sign * 3.5f;
            }
            targetX = Mathf.Clamp(targetX, -HalfLength + 2f, HalfLength - 2f);
            targetZ = Mathf.Clamp(targetZ, -HalfWidth + 2f, HalfWidth - 2f);
        }

        public static bool UseModularGameplay = true;

        static void KeepGoal(MatchState match, MatchPlayer keeper, out float targetX, out float targetZ, out float maxSpeed)
        {
            var sign = keeper.team == 0 ? 1f : -1f;
            var line = -sign * 47.2f;
            if (UseModularGameplay)
            {
                var pos = GoalkeeperAI.ComputeGoalPosition(line, new Vector3(match.ballX, match.ballY, match.ballZ));
                targetX = pos.x;
                targetZ = pos.z;
            }
            else
            {
                targetX = line;
                targetZ = Mathf.Clamp(match.ballZ * 0.42f, -3.4f, 3.4f);
            }
            maxSpeed = Pace(keeper) * 0.78f;

            var ballComing = keeper.team == 0 ? match.ballVx < -6f : match.ballVx > 6f;
            var towardGoal = Mathf.Abs(match.ballX + sign * HalfLength) < 16f;
            if (match.owner < 0 && towardGoal && ballComing)
            {
                var timeToLine = Mathf.Abs((line - match.ballX) / match.ballVx);
                if (timeToLine > 0f && timeToLine < 0.85f)
                {
                    var predictedZ = match.ballZ + match.ballVz * timeToLine;
                    targetZ = Mathf.Clamp(predictedZ, -4.2f, 4.2f);
                    maxSpeed = Pace(keeper) * 1.15f;
                    if (Mathf.Abs(predictedZ - keeper.z) > 0.7f) keeper.action = "mergulho";
                    else keeper.action = "defesa";
                    keeper.actionTime = 0.4f;
                }
            }

            if (match.owner < 0 && DistanceToBall(keeper, match) < 2.6f && Mathf.Abs(keeper.x + sign * HalfLength) < 12f)
            {
                targetX = match.ballX;
                targetZ = match.ballZ;
                maxSpeed = Pace(keeper);
            }

            if (match.owner == Slot(keeper))
            {
                if (keeper.think <= 0f)
                {
                    var outlet = BestOutlet(match, keeper.team, Slot(keeper));
                    if (outlet >= 0)
                    {
                        var mate = match.players[outlet];
                        BeginPendingKick(match, Slot(keeper), "reposicao", "reposicao", mate.x, mate.z, 15f, 2.4f, 0f, outlet);
                        keeper.action = "reposicao";
                        keeper.actionTime = 0.45f;
                    }
                    keeper.think = 0.8f;
                }
            }
        }

        static void OnBallAi(MatchState match, MatchPlayer player, float attackX, out float targetX, out float targetZ, out float maxSpeed)
        {
            maxSpeed = Pace(player) * 0.9f;
            targetX = player.x + (player.team == 0 ? 6f : -6f);
            targetZ = player.z * 0.82f;
            if (player.think > 0f) return;
            player.think = 0.38f + Random.Range(0f, 0.22f);

            var goalDist = Mathf.Abs(attackX - player.x);
            var pressed = Pressed(match, player);
            if (goalDist < 18f && Mathf.Abs(player.z) < 16f && Random.value < 0.55f)
            {
                var z = Mathf.Clamp(player.z * 0.2f + Random.Range(-1.6f, 1.6f), -3f, 3f);
                BeginPendingKick(match, Slot(player), "chute", "chute", attackX, z, 20f + player.info.chute * 0.06f, 3.4f, 0f, -1);
                player.action = "chute";
                player.actionTime = 0.42f;
                return;
            }
            if (pressed || Random.value < 0.34f)
            {
                var mate = PickPassTarget(match, player, goalDist > 22f);
                if (mate >= 0)
                {
                    var target = match.players[mate];
                    BeginPendingKick(match, Slot(player), "passe", "passe", target.x, target.z, 14.5f + player.info.passe * 0.04f, 1.1f, 0f, mate);
                    player.action = "passe";
                    player.actionTime = 0.4f;
                }
            }
        }

        static void CarryBall(MatchState match, float dt)
        {
            var owner = match.players[match.owner];
            var reach = owner.action == "drible" ? 0.72f : 0.48f;
            var wantX = owner.x + Mathf.Sin(owner.dir) * reach;
            var wantZ = owner.z + Mathf.Cos(owner.dir) * reach;
            match.ballX = Mathf.Lerp(match.ballX, wantX, 1f - Mathf.Exp(-18f * dt));
            match.ballZ = Mathf.Lerp(match.ballZ, wantZ, 1f - Mathf.Exp(-18f * dt));
            match.ballY = BallRadius + Mathf.Abs(Mathf.Sin(match.time * 14f)) * (owner.speed > 2f ? 0.05f : 0.01f);
            match.ballVx = owner.vx;
            match.ballVz = owner.vz;
            match.ballVy = 0f;
            match.lastTouch = match.owner;

            if (match.stealLock > 0f) return;
            for (var i = 0; i < match.players.Length; i++)
            {
                var rival = match.players[i];
                if (rival.team == owner.team) continue;
                if (Distance(rival, owner) < 0.92f) TryTackle(match, i);
                if (match.owner != Slot(owner)) return;
            }
        }

        static void FreeBall(MatchState match, float dt)
        {
            var prevX = match.ballX;
            var prevZ = match.ballZ;
            match.ballX += match.ballVx * dt;
            match.ballZ += match.ballVz * dt;
            match.ballY += match.ballVy * dt;
            match.ballVy -= 18.5f * dt;
            if (match.ballY < BallRadius)
            {
                match.ballY = BallRadius;
                match.ballCurve = 0f;
                if (match.ballVy < 0f) match.ballVy = Mathf.Abs(match.ballVy) * 0.42f;
                var drag = Mathf.Exp(-1.35f * dt);
                match.ballVx *= drag;
                match.ballVz *= drag;
                if (Mathf.Abs(match.ballVy) < 0.8f) match.ballVy = 0f;
            }
            else
            {
                // Curvatura (folha seca/colocado): aceleração lateral no ar.
                if (Mathf.Abs(match.ballCurve) > 0.01f)
                {
                    var sp = Mathf.Sqrt(match.ballVx * match.ballVx + match.ballVz * match.ballVz);
                    if (sp > 0.5f)
                    {
                        var cvx = match.ballVx;
                        var cvz = match.ballVz;
                        match.ballVx += (-cvz / sp) * match.ballCurve * dt;
                        match.ballVz += (cvx / sp) * match.ballCurve * dt;
                    }
                    match.ballCurve *= Mathf.Exp(-0.7f * dt);
                }
                match.ballVx *= Mathf.Exp(-0.12f * dt);
                match.ballVz *= Mathf.Exp(-0.12f * dt);
            }

            HitPosts(match);

            if (Mathf.Abs(match.ballZ) > HalfWidth)
            {
                RestartThrowIn(match);
                return;
            }
            if (Mathf.Abs(match.ballX) > HalfLength)
            {
                if (Mathf.Abs(match.ballZ) < GoalHalf && match.ballY < GoalHeight)
                {
                    ScoreGoal(match, match.ballX > 0f);
                    return;
                }
                RestartEndLine(match);
                return;
            }

            ResolveBallContact(match, prevX, prevZ);
        }

        // Fase 7B: contato varrido no segmento prev->atual (sem teleporte nem
        // captura por proximidade no fim do frame). Um unico contato por frame.
        static void ResolveBallContact(MatchState match, float prevX, float prevZ)
        {
            var segX = match.ballX - prevX;
            var segZ = match.ballZ - prevZ;
            var segLen2 = segX * segX + segZ * segZ;
            var best = -1;
            var bestT = 2f;
            var bestDist = 0f;
            var bestNx = 0f;
            var bestNz = 1f;
            var intendedT = 2f;
            var intendedIdx = -1;
            for (var i = 0; i < match.players.Length; i++)
            {
                if (i == match.touchLockSlot && match.time < match.touchLockUntil) continue;
                var p = match.players[i];
                var isKeeper = p.index == 0;
                var intended = i == match.passReceiver;
                var radius = 0.35f + BallRadius + (intended ? 0.28f : 0f) + (isKeeper ? 0.18f : 0f);
                // Altura elegivel: rasteira/baixa para todos; alta so cabeceio/goleiro.
                var high = match.ballY > 1.15f;
                if (high && match.ballY > (isKeeper ? GoalHeight : 2.35f)) continue;
                if (high && !isKeeper && !intended && match.ballVy > 1.5f) continue;

                var t = 0f;
                if (segLen2 > 0.000001f)
                    t = Mathf.Clamp01(((p.x - prevX) * segX + (p.z - prevZ) * segZ) / segLen2);
                var cx = prevX + segX * t;
                var cz = prevZ + segZ * t;
                var dx = cx - p.x;
                var dz = cz - p.z;
                var dist = Mathf.Sqrt(dx * dx + dz * dz);
                if (dist > radius) continue;
                if (intended) { intendedT = t; intendedIdx = i; }
                if (t < bestT)
                {
                    bestT = t;
                    best = i;
                    bestDist = dist;
                    if (dist > 0.001f) { bestNx = dx / dist; bestNz = dz / dist; }
                }
            }
            if (best < 0) return;
            // Receptor pretendido tem prioridade se o contato for quase simultaneo.
            if (intendedIdx >= 0 && intendedIdx != best && intendedT <= bestT + 0.06f)
            {
                best = intendedIdx;
                bestT = intendedT;
            }

            var catcher = match.players[best];
            var speed = Mathf.Sqrt(match.ballVx * match.ballVx + match.ballVz * match.ballVz);
            var highBall = match.ballY > 1.15f;
            var keeperNow = catcher.index == 0;
            var intendedNow = best == match.passReceiver;

            if (keeperNow)
            {
                var defesa = catcher.info != null ? catcher.info.defesa : 55;
                var catchChance = Mathf.Clamp01(0.94f - speed * 0.02f + (defesa - 60) * 0.004f);
                if (speed <= 15f || Random.value < catchChance)
                {
                    TakePossession(match, best, highBall ? "defesa" : "defesa");
                    return;
                }
                // Espalma: rebate para longe do gol.
                var keepSign = catcher.team == 0 ? 1f : -1f;
                match.ballVx = -match.ballVx * 0.35f + keepSign * 3f;
                match.ballVz = match.ballVz * 0.3f + Random.Range(-4.5f, 4.5f);
                match.ballVy = 2.4f;
                match.ballCurve = 0f;
                catcher.action = Mathf.Abs(match.ballZ - catcher.z) > 0.7f ? "mergulho" : "defesa";
                catcher.actionTime = 0.4f;
                Touch(match, best, bestNx, bestNz, bestDist);
                return;
            }

            var attr = intendedNow || catcher.team == (match.lastTouch >= 0 ? match.players[match.lastTouch].team : catcher.team)
                ? (catcher.info != null ? catcher.info.passe : 55)
                : (catcher.info != null ? catcher.info.defesa : 55);
            var chance = (intendedNow ? 0.92f : catcher.team == LastTouchTeam(match) ? 0.80f : 0.62f)
                + (attr - 60) * 0.0022f - speed * 0.011f - (highBall ? 0.16f : 0f);
            if (Random.value < Mathf.Clamp(chance, 0.18f, 0.97f))
            {
                TakePossession(match, best, highBall ? "cabeceio" : "controle");
                return;
            }
            // Dominio falhou: rebate curto, sem captura impossivel nem teleporte.
            var dot = match.ballVx * bestNx + match.ballVz * bestNz;
            match.ballVx = (match.ballVx - 2f * dot * bestNx) * 0.42f + bestNx * 1.2f;
            match.ballVz = (match.ballVz - 2f * dot * bestNz) * 0.42f + bestNz * 1.2f;
            if (highBall) match.ballVy = Mathf.Abs(match.ballVy) * 0.3f + 0.8f;
            match.ballCurve = 0f;
            catcher.action = highBall ? "cabeceio" : "controle";
            catcher.actionTime = 0.25f;
            Touch(match, best, bestNx, bestNz, bestDist);
        }

        static int LastTouchTeam(MatchState match)
        {
            return match.lastTouch >= 0 ? match.players[match.lastTouch].team : -1;
        }

        static void Touch(MatchState match, int slot, float nx, float nz, float dist)
        {
            match.lastTouch = slot;
            match.passReceiver = -1;
            match.touchLockSlot = slot;
            match.touchLockUntil = match.time + 0.25f;
            // Empurra a bola para fora do corpo para nao re-disparar no mesmo lugar.
            var push = 0.35f + BallRadius + 0.04f - dist;
            if (push > 0f)
            {
                match.ballX += nx * push;
                match.ballZ += nz * push;
            }
        }

        static void TakePossession(MatchState match, int slot, string action)
        {
            var catcher = match.players[slot];
            match.owner = slot;
            match.lastTouch = slot;
            match.passReceiver = -1;
            match.ballCurve = 0f;
            match.ballVx = match.ballVz = match.ballVy = 0f;
            catcher.action = action;
            catcher.actionTime = 0.32f;
            if (catcher.team == 0) match.control = slot;
        }

        // Fase 7B: traves/travessao como cilindros (raio 0.12) com reflexao.
        static void HitPosts(MatchState match)
        {
            const float postR = 0.12f + BallRadius;
            for (var side = -1; side <= 1; side += 2)
            {
                var gx = side * HalfLength;
                for (var zs = -1; zs <= 1; zs += 2)
                {
                    var pz = zs * GoalHalf;
                    var dx = match.ballX - gx;
                    var dz = match.ballZ - pz;
                    var d2 = dx * dx + dz * dz;
                    if (d2 < postR * postR && match.ballY < GoalHeight)
                    {
                        var d = Mathf.Max(0.01f, Mathf.Sqrt(d2));
                        var nx = dx / d;
                        var nz = dz / d;
                        var dot = match.ballVx * nx + match.ballVz * nz;
                        if (dot < 0f)
                        {
                            match.ballVx = (match.ballVx - 1.65f * dot * nx) * 0.72f;
                            match.ballVz = (match.ballVz - 1.65f * dot * nz) * 0.72f;
                            match.ballCurve = 0f;
                        }
                        match.ballX = gx + nx * (postR + 0.02f);
                        match.ballZ = pz + nz * (postR + 0.02f);
                    }
                }
                // Travessao: cilindro horizontal em y=GoalHeight, x=gx, |z|<GoalHalf.
                var cdx = match.ballX - gx;
                var cdy = match.ballY - GoalHeight;
                if (Mathf.Abs(match.ballZ) < GoalHalf && cdx * cdx + cdy * cdy < postR * postR)
                {
                    var d = Mathf.Max(0.01f, Mathf.Sqrt(cdx * cdx + cdy * cdy));
                    var nx = cdx / d;
                    var ny = cdy / d;
                    var dot = match.ballVx * nx + match.ballVy * ny;
                    if (dot < 0f)
                    {
                        match.ballVx = (match.ballVx - 1.65f * dot * nx) * 0.72f;
                        match.ballVy = (match.ballVy - 1.65f * dot * ny) * 0.72f;
                        match.ballCurve = 0f;
                    }
                    match.ballX = gx + nx * (postR + 0.02f);
                    match.ballY = GoalHeight + ny * (postR + 0.02f);
                }
            }
        }

        static void ScoreGoal(MatchState match, bool homeScored)
        {
            if (homeScored) match.homeGoals++;
            else match.awayGoals++;
            match.banner = "GOL";
            match.bannerUntil = match.time + 2.2f;
            match.freezeUntil = match.time + 2.2f;
            KickOff(match, homeScored ? 20 : 9);
            match.freezeUntil = match.time + 2.2f;
            match.banner = "GOL";
            match.bannerUntil = match.time + 2.2f;
        }

        static void RestartThrowIn(MatchState match)
        {
            var team = match.lastTouch >= 0 ? 1 - match.players[match.lastTouch].team : 0;
            var z = Mathf.Sign(match.ballZ) * (HalfWidth - 0.4f);
            var x = Mathf.Clamp(match.ballX, -HalfLength + 2f, HalfLength - 2f);
            GiveRestart(match, team, x, z, "LATERAL");
        }

        static void RestartEndLine(MatchState match)
        {
            var attackingRight = match.ballX > 0f;
            var lastTeam = match.lastTouch >= 0 ? match.players[match.lastTouch].team : 0;
            var defendingRight = lastTeam == 1;
            var corner = attackingRight ? lastTeam == 1 : lastTeam == 0;
            if (corner)
            {
                var x = attackingRight ? HalfLength - 0.5f : -HalfLength + 0.5f;
                var z = match.ballZ >= 0f ? HalfWidth - 0.5f : -HalfWidth + 0.5f;
                var team = attackingRight ? 0 : 1;
                GiveRestart(match, team, x, z, "ESCANTEIO");
            }
            else
            {
                var team = attackingRight ? 1 : 0;
                var x = attackingRight ? HalfLength - 6f : -HalfLength + 6f;
                GiveRestart(match, team, x, 0f, "TIRO DE META");
            }
        }

        static void GiveRestart(MatchState match, int team, float x, float z, string banner)
        {
            var taker = NearestTo(match, team, x, z);
            var player = match.players[taker];
            player.x = x;
            player.z = z;
            player.vx = player.vz = 0f;
            match.ballX = x;
            match.ballZ = z;
            match.ballY = BallRadius;
            match.ballVx = match.ballVz = match.ballVy = 0f;
            match.owner = taker;
            match.lastTouch = taker;
            if (team == 0) match.control = taker;
            match.banner = banner;
            match.bannerUntil = match.time + 1.4f;
            match.freezeUntil = match.time + 0.85f;
            match.stealLock = 0.6f;
        }

        static void KickOff(MatchState match, int owner)
        {
            foreach (var player in match.players)
            {
                player.x = player.homeX;
                player.z = player.homeZ;
                player.vx = player.vz = 0f;
                player.speed = 0f;
                player.action = null;
                player.actionTime = 0f;
            }
            match.ballX = match.ballZ = match.ballVx = match.ballVz = 0f;
            match.ballY = BallRadius;
            match.ballVy = 0f;
            match.owner = owner;
            match.lastTouch = owner;
            match.control = owner < 11 ? owner : 9;
            match.freezeUntil = match.time + 1.05f;
            match.stealLock = 0.8f;
            if (string.IsNullOrEmpty(match.banner) || match.banner != "GOL")
            {
                match.banner = "BOLA EM JOGO";
                match.bannerUntil = match.time + 1.05f;
            }
        }

        static void TryTackle(MatchState match, int tackler)
        {
            if (match.owner < 0 || match.stealLock > 0f) return;
            var defender = match.players[tackler];
            var owner = match.players[match.owner];
            if (defender.team == owner.team) return;
            // Fase 3: Exige alcance físico real até a bola antes da disputa
            var ballDist = DistanceToBall(defender, match);
            var reach = defender.action == "carrinho" ? 1.45f : 1.05f;
            if (ballDist > reach) return;
            var defend = defender.info != null ? defender.info.defesa : 50;
            var dribble = owner.info != null ? owner.info.drible : 50;
            var chance = 0.28f + (defend - dribble) * 0.006f + (defender.action == "carrinho" ? 0.22f : 0f);
            if (Random.value > Mathf.Clamp(chance, 0.12f, 0.72f))
            {
                match.stealLock = 0.22f;
                return;
            }
            Steal(match, tackler);
        }

        static void Steal(MatchState match, int tackler)
        {
            // Fase 7B: acao pendente do ex-dono e cancelada (contato nao ocorre).
            if (match.owner >= 0 && match.owner != tackler) CancelPending(match.players[match.owner]);
            match.owner = tackler;
            match.lastTouch = tackler;
            match.stealLock = 0.45f;
            match.ballVx = match.ballVz = 0f;
            if (match.players[tackler].team == 0) match.control = tackler;
            match.players[tackler].action = "carrinho";
            match.players[tackler].actionTime = 0.28f;
        }

        static void AutoSwitch(MatchState match)
        {
            if (match.switchLock > 0f) return;
            if (match.owner >= 0 && match.players[match.owner].team == 0)
            {
                match.control = match.owner;
                return;
            }
            var best = BestSwitch(match, false);
            if (best == match.control) return;
            var current = DistanceToBall(match.players[match.control], match);
            var next = DistanceToBall(match.players[best], match);
            if (next + 2.2f < current)
            {
                match.control = best;
                match.switchLock = 0.4f;
            }
        }

        static int BestSwitch(MatchState match, bool force)
        {
            var best = match.control;
            var bestScore = 999f;
            for (var i = 1; i < 11; i++)
            {
                if (!force && i == match.control) { /* keep evaluating */ }
                var score = DistanceToBall(match.players[i], match);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = i;
                }
            }
            return best;
        }

        static int PickPassTarget(MatchState match, MatchPlayer player, bool through, bool longBall = false, bool cross = false)
        {
            var best = -1;
            var bestScore = -999f;
            var input = new Vector2(match.inputX, match.inputZ);
            var hasAim = input.sqrMagnitude > 0.08f && Slot(player) == match.control;
            var attack = player.team == 0 ? 1f : -1f;
            var boxX = attack * (HalfLength - 6.5f);
            for (var i = 0; i < 11; i++)
            {
                var index = player.team * 11 + i;
                if (index == Slot(player) || i == 0) continue;
                var mate = match.players[index];
                var dx = mate.x - player.x;
                var dz = mate.z - player.z;
                var dist = Mathf.Sqrt(dx * dx + dz * dz);
                var maxDist = longBall || cross ? 48f : 32f;
                if (dist < 2.2f || dist > maxDist) continue;
                float score;
                if (cross)
                {
                    var bdx = mate.x - boxX;
                    var bdz = mate.z - Mathf.Clamp(player.z * 0.3f, -3.2f, 3.2f);
                    score = 30f - Mathf.Sqrt(bdx * bdx + bdz * bdz);
                }
                else if (longBall) score = dist * 0.55f + dx * attack * 0.8f;
                else score = through ? dx * attack * 1.4f - dist * 0.08f : 18f - Mathf.Abs(dist - 11f);
                if (hasAim)
                {
                    var dir = new Vector2(dx, dz).normalized;
                    score += Vector2.Dot(dir, input.normalized) * 10f;
                }
                if (score > bestScore)
                {
                    bestScore = score;
                    best = index;
                }
            }
            return best;
        }

        static int BestOutlet(MatchState match, int team, int except)
        {
            var best = -1;
            var bestDist = 999f;
            for (var i = 1; i < 11; i++)
            {
                var index = team * 11 + i;
                if (index == except) continue;
                var dist = Distance(match.players[index], match.players[except]);
                if (dist < bestDist && dist > 6f)
                {
                    bestDist = dist;
                    best = index;
                }
            }
            return best >= 0 ? best : team * 11 + 1;
        }

        static bool Pressed(MatchState match, MatchPlayer player)
        {
            for (var i = 0; i < match.players.Length; i++)
            {
                if (match.players[i].team == player.team) continue;
                if (Distance(match.players[i], player) < 3.2f) return true;
            }
            return false;
        }

        static void KickToward(MatchState match, int ownerIndex, float x, float z, float speed, float lift, float curve = 0f, int receiver = -1)
        {
            var player = match.players[ownerIndex];
            var dx = x - player.x;
            var dz = z - player.z;
            var length = Mathf.Max(1f, Mathf.Sqrt(dx * dx + dz * dz));
            match.ballX = player.x + dx / length * 0.4f;
            match.ballZ = player.z + dz / length * 0.4f;
            match.ballVx = dx / length * speed;
            match.ballVz = dz / length * speed;
            match.ballY = BallRadius;
            match.ballVy = lift;
            match.ballCurve = curve;
            match.passReceiver = receiver;
            match.owner = -1;
            match.lastTouch = ownerIndex;
        }

        static float Pace(MatchPlayer player)
        {
            var ritmo = player.info != null ? player.info.ritmo : 55;
            return 4.15f + (ritmo - 50) * 0.038f;
        }

        static int Slot(MatchPlayer player) => player.team * 11 + player.index;

        static int Nearest(MatchState match, int team)
        {
            var best = team * 11 + 1;
            var bestDistance = 999f;
            for (var i = 1; i < 11; i++)
            {
                var index = team * 11 + i;
                var distance = DistanceToBall(match.players[index], match);
                if (distance < bestDistance) { bestDistance = distance; best = index; }
            }
            return best;
        }

        static int NearestTo(MatchState match, int team, float x, float z)
        {
            var best = team * 11 + 1;
            var bestDistance = 999f;
            for (var i = 1; i < 11; i++)
            {
                var index = team * 11 + i;
                var dx = match.players[index].x - x;
                var dz = match.players[index].z - z;
                var distance = dx * dx + dz * dz;
                if (distance < bestDistance) { bestDistance = distance; best = index; }
            }
            return best;
        }

        static float Distance(MatchPlayer a, MatchPlayer b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
        static float DistanceToBall(MatchPlayer player, MatchState match) => Vector2.Distance(new Vector2(player.x, player.z), new Vector2(match.ballX, match.ballZ));
    }
}
