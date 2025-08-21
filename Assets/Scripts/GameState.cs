using UnityEngine;

public class GameState
{
    public bool isPaused;
    public bool isInputAllowed;

    public GameState(bool isPaused, bool isInputAllowed)
    {
        this.isPaused = isPaused;
        this.isInputAllowed = isInputAllowed;
    }

    public GameState() : this(isPaused: false, isInputAllowed: true) { }
}
