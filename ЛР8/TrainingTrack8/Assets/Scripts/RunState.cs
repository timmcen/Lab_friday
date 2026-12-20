using System;
using System.Collections.Generic;
namespace TrainingTrack8
{
 public sealed class RunState
 {
    private readonly HashSet<int> collected=new HashSet<int>();
    public int Required{get;private set;}
    public int Collected{get{return collected.Count;}}
    public int Hits{get;private set;}
    public double Seconds{get;private set;}
    public bool Finished{get;private set;}
    public RunState(int required){if(required<=0)throw new ArgumentOutOfRangeException(nameof(required));Required=required;}
    public void Tick(double seconds){if(!Finished&&seconds>=0&&!double.IsNaN(seconds)&&!double.IsInfinity(seconds))Seconds+=seconds;}
    public bool Collect(int id){if(Finished||id<1||id>Required)return false;return collected.Add(id);}
    public void AddHit(){if(!Finished)Hits++;}
    public bool Finish(){if(Finished||Collected!=Required||Seconds<=0)return false;Finished=true;return true;}
 }
}
