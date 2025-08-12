using UnityEngine;

public struct BeatInfo
{
    public double dspTime;
    public int beatNum;
    public BeatInfo(double _dspTime, int _beatNum)
    {
        dspTime = _dspTime;
        beatNum = _beatNum;
    }
}
