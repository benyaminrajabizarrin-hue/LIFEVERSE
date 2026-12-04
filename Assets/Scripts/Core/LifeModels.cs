using System;
using System.Collections.Generic;
using UnityEngine;

namespace LifeVerse {
    public enum Stat { Health, Happiness, Intelligence, Creativity, Discipline, Social }

    [Serializable]
    public class PlayerData {
        public string playerName = "آرمان";
        public string country = "ایران";
        public string city = "تهران";
        public int age = 0, gameYear = 2026, money = 0;
        public int health = 100, happiness = 75, intelligence = 50;
        public int creativity = 50, discipline = 50, social = 50;
        public string education = "هنوز وارد مدرسه نشده";
        public string job = "ندارد";
        public string familyStatus = "کودک";
        public string hair = "مشکی", skin = "گندمی";
        public int Get(Stat s) {
            switch(s) {
                case Stat.Health: return health;
                case Stat.Happiness: return happiness;
                case Stat.Intelligence: return intelligence;
                case Stat.Creativity: return creativity;
                case Stat.Discipline: return discipline;
                default: return social;
            }
        }
        public void Add(Stat s, int n) {
            int v = Mathf.Clamp(Get(s) + n, 0, 100);
            switch(s) {
                case Stat.Health: health=v; break;
                case Stat.Happiness: happiness=v; break;
                case Stat.Intelligence: intelligence=v; break;
                case Stat.Creativity: creativity=v; break;
                case Stat.Discipline: discipline=v; break;
                case Stat.Social: social=v; break;
            }
        }
    }

    [Serializable] public class ChoiceEffect {
        public string label, outcome, education, job, familyStatus;
        public int health, happiness, intelligence, creativity, discipline, social, money;
    }
    [Serializable] public class LifeEvent {
        public string id, title, description;
        public int minAge, maxAge;
        public List<ChoiceEffect> choices = new List<ChoiceEffect>();
    }
    [Serializable] public class EventCollection { public List<LifeEvent> events = new List<LifeEvent>(); }
    [Serializable] public class SaveEnvelope {
        public PlayerData player;
        public List<string> journal = new List<string>();
    }
}
