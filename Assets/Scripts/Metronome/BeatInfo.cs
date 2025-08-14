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
    public GameBeat(BeatInfo beatInfo, double referenceDsp, float referenceTime)
    {
        this.beatInfo = beatInfo;
        gameTime = (float)(beatInfo.dspTime - referenceDsp) + referenceTime;
    }
}
