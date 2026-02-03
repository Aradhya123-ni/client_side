public static class MessageTypes
{
    // Client → Server
    public const string FindMatch = "find_match";
    public const string Move = "move";
    public const string ReplayRequest = "replay_request";
    public const string ReplayAccepted = "replay_accepted";
    public const string ReplayDenied = "replay_denied";
    public const string QuitGame = "quit_game";

    // Server → Client
    public const string MatchFound = "match_found";
    public const string BoardUpdate = "board_update";
    public const string GameOver = "game_over";
    public const string ReplayInvite = "replay_invite";
    public const string ReplayStart = "replay_start";
    public const string OpponentLeft = "opponent_left";
}
