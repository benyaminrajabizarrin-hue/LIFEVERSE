using UnityEngine;
using UnityEngine.EventSystems;

namespace LifeVerse {
    public class Bootstrap : MonoBehaviour {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void CreateSystems() {
            if(GameManager.I!=null)return;
            var manager=new GameObject("GameManager");manager.AddComponent<GameManager>();
            var ui=new GameObject("GameUI");ui.AddComponent<GameUI>();
            if(Object.FindObjectOfType<EventSystem>()==null)
                new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        }
    }
}
