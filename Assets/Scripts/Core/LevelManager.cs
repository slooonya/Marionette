using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState { Playing, Victory, GameOver, Tutorial }

public class LevelManager : MonoBehaviour {

    public static GameState CurrentState { get; private set; }

    private void Start() {
        AudioManager.Instance.StopSFX();
        CurrentState = GameState.Playing;
    }
}
