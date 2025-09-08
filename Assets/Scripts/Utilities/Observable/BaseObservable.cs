using Newtonsoft.Json;
using UnityEngine;

namespace Utilities.Observables
{
    [System.Serializable]
    public class Observable<T> : ISerializationCallbackReceiver
    {
        [JsonRequired] T myValue;
        [JsonIgnore, SerializeField] T inspector;
        [JsonIgnore] public System.Action Changed;
        [JsonIgnore] public T Value
        {
            get => myValue;
            set 
            {
                if (value == null && myValue == null) return;
                if (value != null && value.Equals(myValue)) return;
                myValue = value;
                Changed?.Invoke();
            }
        }
        
        public Observable(T BaseValue) => myValue = BaseValue;
        
        public static implicit operator Observable<T>(T value) => new Observable<T>(value);

        public void OnBeforeSerialize() => inspector = Value;
        public void OnAfterDeserialize() => Value = inspector;
    }
}