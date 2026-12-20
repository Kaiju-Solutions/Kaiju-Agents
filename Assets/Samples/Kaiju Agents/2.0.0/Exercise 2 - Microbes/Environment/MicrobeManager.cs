using UnityEngine;
using Random = UnityEngine.Random;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace KaijuSolutions.Agents.Exercises.Microbes
{
    /// <summary>
    /// Manager for spawning <see cref="Microbe"/>s and <see cref="Energy"/> components.
    /// </summary>
    [DisallowMultipleComponent]
    [HelpURL("https://agents.kaijusolutions.ca/manual/microbes.html#microbe-manager")]
    [AddComponentMenu("Kaiju Solutions/Agents/Exercises/Microbes/Microbe Manager", 23)]
#if UNITY_EDITOR
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public class MicrobeManager : KaijuBehaviour
    {
        /// <summary>
        /// The singleton manager instance.
        /// </summary>
        private static MicrobeManager _instance;
        
        /// <summary>
        /// The singleton manager instance.
        /// </summary>
        public static MicrobeManager Instance
        {
            get
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    return null;
                }
#endif
                if (_instance != null)
                {
                    return _instance;
                }
                
                MicrobeManager manager = FindAnyObjectByType<MicrobeManager>();
                return manager != null ? manager : new GameObject("Microbe Manager") { isStatic = true }.AddComponent<MicrobeManager>();
            }
        }
#if UNITY_EDITOR
        /// <summary>
        /// Handle manually resetting the domain.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void InitOnPlayMode()
        {
            Domain();
            EditorApplication.playModeStateChanged -= Domain;
            EditorApplication.playModeStateChanged += Domain;
        }
        
        /// <summary>
        /// Handle manually resetting the domain.
        /// </summary>
        /// <param name="state">The current editor state change.</param>
        private static void Domain(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingPlayMode)
            {
                return;
            }
            
            EditorApplication.playModeStateChanged -= Domain;
            Domain();
        }
        
        /// <summary>
        /// Handle manually resetting the domain.
        /// </summary>
        private static void Domain()
        {
            _instance = null;
        }
#endif
        /// <summary>
        /// The prefab for the <see cref="Microbe"/>s.
        /// </summary>
        public static KaijuAgent MicrobePrefab
        {
            get
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    return null;
                }
#endif
                return Instance.microbePrefab;
            }
        }
        
        /// <summary>
        /// How many <see cref="Microbe"/> are allowed in the scene at most.
        /// </summary>
        public static int MaximumMicrobes
        {
            get
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    return 0;
                }
#endif
                return Instance.maximumMicrobes;
            }
        }
        
        /// <summary>
        /// The maximum number of <see cref="EnergyPickup"/> pickups allowed in the scene.
        /// </summary>
        public static int MaximumEnergy
        {
            get
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    return 0;
                }
#endif
                return Instance.maximumEnergy;
            }
        }
        
        /// <summary>
        /// The prefab for the <see cref="Microbe"/>s.
        /// </summary>
        [Header("Prefabs")]
        [Tooltip("The prefab for the microbes.")]
        [SerializeField]
        private KaijuAgent microbePrefab;
        
        /// <summary>
        /// The prefab for the <see cref="EnergyPickup"/>s.
        /// </summary>
        [Tooltip("The prefab for the energy pickups.")]
        [SerializeField]
        private EnergyPickup energyPrefab;
        
        /// <summary>
        /// The <see cref="Microbe.Energy"/> level to spawn new <see cref="Microbe"/>s at.
        /// </summary>
        public static float Energy
        {
            get
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    return 0;
                }
#endif
                return Instance.energy;
            }
        }
        
        /// <summary>
        /// The <see cref="Microbe.Energy"/> level to spawn new <see cref="Microbe"/>s at.
        /// </summary>
        [Header("Configuration")]
        [Tooltip("The energy level to spawn new microbes at.")]
        [Min(float.Epsilon)]
        [SerializeField]
        private float energy = 100;
        
        /// <summary>
        /// The time in seconds <see cref="Microbe"/>s need to wait before they can <see cref="Microbe.Mate"/> again.
        /// </summary>
        public static float Cooldown
        {
            get
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    return 0;
                }
