using System;
using System.Collections.Generic;
using UnityEngine;

namespace LifeVerse {
    public class GameManager : MonoBehaviour {
        public static GameManager I { get; private set; }
        public SaveEnvelope SaveData { get; private set; }
        public PlayerData Player => SaveData.player;
        public LifeEvent CurrentEvent { get; private set; }
        public event Action Changed;
        public event Action<LifeEvent> EventReady;
        public event Action<string> Notice;
        EventCollection database;
        HashSet<string> used = new HashSet<string>();

        void Awake() {
            if (I != null) { Destroy(gameObject); return; }
            I=this; DontDestroyOnLoad(gameObject);
            var asset=Resources.Load<TextAsset>("life_events");
            database=asset ? JsonUtility.FromJson<EventCollection>(asset.text) : new EventCollection();
            SaveData=SaveSystem.Load();
            if (SaveData==null || SaveData.player==null) {
                SaveData=new SaveEnvelope { player=new PlayerData() };
                SaveData.journal.Add("داستان زندگی آغاز شد.");
            }
            if (SaveData.journal==null) SaveData.journal=new List<string>();
        }

        public void NewLife(string name,string country,string city,string hair,string skin) {
            SaveData=new SaveEnvelope { player=new PlayerData(), journal=new List<string>() };
            Player.playerName=string.IsNullOrWhiteSpace(name) ? "آرمان" : name.Trim();
            Player.country=country; Player.city=city; Player.hair=hair; Player.skin=skin;
            AddJournal("تولد "+Player.playerName+" در "+city);
            CurrentEvent=null; Save(); Changed?.Invoke(); Notice?.Invoke("زندگی تازه‌ای آغاز شد.");
        }

        public void Advance() {
            if(CurrentEvent!=null) { Notice?.Invoke("اول یکی از انتخاب‌ها را ثبت کن."); return; }
            if(Player.age>=100) { Notice?.Invoke("این داستان به صدسالگی رسیده است."); return; }
            Player.age++; Player.gameYear++;
            if(Player.age==6) Player.education="آماده ورود به دبستان";
            if(Player.age==18) Player.education="پایان دوره مدرسه";
            AddJournal("ورود به "+Player.age+" سالگی");
            var list=database==null || database.events==null ? new List<LifeEvent>() :
                database.events.FindAll(e=>Player.age>=e.minAge && Player.age<=e.maxAge && !used.Contains(e.id));
            if(list.Count==0 && database!=null && database.events!=null)
                list=database.events.FindAll(e=>Player.age>=e.minAge && Player.age<=e.maxAge);
            if(list.Count>0) {
                CurrentEvent=list[UnityEngine.Random.Range(0,list.Count)];
                used.Add(CurrentEvent.id); EventReady?.Invoke(CurrentEvent);
            } else {
                Player.Add(Stat.Happiness,UnityEngine.Random.Range(-1,2));
                if(Player.age>60) Player.Add(Stat.Health,-1);
                Notice?.Invoke("یک سال دیگر گذشت.");
            }
            Save(); Changed?.Invoke();
        }

        public void Choose(ChoiceEffect c) {
            if(c==null || CurrentEvent==null) return;
            Player.Add(Stat.Health,c.health); Player.Add(Stat.Happiness,c.happiness);
            Player.Add(Stat.Intelligence,c.intelligence); Player.Add(Stat.Creativity,c.creativity);
            Player.Add(Stat.Discipline,c.discipline); Player.Add(Stat.Social,c.social);
            Player.money=Mathf.Max(0,Player.money+c.money);
            if(!string.IsNullOrEmpty(c.education)) Player.education=c.education;
            if(!string.IsNullOrEmpty(c.job)) Player.job=c.job;
            if(!string.IsNullOrEmpty(c.familyStatus)) Player.familyStatus=c.familyStatus;
            AddJournal(c.outcome); CurrentEvent=null; Save(); Changed?.Invoke(); Notice?.Invoke(c.outcome);
        }
        public void AddJournal(string s) {
            SaveData.journal.Add("سن "+Player.age+" | "+s);
            if(SaveData.journal.Count>250) SaveData.journal.RemoveAt(0);
        }
        public void Save() { SaveSystem.Save(SaveData); }
        public void Reset() { SaveSystem.Delete(); used.Clear(); NewLife("آرمان","ایران","تهران","مشکی","گندمی"); }
    }
}
