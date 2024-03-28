using UnityEngine;

namespace SoundNS
{
    public class Sound
    {
        public enum SoundType {Default = -1, Test, Breathing, Throwable}; 
        
        public Sound(Vector3 _position, float _range, SoundType _type = SoundType.Default)
        {
            soundType = _type;
            
            position = _position;

            range = _range;
        }
        
        public readonly SoundType soundType;
        
        public readonly Vector3 position;

        public readonly float range;
    }
}