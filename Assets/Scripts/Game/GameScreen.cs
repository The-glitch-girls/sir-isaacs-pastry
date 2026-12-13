using System;
using UnityEngine;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Base of every scene that GameController loads into the scene container
    /// (Godot's PackedScene.instantiate + add_child). Each screen builds its
    /// nodes in code inside a full-stage RectTransform.
    /// </summary>
    public abstract class GameScreen : MonoBehaviour
    {
        public RectTransform Root => (RectTransform)transform;

        /// <summary>level_cleared signal.</summary>
        public event Action LevelCleared;

        protected void RaiseLevelCleared() => LevelCleared?.Invoke();

        protected abstract void Build();

        public static T Create<T>(Transform parent) where T : GameScreen
        {
            var rt = UIFactory.Full(parent, typeof(T).Name);
            var screen = rt.gameObject.AddComponent<T>();
            screen.Build();
            return screen;
        }
    }
}
