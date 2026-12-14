using UnityEditor;using UnityEditor.TestTools.TestRunner.Api;using UnityEngine;using System.IO;
namespace Area05ArtPreview.EditorTools{public static class TestRun{
 public static void Run(){var api=ScriptableObject.CreateInstance<TestRunnerApi>();api.RegisterCallbacks(new Callbacks());api.Execute(new ExecutionSettings(new Filter{testMode=TestMode.PlayMode,testNames=new[]{"Area05ArtPreview.Tests.PreviewTests","OneMoreTime.Tests.FiveThreeFixTests","OneMoreTime.Tests.SpillwayTests"}}));}
 class Callbacks:ICallbacks{public void RunStarted(ITestAdaptor t){}public void TestStarted(ITestAdaptor t){}public void TestFinished(ITestResultAdaptor r){}public void RunFinished(ITestResultAdaptor r){Directory.CreateDirectory("Artifacts/Area05ArtPreview");TestRunnerApi.SaveResultToFile(r,"Artifacts/Area05ArtPreview/PlayMode-results.xml");File.WriteAllText("Artifacts/Area05ArtPreview/tests-summary.txt",r.TestStatus+" pass="+r.PassCount+" fail="+r.FailCount);}}
}}
