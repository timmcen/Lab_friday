using UnityEngine;
namespace TrainingTrack8
{
    // Готовая настройка контакта. Торможение задаёт контроллер, а не трение материала.
    [RequireComponent(typeof(Collider))]
    public sealed class TrainingSurface : MonoBehaviour
    {
        private PhysicsMaterial surface;
        private void Awake()
        {
            surface = new PhysicsMaterial("Учебный контакт");
            surface.dynamicFriction = 0f;
            surface.staticFriction = 0f;
            surface.bounciness = 0f;
            surface.frictionCombine = PhysicsMaterialCombine.Minimum;
            surface.bounceCombine = PhysicsMaterialCombine.Minimum;
            GetComponent<Collider>().sharedMaterial = surface;
        }
        private void OnDestroy()
        {
            if (surface != null) Destroy(surface);
        }
    }
}