#endif
                return Instance.cooldown;
            }
        }
        
        /// <summary>
        /// The time in seconds <see cref="Microbe"/>s need to wait before they can <see cref="Microbe.Mate"/> again.
        /// </summary>
        [Tooltip("The time in seconds microbes need to wait before they can mate again.")]
        [Min(float.Epsilon)]
        [SerializeField]
        private float cooldown = 5;
        
        /// <summary>
        /// The starting number of <see cref="Microbe"/>s per <see cref="species"/>.
        /// </summary>
        [Header("Initialization")]
        [Tooltip("The starting number of microbes per species.")]
        [Min(1)]
        [SerializeField]
        private int startingMicrobes = 5;
        
        /// <summary>
        /// How many <see cref="Microbe"/> are allowed in the scene at most.
        /// </summary>
        [Tooltip("How many microbes are allowed in the scene at most.")]
        [Min(1)]
        [SerializeField]
        private int maximumMicrobes = 50;
        
        /// <summary>
        /// The starting number of <see cref="EnergyPickup"/> pickups.
        /// </summary>
        [Tooltip("The starting number of energy pickups.")]
        [Min(0)]
        [SerializeField]
        private int startingEnergy = 20;
        
        /// <summary>
        /// The maximum number of <see cref="EnergyPickup"/> pickups allowed in the scene.
        /// </summary>
        [Tooltip("The maximum number of energy pickups allowed in the scene.")]
        [Min(1)]
        [SerializeField]
        private int maximumEnergy = 50;
        
        /// <summary>
        /// How many seconds between <see cref="EnergyPickup"/> spawns.
        /// </summary>
        [Header("Spawning")]
        [Tooltip("How many seconds between energy pickup spawns.")]
        [Min(0)]
        [SerializeField]
        private float energyRate = 5;
        
        /// <summary>
        /// The range in each axis to spawn within.
        /// </summary>
        [Tooltip("The range in each axis to spawn within.")]
        [SerializeField]
        private Vector2 spawning = new(-45, 45);
        
        /// <summary>
        /// The elapsed time for the energy spawning.
        /// </summary>
        private float _elapsed;
        
        /// <summary>
        /// Get the color for a species.
        /// </summary>
        /// <param name="identifier">The species identifier.</param>
        /// <returns>The identifier for the species.</returns>
        public static Color GetColor(uint identifier)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                return Color.white;
            }
#endif
            return Instance.species[identifier % _instance.species.Length];
        }
        
        /// <summary>
        /// The colors for the different species of <see cref="Microbe"/>s. The species <see cref="KaijuSolutions.Agents.KaijuAgent.Identifiers"/> will be set based on this index.
        /// </summary>
        [Tooltip("The colors for the different species of microbes. The species identifier will be set based on this index.")]
        [SerializeField]
        private Color[] species = {
            Color.red,
            Color.green,
            Color.blue,
            Color.yellow
        };
        
        /// <summary>
        /// This function is called when the object becomes enabled and active.
        /// </summary>
        private void OnEnable()
        {
            // Nothing to do if this is already the singleton.
            if (_instance == this)
            {
                return;
            }
			
            // If there is a singleton but this is not it, destroy this.
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
			
            // Otherwise, set this as the singleton.
            _instance = this;
            
            // Spawn initial values.
            int count = EnergyPickup.All.Count;
            for (int i = 0; i < startingEnergy && count++ < maximumEnergy; i++)
            {
                SpawnEnergy();
            }
            
            count = Microbe.All.Count;
            for (int i = 0; i < species.Length; i++)
            {
                for (int j = 0; j < startingMicrobes; j++)
                {
                    SpawnMicrobe();
                    
                    if (++count >= maximumMicrobes)
                    {
                        return;
                    }
                }
            }
        }
        
        /// <summary>
        /// This function is called when the behaviour becomes disabled.
        /// </summary>
        private void OnDisable()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
        
        /// <summary>
        /// Get a random spawn position.
        /// </summary>
        private Vector2 RandomPosition => new(Random.Range(spawning.x, spawning.y), Random.Range(spawning.x, spawning.y));
        
        /// <summary>
        /// Spawn a <see cref="Microbe"/>.
        /// </summary>
        private void SpawnMicrobe()
        {
            if (Microbe.All.Count < maximumMicrobes)
            {
                Microbe.Spawn(microbePrefab, energy, RandomPosition, (uint)Random.Range(0, species.Length));
            }
        }
        
        /// <summary>
        /// Spawn a <see cref="EnergyPickup"/> pickup.
        /// </summary>
        private void SpawnEnergy()
        {
            if (EnergyPickup.All.Count < maximumEnergy)
            {
                EnergyPickup.Spawn(energyPrefab, RandomPosition);
            }
        }
        
        /// <summary>
        /// Editor-only function that Unity calls when the script is loaded or a value changes in the Inspector.
        /// </summary>
        private void OnValidate()
        {
            if (spawning.x > spawning.y)
            {
                (spawning.x, spawning.y) = (spawning.y, spawning.x);
            }
            
            if (microbePrefab != null && microbePrefab.TryGetComponent(out Microbe _))
            {
                return;
            }
            
            Debug.LogError($"Prefab \"{microbePrefab.name}\" does not have a \"Microbe\" component attached to it.");
            microbePrefab = null;
        }
        
        /// <summary>
        /// Frame-rate independent MonoBehaviour.FixedUpdate message for physics calculations.
        /// </summary>
        private void FixedUpdate()
        {
            _elapsed += Time.deltaTime;
            if (_elapsed < energyRate)
            {
                return;
            }
            
            _elapsed = 0;
            SpawnEnergy();
        }
        
        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"{name} - Microbe Manager";
        }
    }
}