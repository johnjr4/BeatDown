using UnityEngine;

public struct BeatInfo
{
    public double dspTime;
    public int beatNum;
    public int beatIndex;
    public BeatInfo(double _dspTime, int _beatNum, int _beatIndex)
    {
        dspTime = _dspTime;
        beatNum = _beatNum;
        beatIndex = _beatIndex;
    }
}

public struct GameBeat
{
    public BeatInfo beatInfo;
    public float gameTime;
    public float unbufferedGameTime;
    public GameBeat(BeatInfo beatInfo, double referenceDsp, float referenceTime, float bufferLatency)
    {
        this.beatInfo = beatInfo;
        unbufferedGameTime = (float)(beatInfo.dspTime - referenceDsp) + referenceTime;
        gameTime = unbufferedGameTime + bufferLatency;
    }
}
