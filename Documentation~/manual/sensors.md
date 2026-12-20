# Sensors

Sensors are all extended from the [`KaijuSensor` class](../api/KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") implementing the [`Run()` method](../api/KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_Run "KaijuSensor - Run"). Sensors must be directly attached to or within the child [GameObjects](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") of an [agent](agents.md "Agents"). Sensors can be run either automatically or manually executed via the [`Sense()` method](../api/KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_Sense "KaijuSensor - Sense").

## Vision Sensor

The [`KaijuVisionSensor`](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor") is the base class for implementing vision detecting for a specific [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "Component") type. It allows for setting a view distance, view angle, and if line-of-sight checks should be performed. If line-of-sight checks are disabled, any objects of the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "Component") type in the viewing area defined by the distance and angle will be detected. All detected items can be accessed via the [`Observed` property](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Observed "KaijuVisionSensor - Observed").

### Agents Vision Sensor

The [`KaijuAgentsVisionSensor`](../api/KaijuSolutions.Agents.Sensors.KaijuAgentsVisionSensor.md "KaijuAgentsVisionSensor") is an implementation of the [`KaijuVisionSensor`](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor") for detecting all [agents](agents.md "Agents"). This can optionally choose to query for only specific [agents](agents.md "Agents") based on identifiers.

![Agents Vision Sensor](../img/vision.png)

### Everything Vision Sensor

The [`KaijuEverythingVisionSensor`](../api/KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor") checks for all objects in the scene. You can filter by name to get specific [transforms](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "Transform").

## Cast Sensor

The [`KaijuCastSensor`](../api/KaijuSolutions.Agents.Sensors.KaijuCastSensor.md "KaijuCastSensor") works by casting a set number of rays for a set distance evenly spread out over a set angle. What the rays hit can be accessed via the [`Hits` property](../api/KaijuSolutions.Agents.Sensors.KaijuCastSensor.md#KaijuSolutions_Agents_Sensors_KaijuCastSensor_Hits "KaijuCastSensor - Hits").

![Cast Sensor](../img/cast.png)
### Agent Vision in Crowds

Default agent vision shares an XZ candidate grid during each fixed sensing pass. Exact range, cone and line-of-sight checks still apply to each candidate, including Y when spatial vision is enabled. The grid captures cell membership on first use in the pass. Turn off [`useNearbyQuery`](../api/KaijuSolutions.Agents.Sensors.KaijuAgentsVisionSensor.md#KaijuSolutions_Agents_Sensors_KaijuAgentsVisionSensor_useNearbyQuery) for a sensor whose callbacks teleport other agents during that pass. Explicit target lists take precedence. Manual queries outside a sensing pass use current positions.

Use [`KaijuAgents.FindNearby(origin, radius, list, spherical)`](../api/KaijuSolutions.Agents.KaijuAgents.md#KaijuSolutions_Agents_KaijuAgents_FindNearby_Vector3_System_Single_System_Collections_Generic_List_KaijuSolutions_Agents_KaijuAgent__System_Boolean_) to fill a reusable list and [`sensor.TryGetNearest(out var target)`](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_TryGetNearest__0__) to select the nearest observation in the sensor's distance mode. [`CandidatesExamined`](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_CandidatesExamined) and [`SightQueries`](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SightQueries) describe the most recent scan. Object and position sorting overloads accepting caller buffers reuse their sort storage.
