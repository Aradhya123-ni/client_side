using System;

[Serializable]
public class ServerMessage
{
    public string type;
    public object data;
}

[Serializable]
public class MatchFoundData
{
    public string symbol;
}

[Serializable]
public class GameOverData
{
    public string winner;
}

[Serializable]
public class MovePayload
{
    public int index;
}
