using UnityEngine;
using OneMoreTime;
public static class CaveCaptureChecks {
 static CaveRoom Room(){var r=Object.FindAnyObjectByType<CaveRoom>();r.AutoTick=false;r.SetPaused(false);return r;}
 static void Capture(CaveRoom r,string name){r.PresentFrame(1);ScreenCapture.CaptureScreenshot("Artifacts/QA/CaveCapture-20261121/"+name+".png");}
 public static string Freeze(){var r=Room();r.Step(new InputFrame{freeze=true},.02f);for(int i=0;i<5;i++)r.Step(default,.02f);Capture(r,"freeze-shutter");return "E freeze shutter, progress="+r.Capture.SnapProgress;}
 public static string Record(){var r=Room();r.Step(new InputFrame{freeze=true},.02f);r.Step(new InputFrame{trace=true},.02f);for(int i=0;i<5;i++)r.Step(default,.02f);Capture(r,"record-shutter");return "Q begin shutter, recording="+r.Recording;}
 public static string Film(){var r=Room();for(int i=0;i<40;i++)r.Step(default,.02f);Capture(r,"record-film");return "Recording film, entry="+r.Capture.FilmEntry+", duration="+r.Recorder.Duration;}
 public static string Save(){var r=Room();r.Step(new InputFrame{trace=true},.02f);for(int i=0;i<5;i++)r.Step(default,.02f);Capture(r,"save-shutter");return "Q save shutter, memory="+r.Memory.Kind+", recording="+r.Recording;}
}
