using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using Unity.Entities;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
using KaijuSolutions.Agents.Movement;
#endif
namespace KaijuSolutions.Agents
{
    /// <summary>
    /// Spawn, pool, and query agents registered with the default simulation world.
    /// </summary>
#if UNITY_EDITOR
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class KaijuAgents
    {
        // Early registrations can precede world initialization, especially with a custom bootstrap.
        private static KaijuAgentRegistry _pendingRegistry;

        internal static KaijuAgentRegistry Registry
        {
            get
            {
                var world = World.DefaultGameObjectInjectionWorld;
                var system = world?.IsCreated == true ? world.GetExistingSystemManaged<KaijuFrameSimulationSystem>() : null;
                if (system == null) return _pendingRegistry ??= new KaijuAgentRegistry();
                if (system.Registry == null)
                {
                    system.Registry = _pendingRegistry ?? new KaijuAgentRegistry();
                    _pendingRegistry = null;
                }
                return system.Registry;
            }
        }

        public static IReadOnlyCollection<KaijuAgent> Agents => Registry.Agents;
        public static int AgentsCount => Registry.AgentsCount;
#if UNITY_EDITOR
        /// <summary>
        /// Add a label of text in the scene view in the editor.
        /// </summary>
        /// <param name="position">The position to set it at.</param>
        /// <param name="text">The label itself</param>
        /// <param name="color">The color for the text.</param>
        public static void EditorLabel(Vector3 position, [NotNull] string text, Color color)
        {
            EditorAgentsLabelStyle.normal.textColor = color;
            _editorAgentsLabelStyle.active.textColor = color;
            _editorAgentsLabelStyle.hover.textColor = color;
            Handles.Label(position + new Vector3(0, EditorLabelOffset, 0), text, _editorAgentsLabelStyle);
        }

        /// <summary>
        /// The label style to use for handles in the editor.
        /// </summary>
        private static GUIStyle EditorAgentsLabelStyle
        {
            get
            {
                _editorAgentsLabelStyle ??= new(GUI.skin.label)
                {
                    normal =
                    {
                        textColor = Color.white
                    },
                    active =
                    {
                        textColor = Color.white
                    },
                    hover =
                    {
                        textColor = Color.white
                    },
                    fontSize = 12,
                    fontStyle = FontStyle.Normal,
                    alignment = TextAnchor.MiddleCenter
                };

                return _editorAgentsLabelStyle;
            }
        }

        /// <summary>
        /// The label style to use for handles in the editor.
        /// </summary>
        private static GUIStyle _editorAgentsLabelStyle;

        /// <summary>
        /// The key for how much to offset labels in the editor.
        /// </summary>
        private const string EditorOffsetKey = "KAIJU_AGENTS_LABEL_OFFSET";

        /// <summary>
        /// The offset for label placement in the editor.
        /// </summary>
        public static float EditorLabelOffset
        {
            get => _editorLabelOffset ?? EditorPrefs.GetFloat(EditorOffsetKey, 2.5f);
            set
            {
                _editorLabelOffset = value;
                EditorPrefs.SetFloat(EditorOffsetKey, _editorLabelOffset.Value);
            }
        }

        /// <summary>
        /// The offset for label placement in the editor.
        /// </summary>
        private static float? _editorLabelOffset;

        /// <summary>
        /// Reset the offset for label placement in the editor.
        /// </summary>
        public static void EditorResetLabelOffset()
        {
            EditorPrefs.DeleteKey(EditorOffsetKey);
        }

        /// <summary>
        /// The key for what color <see cref="KaijuSolutions.Agents.KaijuAgent"/> visualizations should be in the editor.
        /// </summary>
        private const string EditorAgentKey = "KAIJU_AGENTS_COLOR_AGENT";

        /// <summary>
        /// What color <see cref="KaijuSolutions.Agents.KaijuAgent"/> visualizations should be in the editor.
        /// </summary>
        public static Color EditorAgentColor
        {
            get
            {
                if (_editorAgentColor.HasValue)
                {
                    return _editorAgentColor.Value;
                }

                _editorAgentColor = EditorLoadColor(EditorAgentKey, Color.white);
                return _editorAgentColor.Value;
            }
            set
            {
                _editorAgentColor = value;
                EditorSaveColor(EditorAgentKey, _editorAgentColor.Value);
            }
        }

        /// <summary>
        /// What color <see cref="KaijuSolutions.Agents.KaijuAgent"/> visualizations should be in the editor.
        /// </summary>
        private static Color? _editorAgentColor;

        /// <summary>
        /// Reset the <see cref="KaijuSolutions.Agents.KaijuAgent"/> color in the editor.
        /// </summary>
        public static void EditorResetAgentColor()
        {
            EditorResetColor(EditorAgentKey);
        }

        /// <summary>
        /// Load a color from preferences in the editor.
        /// </summary>
        /// <param name="key">The color key to retrieve.</param>
        /// <param name="fallback">The fallback color if this is a default value.</param>
        /// <returns>The color loaded from preferences.</returns>
        public static Color EditorLoadColor([NotNull] string key, Color fallback)
        {
            float r = EditorPrefs.GetFloat($"{key}_R", fallback.r);
            float g = EditorPrefs.GetFloat($"{key}_G", fallback.g);
            float b = EditorPrefs.GetFloat($"{key}_B", fallback.b);
            float a = EditorPrefs.GetFloat($"{key}_A", fallback.a);
            return new(r, g, b, a);
        }

        /// <summary>
        /// Save a color to preferences in the editor.
        /// </summary>
        /// <param name="key">The color key to save.</param>
        /// <param name="color">The color to set.</param>
        public static void EditorSaveColor([NotNull] string key, Color color)
        {
            EditorPrefs.SetFloat($"{key}_R", color.r);
            EditorPrefs.SetFloat($"{key}_G", color.g);
            EditorPrefs.SetFloat($"{key}_B", color.b);
            EditorPrefs.SetFloat($"{key}_A", color.a);
        }

        /// <summary>
        /// Reset a color to preferences in the editor.
        /// </summary>
        /// <param name="key">The color key to reset.</param>
        public static void EditorResetColor([NotNull] string key)
        {
            EditorPrefs.DeleteKey($"{key}_R");
            EditorPrefs.DeleteKey($"{key}_G");
            EditorPrefs.DeleteKey($"{key}_B");
            EditorPrefs.DeleteKey($"{key}_A");
        }
#endif
        /// <summary>
        /// Register an <see cref="KaijuSolutions.Agents.KaijuAgent"/> for movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> to register.</param>
        public static void Register(KaijuAgent agent) => Registry.Register(agent);

        /// <summary>
        /// Unregister an <see cref="KaijuSolutions.Agents.KaijuAgent"/> for movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> to unregister.</param>
        /// <param name="cache">If this <see cref="KaijuSolutions.Agents.KaijuAgent"/> should be cached.</param>
        public static void Unregister(KaijuAgent agent, bool cache = true) => Registry.Unregister(agent, cache);

        /// <summary>
        /// Handle all pending agents.
        /// </summary>
        internal static void BeginSensing() => Registry.BeginSensing();
        internal static void EndSensing() => Registry.EndSensing();

        /// <summary>Fill a caller-owned list with registered agents within the XZ or XYZ radius.</summary>
        public static int FindNearby(Vector3 origin, float radius, List<KaijuAgent> results, bool spherical = false) =>
            Registry.FindNearby(origin, radius, results, spherical);

        internal static void HandlePending(EntityManager entities) => Registry.HandlePending(entities);

        /// <summary>
        /// Get a cached <see cref="KaijuSolutions.Agents.KaijuAgent"/> to spawn.
        /// </summary>
        /// <param name="components">All components which must be found on the <see cref="KaijuSolutions.Agents.KaijuAgent"/>. This will check in children as well.</param>
        /// <typeparam name="T">The type of <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</typeparam>
        /// <returns>A cached <see cref="KaijuSolutions.Agents.KaijuAgent"/> if one is found, otherwise NULL.</returns>
        public static T GetCached<T>(ICollection<string> components = null) where T : KaijuAgent => Registry.GetCached<T>(components);

        internal static KaijuAgent GetCachedPrefab(KaijuAgent prefab, bool flight) => Registry.GetCached<KaijuAgent>(flight: flight, prefab: prefab);

        internal static T GetCached<T>(ICollection<string> components, bool flight) where T : KaijuAgent => Registry.GetCached<T>(components, flight);

        /// <summary>
        /// Add an identifier to an <see cref="KaijuSolutions.Agents.KaijuAgent"/>. There is no use for manually calling this.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</param>
        /// <param name="identifier">The identifier.</param>
        public static void AddIdentifier(KaijuAgent agent, uint identifier) => Registry.AddIdentifier(agent, identifier);

        /// <summary>
        /// Remove an identifier from an <see cref="KaijuSolutions.Agents.KaijuAgent"/>. There is no use for manually calling this.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</param>
        /// <param name="identifier">The identifier.</param>
        public static void RemoveIdentifier(KaijuAgent agent, uint identifier) => Registry.RemoveIdentifier(agent, identifier);

        /// <summary>
        /// Get all <see cref="KaijuSolutions.Agents.KaijuAgent"/>s with a given identifier.
        /// </summary>
        /// <param name="identifier">The identifier.</param>
        /// <returns>All <see cref="KaijuSolutions.Agents.KaijuAgent"/>s with a given identifier.</returns>
        public static IReadOnlyCollection<KaijuAgent> IdentifiedAgents(uint identifier) => Registry.IdentifiedAgents(identifier);

        /// <summary>
        /// Get all <see cref="KaijuSolutions.Agents.KaijuAgent"/>s which have any of the given identifiers. The <see cref="KaijuSolutions.Agents.KaijuAgent"/>s are added to the identified parameter.
        /// </summary>
        /// <param name="identified">Updated to contain all <see cref="KaijuSolutions.Agents.KaijuAgent"/>s which were identified.</param>
        /// <param name="identifiers">The identifiers.</param>
        public static void IdentifiedAgents([NotNull] ICollection<KaijuAgent> identified, [NotNull] IEnumerable<uint> identifiers) => Registry.IdentifiedAgents(identified, identifiers);

        /// <summary>
        /// Get all <see cref="KaijuSolutions.Agents.KaijuAgent"/>s which have any of the given identifiers.
        /// </summary>
        /// <param name="identifiers">The identifiers.</param>
        /// <returns>All <see cref="KaijuSolutions.Agents.KaijuAgent"/>s which have any of the given identifier.</returns>
        public static HashSet<KaijuAgent> IdentifiedAgents([NotNull] IEnumerable<uint> identifiers) => Registry.IdentifiedAgents(identifiers);
#if UNITY_EDITOR
        /// <summary>
        /// Validate the identifiers of an <see cref="KaijuSolutions.Agents.KaijuAgent"/> in the editor. There is no use for manually calling this.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</param>
        public static void EditorValidateIdentifiers(KaijuAgent agent) => Registry.EditorValidateIdentifiers(agent);

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        private static void DrawAgent(KaijuAgent agent, GizmoType gizmo)
        {
            if (Application.isPlaying && agent.isActiveAndEnabled &&
                (KaijuMovementManager.EditorVisualizationsAll || (gizmo & GizmoType.Selected) != 0))
            {
                agent.EditorVisualize(AgentsCount > 1 && KaijuMovementManager.EditorVisualizationsLabels);
            }
        }
#endif

        /// <summary>
        /// All materials cached.
        /// </summary>
        private static readonly Dictionary<(Shader Shader, Color Color), Material> Materials = new();
        
        /// <summary>
        /// Cached material smoothness.
        /// </summary>
        private static readonly int Smoothness = Shader.PropertyToID("_Smoothness");
        
        /// <summary>
        /// Cached material metallic.
        /// </summary>
        private static readonly int Metallic = Shader.PropertyToID("_Metallic");

        /// <summary>
        /// The default body color.
        /// </summary>
        private static Color Body => Color.red;
        
        /// <summary>
        /// The default eyes color.
        /// </summary>
        private static Color Eyes => Color.black;
        
        /// <summary>
        /// Get a material to use.
        /// </summary>
        /// <param name="color">The color of the material.</param>
        /// <returns>The material to use.</returns>
        public static Material GetMaterial(Color color)
        {
            var pipeline = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
            var shader = pipeline ? pipeline.defaultShader : Shader.Find("Standard");
            // A headless player can strip the active pipeline's shaders.
            if (!shader) shader = Resources.GetBuiltinResource<Material>("Default-Material.mat").shader;
            var key = (shader, color);
            if (Materials.TryGetValue(key, out Material material) && material)
            {
                return material;
            }
#if UNITY_EDITOR
            // Search authored project materials without picking up render pipeline templates.
            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
            {
                // Try to load the material.
                material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                    
                // If the color matches, use it.
                if (!material || material.shader != shader || material.color != color)
                {
                    continue;
                }
                
                // Cache the material.
                if (Application.isPlaying)
                {
                    Materials[key] = material;
                }
                return material;
            }
#endif
            // Otherwise, create a new material.
            material = CreateMaterial(shader, color);
#if UNITY_EDITOR
            if (!Application.isPlaying && !EditorApplication.isCompiling && !EditorApplication.isUpdating && !EditorApplication.isPaused)
            {
                // Create a safe name for the material.
                string name = $"Material_{color.r:F3}_{color.g:F3}_{color.b:F3}_{color.a:F3}";
                material.name = name;
                AssetDatabase.CreateAsset(material, AssetDatabase.GenerateUniqueAssetPath($"Assets/{name}.mat"));
                return material;
            }
#endif
            Materials[key] = material;
            return material;
        }
        
        /// <summary>
        /// Create a material.
        /// </summary>
        /// <param name="shader">The default shader for the active render pipeline.</param>
        /// <param name="color">The color of the material.</param>
        /// <returns>The created material.</returns>
        private static Material CreateMaterial(Shader shader, Color color)
        {
            Material material = new(shader)
            {
                color = color
            };
            
            // Set to opaque with no smoothness or metallic properties.
            if (material.HasProperty(Smoothness)) material.SetFloat(Smoothness, 0);
            if (material.HasProperty(Metallic)) material.SetFloat(Metallic, 0);
            material.name = $"Material {color.r} {color.g} {color.b} {color.a}";
            return material;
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
            Materials.Clear();
            _pendingRegistry = null;
            _ = EditorAgentColor;
            _editorAgentsLabelStyle = null;
        }
#endif
        /// <summary>
        /// Assign a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see>, validating if it meets requirements.
        /// </summary>
        /// <param name="go">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> to assign the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to.</param>
        /// <param name="current">The currently assigned value of the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to validate.</param>
        /// <param name="self">If the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> can be attached to the calling <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <param name="children">If the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> can be in the children of the calling <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <param name="parents">If the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> can be in the parents of the calling <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <typeparam name="T">The type of <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to assign.</typeparam>
        /// <returns>If a new assignment was made.</returns>
        public static bool AssignComponent<T>([NotNull] this GameObject go, ref T current, bool self = true, bool children = false, bool parents = false) where T : Component
        {
            // If one currently exists, see if it meets our requirements to be assigned.
            if (current != null)
            {
                // Grab the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see>'s <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.
                GameObject other = current.gameObject;
                
                // If it is itself.
                if (self && go == other)
                {
                    return false;
                }
                
                // Check if it is within the children or parents.
                Transform t = other.transform;
                if ((children && go.GetComponentsInChildren<Transform>().Contains(t)) || (parents && go.GetComponentsInParent<Transform>().Contains(t)))
                {
                    return false;
                }
            }
            
            // Check on the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> itself.
            if (self && go.TryGetComponent(out current))
            {
                return true;
            }
            
            // Check in children.
            if (children)
            {
                current = go.GetComponentInChildren<T>();
                if (current != null)
                {
                    return true;
                }
            }
            
            // Check in the parents.
            if (parents)
            {
                current = go.GetComponentInParent<T>();
                if (current != null)
                {
                    return true;
                }
            }
            
            // Try and add the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see>.
            if (!self)
            {
                return false;
            }
            
            current = go.AddComponent<T>();
            return true;

        }
        
        /// <summary>
        /// Assign a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see>, validating if it meets requirements.
        /// </summary>
        /// <param name="c">A <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> of the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> to assign the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to.</param>
        /// <param name="current">The currently assigned value of the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to validate.</param>
        /// <param name="self">If the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> can be attached to the calling <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <param name="children">If the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> can be in the children of the calling <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <param name="parents">If the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> can be in the parents of the calling <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <typeparam name="T">The type of <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to assign.</typeparam>
        /// <returns>If a new assignment was made.</returns>
        public static bool AssignComponent<T>([NotNull] this Component c, ref T current, bool self = true, bool children = false, bool parents = false) where T : Component
        {
            return c.gameObject.AssignComponent(ref current, self, children, parents);
        }
        
        /// <summary>
        /// Spawn an <see cref="KaijuSolutions.Agents.KaijuAgent"/>.
        /// </summary>
        /// <param name="type">The type of <see cref="KaijuSolutions.Agents.KaijuAgent"/> to spawn.</param>
        /// <param name="position">The position to spawn the <see cref="KaijuSolutions.Agents.KaijuAgent"/> at.</param>
        /// <param name="orientation">The orientation to spawn the <see cref="KaijuSolutions.Agents.KaijuAgent"/> at.</param>
        /// <param name="cached">If this should try to load a cached <see cref="KaijuSolutions.Agents.KaijuAgent"/> or not.</param>
        /// <param name="prefab">A prefab to spawn in, either if using cached agents is disabled or one cannot be found rather than creating a default agent.</param>
        /// <param name="name">The name to give the spawned agent.</param>
        /// <param name="body">The color to assign the body visuals. This only works if there is an immediate child named "Body" like with the default agents.</param>
        /// <param name="eyes">The color to assign the eye visuals. This only works if there is an immediate child named "Eyes" under the "Body" like with the default agents.</param>
        /// <param name="components">All component types to ensure are added to the agent. A cached agent will only be used if it has all of these components, and otherwise will create a new agent with all components instead. This will check in children as well.</param>
        /// <returns>The spawned <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</returns>
        public static KaijuAgent Spawn(KaijuAgentType type = KaijuAgentType.Transform, Vector3? position = null, Quaternion? orientation = null, bool cached = true, [NotNull] KaijuAgent prefab = null, string name = null, Color? body = null, Color? eyes = null, ICollection<string> components = null)
        {
            KaijuAgent agent;
            
            // If we can use a cached agent, do so.
            if (cached)
            {
                bool flight = prefab ? prefab.TryGetComponent<KaijuFreeFlight>(out var module) && module.enabled :
                    components != null && (components.Contains(nameof(KaijuFreeFlight)) || components.Contains(typeof(KaijuFreeFlight).FullName));
                agent = prefab ? GetCachedPrefab(prefab, flight) : type switch
                {
                    KaijuAgentType.Rigidbody => GetCached<KaijuRigidbodyAgent>(components, flight),
                    KaijuAgentType.Character => GetCached<KaijuCharacterAgent>(components, flight),
                    KaijuAgentType.Navigation => GetCached<KaijuNavigationAgent>(components, flight),
                    _ => GetCached<KaijuTransformAgent>(components, flight)
                };
                
                // If there is a cached agent, work with it.
                if (agent != null)
                {
                    // Set values.
                    agent.name = name ?? "Agent";
                    Transform root = agent.transform;
                    root.position = position ?? Vector3.zero;
                    root.rotation = orientation ?? Quaternion.identity;
                    
                    // Set the colors if this conforms to the standard setup.
                    SetMaterials(root, body, eyes);
                    
                    // Reactive this agent.
                    agent.Spawn();
                    return agent;
                }
            }
            
            // Load the agent if it is a prefab.
            if (prefab != null)
            {
                agent = Object.Instantiate(prefab, position ?? Vector3.zero, orientation ?? Quaternion.identity);
                agent.PoolPrefab = prefab;
                agent.name = name ?? "Agent";
                
                // Set the colors if this conforms to the standard setup.
                SetMaterials(agent.transform, body, eyes);
                return agent;
            }
            
            // Create the agent for scratch otherwise.
            GameObject go = new(name ?? "Agent")
            {
                transform =
                {
                    position = position ?? Vector3.zero,
                    rotation = orientation ?? Quaternion.identity
                }
            };
            switch (type)
            {
                case KaijuAgentType.Rigidbody:
                    Rigidbody rb = go.AddComponent<Rigidbody>();
                    
                    // Apply default parameters for newly created rigidbodies.
                    rb.centerOfMass = Vector3.zero;
                    rb.linearDamping = 0;
                    rb.angularDamping = 0;
                    rb.interpolation = RigidbodyInterpolation.Interpolate;
                    rb.isKinematic = false;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                    
                    // While the Y position does not need to be constrained, we will assume to keep it off for basic examples to start.
                    rb.constraints = RigidbodyConstraints.FreezePositionY;
                    
                    // Then, apply the rotation freezing which needs to stay on.
                    rb.freezeRotation = true;
                    
                    // Likewise, you can use gravity with agents, but assume to keep it off to start.
                    rb.useGravity = false;
                    
                    // Start with the most precise collision detection mode by default, and this can be changed as needed.
                    rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                    agent = go.AddComponent<KaijuRigidbodyAgent>();
                    
                    // While rigidbody agents do not technically need a collider, if you are using one over a transform agent, you likely want one.
                    CapsuleCollider col = go.AddComponent<CapsuleCollider>();
                    col.center = Vector3.up;
                    col.height = 2f;
                    break;
                case KaijuAgentType.Character:
                    go.AddComponent<CharacterController>();
                    agent = go.AddComponent<KaijuCharacterAgent>();
                    break;
                case KaijuAgentType.Navigation:
                    NavMeshAgent nav =  go.AddComponent<NavMeshAgent>();
                    agent = go.AddComponent<KaijuNavigationAgent>();
                    
                    // Match parameters by default.
                    nav.speed = agent.MoveSpeed;
                    float acceleration = agent.MoveAcceleration;
                    nav.acceleration = acceleration <= 0 ? float.MaxValue : acceleration;
                    nav.angularSpeed = agent.LookSpeed;
                    break;
                case KaijuAgentType.Transform:
                default:
                    agent = go.AddComponent<KaijuTransformAgent>();
                    break;
            }
            
            // Create the default visuals.
            CreateCapsule(CreateCapsule(agent.transform, Vector3.up, Quaternion.identity, Vector3.one, body ?? Body, "Body"), new(0, 0.5f, 0.225f), Quaternion.Euler(0, 0, 90f), new(0.5f, 0.5f, 0.5f), eyes ?? Eyes, "Eyes");
            
            // Add the requested components, skipping those which are not valid.
            if (components != null)
            {
                foreach (string c in components)
                {
                    Type component = ResolveType(c);
                    if (component != null && typeof(Component).IsAssignableFrom(component))
                    {
                        agent.gameObject.AddComponent(component);
                    }
                }
            }
            
            // Perform the final set up.
            agent.Setup();
            return agent;
        }
        
        /// <summary>
        /// Searches all loaded assemblies for the specified type.
        /// </summary>
        /// <param name="type">The name of the type to get.</param>
        /// <returns>The loaded type or NULL if none was found.</returns>
        private static Type ResolveType(string type)
        {
            if (type == nameof(KaijuFreeFlight)) return typeof(KaijuFreeFlight);
            // Try standard resolution first, which works for mscorlib and the executing assembly.
            Type t = Type.GetType(type);
            if (t != null)
            {
                return t;
            }
            
            // Search only assemblies that Unity still has loaded.
            foreach (Assembly assembly in UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies())
            {
                t = assembly.GetType(type);
                if (t != null)
                {
                    return t;
                }
            }
            
            return null;
        }
        
        private static bool HeadlessPlayer => Application.isPlaying &&
            SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;

        /// <summary>
        /// Try to set the materials.
        /// </summary>
        /// <param name="root">The root <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.</param>
        /// <param name="body">The color for the body.</param>
        /// <param name="eyes">The color for the eyes.</param>
        private static void SetMaterials([NotNull] Transform root, Color? body = null, Color? eyes = null)
        {
            // If there are no desired colors, skip.
            if ((!body.HasValue && !eyes.HasValue) || HeadlessPlayer)
            {
                return;
            }
            
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                
                // Only looking for the default-named body for automatic assignment.
                if (child.name != "Body")
                {
                    continue;
                }
                
                // Assign the body color.
                if (body.HasValue && child.TryGetComponent(out MeshRenderer renderer))
                {
                    renderer.material = GetMaterial(body.Value);
                }
                
                // Do the same with the eye color.
                if (eyes.HasValue)
                {
                    for (int j = 0; j < child.childCount; j++)
                    {
                        Transform final = child.GetChild(j);
                        
                        if (final.name != "Eyes")
                        {
                            continue;
                        }
                        
                        if (final.TryGetComponent(out renderer))
                        {
                            renderer.material = GetMaterial(eyes.Value);
                        }
                        
                        break;
                    }
                }
                
                break;
            }
        }
        
        /// <summary>
        /// Create a capsule for the default <see cref="KaijuSolutions.Agents.KaijuAgent"/>s.
        /// </summary>
        /// <param name="parent">The parent <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.</param>
        /// <param name="position">The local position.</param>
        /// <param name="orientation">The local orientation.</param>
        /// <param name="scale">The local scale.</param>
        /// <param name="color">The color.</param>
        /// <param name="name">The name.</param>
        /// <returns>The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> of the spawned object.</returns>
        private static Transform CreateCapsule(Transform parent, Vector3 position, Quaternion orientation, Vector3 scale, Color color, string name)
        {
            // Add the body visuals.
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = name;
            go.transform.parent = parent;
            go.transform.localPosition = position;
            go.transform.localRotation = orientation;
            go.transform.localScale = scale;
            
            // Remove the collider.
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
#if UNITY_EDITOR
                if (Application.isPlaying)
                {
                    Object.Destroy(collider);
                }
                else
                {
                    Object.DestroyImmediate(collider);
                }
#else
                Object.Destroy(collider);
#endif
            }
            
            // Assign the body color.
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null && !HeadlessPlayer)
            {
                renderer.material = GetMaterial(color);
            }
            
            return go.transform;
        }
    }
}
