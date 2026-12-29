using UnityEngine;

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

            if (frozen) return;

            if (match.owner >= 0) CarryBall(match, dt);
            else FreeBall(match, dt);

            AutoSwitch(match);
        }

        public static bool Kick(MatchState match, string kind)
        {
            if (match == null || match.owner != match.control || match.time < match.freezeUntil) return false;
            var player = match.players[match.control];
            var shoot = kind == "chute";
            float x;
            float z;
            float speed;
            float lift;
            if (shoot)
            {
                var goalX = player.team == 0 ? HalfLength : -HalfLength;
                var aim = Mathf.Clamp(match.inputZ, -1f, 1f);
                x = goalX;
                z = Mathf.Clamp(player.z * 0.18f + aim * 2.8f, -3.1f, 3.1f);
                var power = 22f + player.info.chute * 0.08f + (match.sprint ? 3f : 0f);
                speed = kind == "chute" ? power : power;
                lift = Mathf.Abs(aim) > 0.55f ? 2.4f : 3.6f + player.info.chute * 0.012f;
            }
            else
            {
                var mate = PickPassTarget(match, player, kind == "enfiada");
                if (mate < 0) return false;
                var target = match.players[mate];
                var lead = kind == "enfiada" ? 5.5f + target.speed * 0.35f : 1.1f;
                var attack = player.team == 0 ? 1f : -1f;
                x = target.x + attack * lead;
                z = target.z + target.vz * 0.18f;
                speed = kind == "enfiada" ? 18f + player.info.passe * 0.05f : 13.5f + player.info.passe * 0.045f;
                lift = kind == "enfiada" ? 2.1f : 0.85f;
            }
            KickToward(match, match.control, x, z, speed, lift);
            player.action = shoot ? "chute" : "passe";
            player.actionTime = 0.42f;
            return true;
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
            match.ballX = player.x + burst.x * 1.15f;
            match.ballZ = player.z + burst.y * 1.15f;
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
            float targetX;
            float targetZ;
            float maxSpeed;
            var pace = Pace(player);
            if (index == match.control)
            {
                var push = Mathf.Clamp01(new Vector2(match.inputX, match.inputZ).magnitude);
                var sprint = match.sprint && push > 0.12f;
                maxSpeed = pace * Mathf.Lerp(0.22f, sprint ? 1.42f : 1f, push);
                if (push > 0.04f)
                {
                    targetX = player.x + match.inputX * 8f;
                    targetZ = player.z + match.inputZ * 8f;
                }
                else
                {
                    targetX = player.x;
                    targetZ = player.z;
                    maxSpeed = 0f;
                }
            }
            else
            {
                Think(match, player, out targetX, out targetZ, out maxSpeed);
            }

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
            var accel = maxSpeed > player.speed ? 16f : 22f;
            player.vx = Mathf.MoveTowards(player.vx, desiredVx, accel * dt);
            player.vz = Mathf.MoveTowards(player.vz, desiredVz, accel * dt);
            player.x = Mathf.Clamp(player.x + player.vx * dt, -HalfLength + 0.4f, HalfLength - 0.4f);
            player.z = Mathf.Clamp(player.z + player.vz * dt, -HalfWidth + 0.4f, HalfWidth - 0.4f);
            player.speed = Mathf.Sqrt(player.vx * player.vx + player.vz * player.vz);
            if (player.speed > 0.35f)
            {
                var want = Mathf.Atan2(player.vx, player.vz);
                player.dir = Mathf.LerpAngle(player.dir * Mathf.Rad2Deg, want * Mathf.Rad2Deg, 1f - Mathf.Exp(-10f * dt)) * Mathf.Deg2Rad;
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

            var shiftX = Mathf.Clamp(match.ballX * 0.28f, -14f, 14f);
            var shiftZ = Mathf.Clamp(match.ballZ * 0.24f, -8f, 8f);
            var mentality = player.team == 0 ? match.mentality * 6.5f : -match.mentality * 2.5f;
            targetX = player.homeX + shiftX + mentality;
            targetZ = player.homeZ + shiftZ;
            if (ourBall && player.index >= 8)
            {
                targetX += sign * 6f;
                maxSpeed = pace * 0.92f;
            }
            else if (theirBall && player.index <= 4)
            {
                targetX -= sign * 3.5f;
            }
            targetX = Mathf.Clamp(targetX, -HalfLength + 2f, HalfLength - 2f);
            targetZ = Mathf.Clamp(targetZ, -HalfWidth + 2f, HalfWidth - 2f);
        }

        static void KeepGoal(MatchState match, MatchPlayer keeper, out float targetX, out float targetZ, out float maxSpeed)
        {
            var sign = keeper.team == 0 ? 1f : -1f;
            var line = -sign * 47.2f;
            targetX = line;
            targetZ = Mathf.Clamp(match.ballZ * 0.42f, -3.4f, 3.4f);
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
                        KickToward(match, Slot(keeper), mate.x, mate.z, 15f, 2.4f);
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
                KickToward(match, Slot(player), attackX, z, 20f + player.info.chute * 0.06f, 3.4f);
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
                    KickToward(match, Slot(player), target.x, target.z, 14.5f + player.info.passe * 0.04f, 1.1f);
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
            match.ballX += match.ballVx * dt;
            match.ballZ += match.ballVz * dt;
            match.ballY += match.ballVy * dt;
            match.ballVy -= 18.5f * dt;
            if (match.ballY < BallRadius)
            {
                match.ballY = BallRadius;
                if (match.ballVy < 0f) match.ballVy = Mathf.Abs(match.ballVy) * 0.42f;
                var drag = Mathf.Exp(-1.35f * dt);
                match.ballVx *= drag;
                match.ballVz *= drag;
                if (Mathf.Abs(match.ballVy) < 0.8f) match.ballVy = 0f;
            }
            else
            {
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

            if (match.ballY > 1.7f) return;
            var best = -1;
            var bestDist = 1.05f;
            for (var i = 0; i < match.players.Length; i++)
            {
                var dist = DistanceToBall(match.players[i], match);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = i;
                }
            }
            if (best < 0) return;
            var catcher = match.players[best];
            var speed = Mathf.Sqrt(match.ballVx * match.ballVx + match.ballVz * match.ballVz);
            if (catcher.index == 0 && speed > 16f && Random.value < 0.38f)
            {
                match.ballVx *= -0.35f;
                match.ballVz += Random.Range(-4f, 4f);
                match.ballVy = 2.2f;
                catcher.action = "mergulho";
                catcher.actionTime = 0.4f;
                match.lastTouch = best;
                return;
            }
            match.owner = best;
            match.lastTouch = best;
            match.ballVx = match.ballVz = match.ballVy = 0f;
            catcher.action = catcher.index == 0 ? "defesa" : match.ballY > 1.05f ? "cabeceio" : "controle";
            catcher.actionTime = 0.32f;
            if (catcher.team == 0) match.control = best;
        }

        static void HitPosts(MatchState match)
        {
            for (var side = -1; side <= 1; side += 2)
            {
                var gx = side * HalfLength;
                if (Mathf.Abs(match.ballX - gx) > 0.55f) continue;
                if (Mathf.Abs(Mathf.Abs(match.ballZ) - GoalHalf) < 0.28f && match.ballY < GoalHeight + 0.2f)
                {
                    match.ballVx *= -0.55f;
                    match.ballX = gx - side * 0.4f;
                }
                if (Mathf.Abs(match.ballY - GoalHeight) < 0.22f && Mathf.Abs(match.ballZ) < GoalHalf + 0.2f)
                {
                    match.ballVy *= -0.45f;
                    match.ballVx *= -0.4f;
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
            var defend = defender.info != null ? defender.info.defesa : 50;
            var dribble = owner.info != null ? owner.info.drible : 50;
            var chance = 0.18f + (defend - dribble) * 0.006f + (defender.action == "carrinho" ? 0.22f : 0f);
            if (Random.value > Mathf.Clamp(chance, 0.08f, 0.62f))
            {
                match.stealLock = 0.22f;
                return;
            }
            Steal(match, tackler);
        }

        static void Steal(MatchState match, int tackler)
        {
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

        static int PickPassTarget(MatchState match, MatchPlayer player, bool through)
        {
            var best = -1;
            var bestScore = -999f;
            var input = new Vector2(match.inputX, match.inputZ);
            var hasAim = input.sqrMagnitude > 0.08f && Slot(player) == match.control;
            var attack = player.team == 0 ? 1f : -1f;
            for (var i = 0; i < 11; i++)
            {
                var index = player.team * 11 + i;
                if (index == Slot(player) || i == 0) continue;
                var mate = match.players[index];
                var dx = mate.x - player.x;
                var dz = mate.z - player.z;
                var dist = Mathf.Sqrt(dx * dx + dz * dz);
                if (dist < 2.2f || dist > 32f) continue;
                var score = through ? dx * attack * 1.4f - dist * 0.08f : 18f - Mathf.Abs(dist - 11f);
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

        static void KickToward(MatchState match, int ownerIndex, float x, float z, float speed, float lift)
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
