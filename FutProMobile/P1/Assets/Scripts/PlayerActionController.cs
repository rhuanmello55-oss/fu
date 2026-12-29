namespace FutPro
{
    /// <summary>Converts an explicit MatchPlayer action to an animation request. No proximity heuristics.</summary>
    public sealed class PlayerActionController
    {
        public PlayerAnimationActionRequest Evaluate(MatchPlayer player, bool hasPossession, bool goalkeeper, MatchState match)
        {
            if (player == null || string.IsNullOrEmpty(player.action))
                return new PlayerAnimationActionRequest(PlayerAnimationState.None, PlayerAnimationActionOrigin.None, null);

            var action = player.action;
            var state = PlayerAnimationState.None;
            if (goalkeeper)
            {
                switch (action)
                {
                    case "defesa": state = PlayerAnimationState.KeeperCatch; break;
                    case "mergulho": state = PlayerAnimationState.KeeperDive; break;
                    case "bloqueio": state = PlayerAnimationState.KeeperBlock; break;
                    case "reposicao": state = PlayerAnimationState.KeeperThrow; break;
                }
                return new PlayerAnimationActionRequest(state, state == PlayerAnimationState.None ? PlayerAnimationActionOrigin.None : PlayerAnimationActionOrigin.GoalkeeperLogic, action);
            }

            if (action == "passe" || action == "passe_longo" || action == "enfiada" || action == "enfiada_alta" || action == "cruzamento")
                state = PlayerAnimationState.Pass;
            else if (action == "chute" || action == "chute_colocado" || action == "chute_folha" || action == "super_chute" || action == "cavadinha")
                state = PlayerAnimationState.Shoot;
            else if (action == "carrinho") state = PlayerAnimationState.Tackle;
            else if (action == "cabeceio") state = PlayerAnimationState.Header;
            else if (action == "controle") state = PlayerAnimationState.Receive;
            else if (action == "drible" && hasPossession) state = PlayerAnimationState.Dribble;

            if (state == PlayerAnimationState.None)
                return new PlayerAnimationActionRequest(PlayerAnimationState.None, PlayerAnimationActionOrigin.None, action);

            var slot = player.team * 11 + player.index;
            var origin = match == null ? PlayerAnimationActionOrigin.Unattributed :
                         slot == match.control ? PlayerAnimationActionOrigin.ControlledPlayer : PlayerAnimationActionOrigin.MatchAI;
            return new PlayerAnimationActionRequest(state, origin, action);
        }
    }
}
