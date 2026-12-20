using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace KaijuSolutions.Agents.Actuators
{
    /// <summary>
    /// <see cref="KaijuSolutions.Agents.Actuators.KaijuAttackActuator"/> based on <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transforms</see>, allowing it to attack anything. You can optionally filter objects by name to limit what is returned.
    /// As <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transforms</see> are directly returned by hits in the underlying class, this is actually quite efficient than compared to making a custom version to get a specific component type.
    /// </summary>
    [DefaultExecutionOrder(int.MinValue + 1)]
#if UNITY_EDITOR
    [AddComponentMenu("Kaiju Solutions/Agents/Actuators/Kaiju Everything Attack Actuator", 7)]
    [Icon("Packages/ca.kaijusolutions.agents/Editor/Icon.png")]
    [HelpURL("https://agents.kaijusolutions.ca/manual/actuators.html#everything-attack-actuator")]
#endif
    public class KaijuEverythingAttackActuator : KaijuAttackActuator
    {
        /// <summary>
        /// If objects hit by this should be disabled. Otherwise, they will be destroyed.
        /// </summary>
#if UNITY_EDITOR
        [Tooltip("If objects hit by this should be disabled. Otherwise, they will be destroyed.")]
#endif
        [SerializeField]
        private bool disableHits;
        
        /// <summary>
        /// What to match names of the objects to provide extra filtering.
        /// </summary>
        public List<KaijuAgentsMultiMatcher> Matcher
        {
            get => matchers;
            set
            {
                if (value == null)
                {
                    matchers.Clear();
                    return;
                }
                
                matchers = value;
            }
        }
        
        /// <summary>
        /// What to match names of the objects to provide extra filtering, with only one collection needing to pass.
        /// </summary>
#if UNITY_EDITOR
        [Tooltip("What to match names of the objects to provide extra filtering, with only one collection needing to pass.")]
#endif
        [SerializeField]
        private List<KaijuAgentsMultiMatcher> matchers;
        
        /// <summary>
        /// See if any of the matchers match.
        /// </summary>
        /// <param name="x">The name of an object to compare with.</param>
        /// <returns>If any of the matchers match.</returns>
        private bool Matched(string x)
        {
            foreach (KaijuAgentsMultiMatcher matcher in matchers)
            {
                if (matcher.Matched(x))
                {
                    return true;
                }
            }
            
            return matchers.Count < 1;
        }
        
        /// <summary>
        /// Handle the hit logic.
        /// </summary>
        /// <param name="hit">The hit details.</param>
        /// <param name="t">The transform currently being checked. This may not be the same as the one in the hit parameter in the case of checking parents.</param>
        /// <returns>If the attack was a success or not.</returns>
        protected override bool HandleHit(RaycastHit hit, [NotNull] Transform t)
        {
            if (!Matched(t.name))
            {
                return false;
            }
            
            // Disable or destroy the target based on the setting.
            if (disableHits)
            {
                t.gameObject.SetActive(false);
            }
            else
            {
                Destroy(t.gameObject);
            }
            
            return true;
        }
        
        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"{name} - Kaiju Attack Everything Actuator - Agent: {(Agent ? Agent : "None")}";
        }
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.
        /// </summary>
        /// <param name="o">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <returns>The everything attack actuator attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> if there was one.</returns>
        public static implicit operator KaijuEverythingAttackActuator([NotNull] GameObject o) => o.GetComponent<KaijuEverythingAttackActuator>();
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.
        /// </summary>
        /// <param name="t">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.</param>
        /// <returns>The everything attack actuator attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> if there was one.</returns>
        public static implicit operator KaijuEverythingAttackActuator([NotNull] Transform t) => t.GetComponent<KaijuEverythingAttackActuator>();
        
        /// <summary>
        /// Implicit conversion to a <see cref="KaijuSolutions.Agents.KaijuAgent"/>.
        /// </summary>
        /// <param name="s">The everything attack actuator.</param>
        /// <returns>The <see cref="KaijuSolutions.Agents.KaijuAgent"/> attached to the everything attack actuator if there was one.</returns>
        public static implicit operator KaijuAgent([NotNull] KaijuEverythingAttackActuator s) => s.Agent;
    }
}