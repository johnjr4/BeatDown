using UnityEngine;

public struct BeatInfo
{
    public double dspTime;
    public int beatNum;
    public int beatIndex;
    public bool isCosmeticBeat;
    public bool triggerCallback;
    public BeatInfo(double _dspTime, int _beatNum, int _beatIndex, bool _isCosmeticBeat, bool _triggerCallback)
    {
        dspTime = _dspTime;
        beatNum = _beatNum;
        beatIndex = _beatIndex;
        isCosmeticBeat = _isCosmeticBeat;
        triggerCallback = _triggerCallback;
    }

    public BeatInfo(double _dspTime, int _beatNum, int _beatIndex) :
        this(_dspTime, _beatNum, _beatIndex, false, false)
    { }

}

public struct GameBeat
{
    public BeatInfo beatInfo;
    public float gameTime;
    public float unbufferedGameTime;
    public bool isCosmeticBeat;
    public GameBeat(BeatInfo beatInfo, double referenceDsp, float referenceTime, float bufferLatency)
    {
        this.beatInfo = beatInfo;
        unbufferedGameTime = (float)(beatInfo.dspTime - referenceDsp) + referenceTime;
        gameTime = unbufferedGameTime + bufferLatency;
        isCosmeticBeat = beatInfo.isCosmeticBeat; 
    }
}

// This seems stupidly overengineered and not scalable
public struct BeatCallback
{
    public BeatInfo beatInfo;
    public System.Action callback;

    public BeatCallback(BeatInfo beatInfo, System.Action callback)
    {
        this.beatInfo = beatInfo;
        this.callback = callback;
    }
}

public struct GameBeatCallback
{
    public GameBeat gameBeat;
    public System.Action callback;

    public GameBeatCallback(GameBeat gameBeat, System.Action callback)
    {
        this.gameBeat = gameBeat;
        this.callback = callback;
    }
}