using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace KaijuSolutions.Agents
{
    /// <summary>
    /// Methods to help with <see cref="KaijuSolutions.Agents.KaijuAgent"/> creation.
    /// </summary>
    public static class KaijuAgents
    {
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
            var shader = pipeline ? pipeline.defaultShader : Shader.Find("Universal Render Pipeline/Lit");
            // A headless player can strip the active pipeline's shaders.
            if (!shader) shader = Resources.GetBuiltinResource<Material>("Default-Material.mat").shader;
            var key = (shader, color);
            if (Materials.TryGetValue(key, out Material material) && material)
            {
                return material;
            }
#if UNITY_EDITOR
            // Search authored project materials without picking up URP's internal templates.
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
        }
#endif
        /// <summary>
        /// Assign a <see href="https://docs.unity3d.com/Manual/Components.html">component</see>, validating if it meets requirements.
        /// </summary>
        /// <param name="go">The <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see> to assign the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> to.</param>
        /// <param name="current">The currently assigned value of the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> to validate.</param>
        /// <param name="self">If the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> can be attached to the calling <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see>.</param>
        /// <param name="children">If the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> can be in the children of the calling <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see>.</param>
        /// <param name="parents">If the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> can be in the parents of the calling <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see>.</param>
        /// <typeparam name="T">The type of <see href="https://docs.unity3d.com/Manual/Components.html">component</see> to assign.</typeparam>
        /// <returns>If a new assignment was made.</returns>
        public static bool AssignComponent<T>([NotNull] this GameObject go, ref T current, bool self = true, bool children = false, bool parents = false) where T : Component
        {
            // If one currently exists, see if it meets our requirements to be assigned.
            if (current != null)
            {
                // Grab the <see href="https://docs.unity3d.com/Manual/Components.html">component</see>'s <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see>.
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
            
            // Check on the <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see> itself.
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
            
            // Try and add the <see href="https://docs.unity3d.com/Manual/Components.html">component</see>.
            if (!self)
            {
                return false;
            }
            
            current = go.AddComponent<T>();
            return true;

        }
        
        /// <summary>
        /// Assign a <see href="https://docs.unity3d.com/Manual/Components.html">component</see>, validating if it meets requirements.
        /// </summary>
        /// <param name="c">A <see href="https://docs.unity3d.com/Manual/Components.html">component</see> of the <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see> to assign the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> to.</param>
        /// <param name="current">The currently assigned value of the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> to validate.</param>
        /// <param name="self">If the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> can be attached to the calling <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see>.</param>
        /// <param name="children">If the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> can be in the children of the calling <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see>.</param>
        /// <param name="parents">If the <see href="https://docs.unity3d.com/Manual/Components.html">component</see> can be in the parents of the calling <see href="https://docs.unity3d.com/Manual/class-GameObject.html">GameObject</see>.</param>
        /// <typeparam name="T">The type of <see href="https://docs.unity3d.com/Manual/Components.html">component</see> to assign.</typeparam>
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
                agent = prefab ? KaijuAgentsManager.GetCachedPrefab(prefab, flight) : type switch
                {
                    KaijuAgentType.Rigidbody => KaijuAgentsManager.GetCached<KaijuRigidbodyAgent>(components, flight),
                    KaijuAgentType.Character => KaijuAgentsManager.GetCached<KaijuCharacterAgent>(components, flight),
                    KaijuAgentType.Navigation => KaijuAgentsManager.GetCached<KaijuNavigationAgent>(components, flight),
                    _ => KaijuAgentsManager.GetCached<KaijuTransformAgent>(components, flight)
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
            
            // Search through all loaded assemblies in the AppDomain
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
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
        /// <param name="root">The root <see href="https://docs.unity3d.com/Manual/class-transform.html">transform</see>.</param>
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
        /// <param name="parent">The parent <see href="https://docs.unity3d.com/Manual/class-transform.html">transform</see>.</param>
        /// <param name="position">The local position.</param>
        /// <param name="orientation">The local orientation.</param>
        /// <param name="scale">The local scale.</param>
        /// <param name="color">The color.</param>
        /// <param name="name">The name.</param>
        /// <returns>The <see href="https://docs.unity3d.com/Manual/class-transform.html">transform</see> of the spawned object.</returns>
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
