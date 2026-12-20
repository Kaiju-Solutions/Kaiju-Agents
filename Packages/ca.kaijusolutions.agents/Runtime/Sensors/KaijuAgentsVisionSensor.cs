using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace KaijuSolutions.Agents.Sensors
{
    /// <summary>
    /// <see cref="KaijuSolutions.Agents.Sensors.KaijuVisionSensor{T}"/> to see <see cref="KaijuSolutions.Agents.KaijuAgent"/>s. By default, this is more efficient than standard <see cref="KaijuSolutions.Agents.Sensors.KaijuVisionSensor{T}"/>s as it accesses the cached <see cref="KaijuSolutions.Agents.KaijuAgent"/>s from <see cref="KaijuAgents.Agents"/>.
    /// </summary>
    [DefaultExecutionOrder(int.MinValue)]
#if UNITY_EDITOR
    [AddComponentMenu("Kaiju Solutions/Agents/Sensors/Kaiju Agents Vision Sensor", 4)]
    [Icon("Packages/ca.kaijusolutions.agents/Editor/Icon.png")]
    [HelpURL("https://agents.kaijusolutions.ca/manual/sensors.html#agents-vision-sensor")]
#endif
    public class KaijuAgentsVisionSensor : KaijuVisionSensor<KaijuAgent>
    {
        [Tooltip("Use the shared horizontal candidate grid during fixed-step sensing.")]
        public bool useNearbyQuery = true;
        public int NearbyCandidatesExamined { get; private set; }
        private readonly List<KaijuAgent> nearby = new();

        /// <summary>
        /// If there are no explicitly defined observable objects, define how to query for default observables.
        /// </summary>
        /// <returns>All active <see cref="KaijuSolutions.Agents.KaijuAgent"/>s from <see cref="KaijuAgents.Agents"/>.</returns>
        protected override IEnumerable<KaijuAgent> DefaultObservables()
        {
            NearbyCandidatesExamined = 0;
            if (!useNearbyQuery) return KaijuAgents.Agents;
            NearbyCandidatesExamined = KaijuAgents.FindNearby(transform.position, Distance, nearby, spatialVision);
            return nearby;
        }
        
        protected override void Cleanup()
        {
            nearby.Clear();
            NearbyCandidatesExamined = 0;
            base.Cleanup();
        }

        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"{name} - Kaiju Agents Vision Sensor - Agent: {(Agent ? Agent : "None")} - Distance: {Distance} - Angle: {Angle} - Line-of-Sight: {(lineOfSight ? "Yes" : "No")} - Radius: {Radius}";
        }
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.
        /// </summary>
        /// <param name="o">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <returns>The <see cref="KaijuSolutions.Agents.Sensors.KaijuVisionSensor{T}"/> attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> if there was one.</returns>
        public static implicit operator KaijuAgentsVisionSensor([NotNull] GameObject o) => o.GetComponent<KaijuAgentsVisionSensor>();
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.
        /// </summary>
        /// <param name="t">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.</param>
        /// <returns>The <see cref="KaijuSolutions.Agents.Sensors.KaijuVisionSensor{T}"/> attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> if there was one.</returns>
        public static implicit operator KaijuAgentsVisionSensor([NotNull] Transform t) => t.GetComponent<KaijuAgentsVisionSensor>();
        
        /// <summary>
        /// Implicit conversion to a <see cref="KaijuSolutions.Agents.KaijuAgent"/>.
        /// </summary>
        /// <param name="s">The <see cref="KaijuSolutions.Agents.Sensors.KaijuVisionSensor{T}"/>.</param>
        /// <returns>The <see cref="KaijuSolutions.Agents.KaijuAgent"/> attached to the <see cref="KaijuSolutions.Agents.Sensors.KaijuVisionSensor{T}"/> if there was one.</returns>
        public static implicit operator KaijuAgent([NotNull] KaijuAgentsVisionSensor s) => s.Agent;
    }
}