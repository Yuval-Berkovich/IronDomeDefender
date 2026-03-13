using UnityEngine;

namespace IronDome.Data
{
    [CreateAssetMenu(fileName = "NewMissileConfig", menuName = "IronDome/Missile Config")]
    public class MissileConfig : ScriptableObject
    {
        [Header("Movement")]
        [Tooltip("Speed at which the missile travels toward its target")]
        public float speed = 8f;

        [Tooltip("How quickly the missile can adjust its trajectory")]
        public float rotationSpeed = 2f;

        [Header("Gameplay")]
        [Tooltip("Points awarded for intercepting this missile")]
        public int scoreValue = 100;

        [Tooltip("Radius of the explosion effect on interception")]
        public float explosionRadius = 3f;

        [Tooltip("Radius of the trigger collider for collision detection")]
        public float colliderRadius = 1.5f;
    }
}
