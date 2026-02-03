using UnityEngine;
using NativeWebSocket;
using TMPro;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OnlineManager : MonoBehaviour, IGameController
{
    [Header("Scene References")]
    public Button quitButton;
    public Button replayButton;
    public BoardManager boardManager;
    public GameObject ResultSplash;
    public GameObject ReplayConfirmation;
    public TMP_Text turnText_online;
    public TMP_Text turnText_Result;

    private WebSocket ws;
    private bool started = false;
    private bool gameOver = false;

    private int myPlayer;        // 1 = X, 2 = O
    private int currentPlayer;   // server authoritative

    private Queue<Action> mainThreadActions = new Queue<Action>();

    // ================= UNITY FLOW =================

    public void StartOnline()
    {
        if (started) return;
        started = true;

        Cell.controller = this;
        ResultSplash.SetActive(false);
        ReplayConfirmation.SetActive(false);

        currentPlayer = 1;
        turnText_online.text = "Connecting...";

        ConnectToServer();
    }

    async void ConnectToServer()
    {
        ws = new WebSocket("ws://192.168.43.252:8080/ws");

        ws.OnOpen += () =>
        {
            ws.SendText(JsonUtility.ToJson(new ServerMessage
            {
                type = MessageTypes.FindMatch,
                data = new object()
            }));
        };

        ws.OnMessage += (bytes) =>
        {
            string msg = Encoding.UTF8.GetString(bytes);
            lock (mainThreadActions)
            {
                mainThreadActions.Enqueue(() =>
                {
                    HandleServerMessage(msg);
                });
            }
        };

        await ws.Connect();
    }

    void Update()
    {
        ws?.DispatchMessageQueue();

        lock (mainThreadActions)
        {
            while (mainThreadActions.Count > 0)
                mainThreadActions.Dequeue().Invoke();
        }
    }

    // ================= SERVER MESSAGE HANDLING =================

    void HandleServerMessage(string json)
    {
        var baseMsg = JsonUtility.FromJson<ServerMessage>(json);

        switch (baseMsg.type)
        {
            case MessageTypes.MatchFound:
                var match = JsonUtility.FromJson<MatchFoundData>(ExtractData(json));
                myPlayer = match.symbol == "X" ? 1 : 2;
                Invoke(nameof(UpdateTurnText), 1f);
                break;

            case MessageTypes.BoardUpdate:
                ApplyBoard(json);
                UpdateTurnText();
                break;

            case MessageTypes.ReplayInvite:
                ReplayConfirmation.SetActive(true);
                break;

            case MessageTypes.ReplayDenied:
                HandleReplayDenied();
                break;

            case MessageTypes.ReplayStart:
                ResultSplash.SetActive(false);
                ReplayConfirmation.SetActive(false);
                boardManager.ResetBoardUI();
                currentPlayer = 1;
                UpdateTurnText();
                break;

            case MessageTypes.OpponentLeft:
                HandleOpponentLeft();
                break;

            case MessageTypes.GameOver:
                HandleGameOver(json);
                break;
        }
    }

    string ExtractData(string json)
    {
        int i = json.IndexOf("\"data\":") + 7;
        return json.Substring(i, json.Length - i - 1);
    }

    void HandleGameOver(string json)
    {
        gameOver = true;
        ResultSplash.SetActive(true);
        turnText_online.text = "";

        var data = JsonUtility.FromJson<GameOverData>(ExtractData(json));

        if (data.winner == "draw")
            turnText_Result.text = "MATCH DRAW !!";
        else if ((data.winner == "X" && myPlayer == 1) ||
                 (data.winner == "O" && myPlayer == 2))
            turnText_Result.text = "YOU WON !!";
        else
            turnText_Result.text = "YOU LOST !!";
    }

    // ================= BOARD =================

    void ApplyBoard(string json)
    {
        int start = json.IndexOf('[');
        int end = json.IndexOf(']');
        string[] cells = json.Substring(start + 1, end - start - 1).Split(',');

        for (int i = 0; i < cells.Length; i++)
        {
            string v = cells[i].Replace("\"", "").Trim();
            if (v == "X") UpdateCell(i, 1);
            else if (v == "O") UpdateCell(i, 2);
        }
        currentPlayer = currentPlayer == 1 ? 2 : 1;
    }

    void UpdateCell(int index, int player)
    {
        boardManager.GetCell(index)?.SetSymbol(player);
    }

    void UpdateTurnText()
    {
        turnText_online.text =
            currentPlayer == myPlayer ? "Your Turn" : "Opponent's Turn";
    }

    // ================= SEND =================

    public void OnCellClicked(int index, Cell cell)
    {
        if (ws == null || ws.State != WebSocketState.Open) return;
        if (currentPlayer != myPlayer) return;

        ws.SendText(JsonUtility.ToJson(new ServerMessage
        {
            type = MessageTypes.Move,
            data = new MovePayload { index = index }
        }));
    }

    public void OnReplayClicked()
    {
        ws.SendText("{\"type\":\"" + MessageTypes.ReplayRequest + "\"}");
    }

    public async void QuitOnlineGame()
    {
        if (ws != null && ws.State == WebSocketState.Open)
            ws.SendText("{\"type\":\"" + MessageTypes.QuitGame + "\"}");

        if (ws != null) await ws.Close();
        SceneManager.LoadScene("First_splash_page");
    }

    void HandleOpponentLeft()
    {
        ResultSplash.SetActive(true);
        turnText_Result.text = "Opponent left the game";
        replayButton.interactable = false;
    }

    void HandleReplayDenied()
    {
        ReplayConfirmation.SetActive(false);
        turnText_Result.text = "Replay declined";
        SceneManager.LoadScene("First_splash_page");
    }
}
