using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace FutPro
{
    public static class AiTelemetry
    {
        sealed class Sample { public int decisions, directionChanges, markerChanges; public float cpuSeconds, elapsedSeconds, distance; public Vector2 previousPosition, previousTarget, currentTarget; public float previousDirection; public string previousState = "", lastReason = "", currentState = ""; public int previousMarker = -1; public readonly Dictionary<string,int> reasons = new Dictionary<string,int>(); public readonly Dictionary<string,float> states = new Dictionary<string,float>(); }
        static readonly Dictionary<int,Sample> data = new Dictionary<int,Sample>(); static float lastExport, stepCpu; static int steps;
        public static void Record(MatchState m,int i,float tx,float tz,string reason,float cpu,Vector2 before,float beforeDir,string beforeState){if(!data.TryGetValue(i,out var s))data[i]=s=new Sample();var p=m.players[i];s.decisions++;s.cpuSeconds+=cpu;s.elapsedSeconds=Mathf.Max(s.elapsedSeconds,m.time);s.previousPosition=before;s.previousTarget=s.currentTarget;s.currentTarget=new Vector2(tx,tz);s.previousDirection=beforeDir;s.previousState=beforeState;s.lastReason=reason;if(s.reasons.ContainsKey(reason))s.reasons[reason]++;else s.reasons[reason]=1;var marker=Nearest(m,p.team);if(s.previousMarker>=0&&marker!=s.previousMarker)s.markerChanges++;s.previousMarker=marker;if(m.time-lastExport>=10f){lastExport=m.time;Export();}}
        public static void AfterDrive(MatchState m,int i,Vector2 after,float dir,string state,float dt){if(!data.TryGetValue(i,out var s))return;s.distance+=Vector2.Distance(s.previousPosition,after);if(Mathf.Abs(Mathf.DeltaAngle(s.previousDirection*Mathf.Rad2Deg,dir*Mathf.Rad2Deg))>12f)s.directionChanges++;s.currentState=state;if(s.states.ContainsKey(state))s.states[state]+=dt;else s.states[state]=dt;}
        public static void EndStep(float seconds){stepCpu+=seconds;steps++;}
        static int Nearest(MatchState m,int team){var best=team*11+1;var bd=float.MaxValue;for(var i=1;i<11;i++){var n=team*11+i;var p=m.players[n];var x=p.x-m.ballX;var z=p.z-m.ballZ;var d=x*x+z*z;if(d<bd){bd=d;best=n;}}return best;}
        public static void Export(){try{var dir=Path.Combine(Application.persistentDataPath,"FutProTelemetry");Directory.CreateDirectory(dir);using(var w=new StreamWriter(Path.Combine(dir,"ai_telemetry.csv"),false)){w.WriteLine("player,decisions,decisions_per_second,direction_changes,marker_changes,distance,target_previous,target_new,state_previous,state_new,state_seconds,reason_counts,last_reason,avg_cpu_ms,avg_step_ms");foreach(var q in data){var s=q.Value;var f=s.elapsedSeconds<=0?0:s.decisions/s.elapsedSeconds;var c=s.decisions==0?0:s.cpuSeconds/s.decisions*1000;var sm=steps==0?0:stepCpu/steps*1000;w.WriteLine(string.Format(CultureInfo.InvariantCulture,"{0},{1},{2:F2},{3},{4},{5:F3},\"{6:F3};{7:F3}\",\"{8:F3};{9:F3}\",{10},{11},\"{12}\",\"{13}\",{14},{15:F4},{16:F4}",q.Key,s.decisions,f,s.directionChanges,s.markerChanges,s.distance,s.previousTarget.x,s.previousTarget.y,s.currentTarget.x,s.currentTarget.y,s.previousState,s.currentState,Join(s.states),Join(s.reasons),s.lastReason,c,sm));}}}catch(Exception e){Debug.LogWarning("AI telemetry export failed: "+e.Message);}}
        static string Join(Dictionary<string,float> d){var a=new List<string>();foreach(var x in d)a.Add(x.Key+"="+x.Value.ToString("F3",CultureInfo.InvariantCulture));return string.Join("|",a);}
        static string Join(Dictionary<string,int> d){var a=new List<string>();foreach(var x in d)a.Add(x.Key+"="+x.Value.ToString(CultureInfo.InvariantCulture));return string.Join("|",a);}
    }
}
