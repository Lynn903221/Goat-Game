using UnityEditor;using UnityEditor.TestTools.TestRunner.Api;using UnityEngine;using System.IO;
namespace Area03ArtPreview.EditorTools{public static class TestRun{
 public static void Run(){var api=ScriptableObject.CreateInstance<TestRunnerApi>();api.RegisterCallbacks(new Callbacks());api.Execute(new ExecutionSettings(new Filter{testMode=TestMode.PlayMode,testNames=new[]{"Area03ArtPreview.Tests.Area03Tests","Area03ArtPreview.Tests.RockStrataTests","Area03ArtPreview.Tests.CoarseRockTests"}}));}
 class Callbacks:ICallbacks{public void RunStarted(ITestAdaptor t){}public void TestStarted(ITestAdaptor t){}public void TestFinished(ITestResultAdaptor r){}public void RunFinished(ITestResultAdaptor r){Directory.CreateDirectory("Artifacts/Area03ArtPreview");TestRunnerApi.SaveResultToFile(r,"Artifacts/Area03ArtPreview/PlayMode-results.xml");File.WriteAllText("Artifacts/Area03ArtPreview/tests-summary.txt",r.TestStatus+" pass="+r.PassCount+" fail="+r.FailCount);}}
}}
