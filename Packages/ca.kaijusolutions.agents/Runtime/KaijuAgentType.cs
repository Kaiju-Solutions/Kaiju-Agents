namespace KaijuSolutions.Agents
{
    /// <summary>
    /// The type of <see cref="KaijuSolutions.Agents.KaijuAgent"/> to spawn.
    /// </summary>
    public enum KaijuAgentType
    {
        /// <summary>
        /// <see cref="KaijuSolutions.Agents.KaijuAgent"/>s which moves via the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.
        /// </summary>
        Transform,
        
        /// <summary>
        /// <see cref="KaijuSolutions.Agents.KaijuAgent"/>s which moves via a <see href="https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/rigidbody">rigidbody</see>.
        /// </summary>
        Rigidbody,
        
        /// <summary>
        /// <see cref="KaijuSolutions.Agents.KaijuAgent"/>s which moves via a <see href="https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/character-control-section">chracter controller</see>.
        /// </summary>
        Character,
        
        /// <summary>
        /// <see cref="KaijuSolutions.Agents.KaijuAgent"/>s which moves via a <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/ai/navmeshagent">navigation mesh agent</see>.
        /// </summary>
        Navigation
    }
}