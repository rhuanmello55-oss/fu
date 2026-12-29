using System;
using UnityEngine;

namespace FutPro.AnimationChapter1
{
    public sealed class AnimationEventBridge : MonoBehaviour
    {
        public event Action<string> EventReceived;
        public void Receive(string eventName) => EventReceived?.Invoke(eventName);
    }
}
