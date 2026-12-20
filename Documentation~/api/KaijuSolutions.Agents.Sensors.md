<a id="KaijuSolutions_Agents_Sensors"></a>

# Namespace KaijuSolutions.Agents.Sensors

Sensors for use with Kaiju Agents.

<a id="classes"></a>

### Classes

#### [KaijuAgentsVisionSensor](KaijuSolutions.Agents.Sensors.KaijuAgentsVisionSensor.md "KaijuAgentsVisionSensor")

[KaijuVisionSensor&lt;T&gt;](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>") to see [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s. By default, this is more efficient than standard [KaijuVisionSensor&lt;T&gt;](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>")s as it accesses the cached [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s from [Agents](KaijuSolutions.Agents.KaijuAgents.md#KaijuSolutions_Agents_KaijuAgents_Agents "KaijuAgents.Agents").

#### [KaijuCastSensor](KaijuSolutions.Agents.Sensors.KaijuCastSensor.md "KaijuCastSensor")

[KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") to perform ray or sphere casts. This will cast from this [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") in the forward direction of this [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform").

#### [KaijuEverythingVisionSensor](KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor")

[KaijuVisionSensor&lt;T&gt;](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>") based on [transforms](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transforms"), allowing it to see anything. You can optionally filter objects by name to limit what is returned. While this [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") can be highly versatile, if performance is a concern, it is recommended to extend [KaijuVisionSensor&lt;T&gt;](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>") for a specific [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") type you are interested in rather than using this.

#### [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor")

Base sensor class.

#### [KaijuVisionSensor&lt;T&gt;](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>")

[KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") to allow for visual detection of a [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") type.