using UnityEngine;
using UnityEngine.SceneManagement;
namespace OneMoreTime {
public sealed class CaveSelection : MonoBehaviour {
 public Font font;
 void Awake(){CaveChapter.Leave();}
 void OnGUI(){GameUI.Begin(font);GameUI.Shade();GameUI.Frame(new Rect(200,25,560,490));GameUI.Text(new Rect(240,43,480,48),"第二大關 · 螢晶洞窟",30,GameUI.Mint,TextAnchor.MiddleCenter);
 GameUI.Text(new Rect(240,94,480,32),"七個房間連續探索，也可選擇單關練習。",18,GameUI.Cream,TextAnchor.MiddleCenter);
 if(GameUI.Button(new Rect(250,140,460,48),"開始第二大關 · 1 → 7",true))CaveChapter.Start();
 string[] labels={"Room 1 · 蘑菇攀升","Room 2 · 深層螢光","Room 3 · 鐘乳石迴廊","Room 4 · 回聲高塔","Room 5 · 螢火石門","Room 6 · 閃光舊宅","Room 7 · 水晶殘廳"};
 for(int i=0;i<labels.Length;i++)if(GameUI.Button(new Rect(250,200+i*36,460,31),labels[i]))CaveChapter.Standalone(i+1);
 if(GameUI.Button(new Rect(250,458,460,35),"回主選單"))SceneFlow.Load(0);
 }
}
}
