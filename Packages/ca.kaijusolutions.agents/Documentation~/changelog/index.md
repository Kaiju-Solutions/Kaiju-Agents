# Changelog

### 2.0.0

- Target Unity 6.7 beta and Unity 7 alpha.
- Use the Universal Render Pipeline for the project and all sample scenes, prefabs, and materials.
- Schedule agent simulation in Entities and integrate steering velocities with Burst.
- Use Unity CLI and Pipeline for scene authoring, navigation and skill installation.
- Ship offline manuals and project-local skills for Codex, Claude, Gemini and Qwen.
- Author state machines, nested state machines, behavior trees, Utility AI, GOAP and HTN in Unity Graph Toolkit. Graphs can call each other, invoke C# and run optional ML-Agents policies.
- **Breaking change.** Visual decision graphs replace the legacy Utility brain and Unity Behavior integration.
- Add multi-floor surface routes, opt-in flight, spatial vision, and the Floors and Flight samples.
- Isolate prefab pools by source, index nearby vision candidates, and expose strict route inspection and XYZ placement through Unity Pipeline.
- Preview skill upgrades, validate clean package installations, and benchmark mixed ECS and GameObject populations.

### 1.4.1

- Fixed [`KaijuVisionSensor.observables`](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_observables "KaijuVisionSensor.observables") being wrongly exposed for serialization.

### 1.4.0

- Support for [Coplay](https://www.coplay.dev "Coplay")'s [Unity MCP](https://github.com/CoplayDev/unity-mcp "Unity MCP").

### 1.3.2

- Fixed exporting error related to the `KaijuUtlityCurveConsideration`.

### 1.3.1

- Improved clarity on the [Unity ML-Agents integration](../manual/ml-agents.md "Unity ML-Agents").
- Fixed documentation generation errors.

### 1.3.0

- Added [Integration with Unity ML-Agents](../manual/ml-agents.md "Unity ML-Agents").

### 1.2.1

- Improved documentation and fixed help links.
- Added additional events to the ["Microbes" exercise](../manual/microbes.md "Microbes").
- Added relative steering control to agents.

### 1.2.0

- Moved Unity Behavior integration and utility AI extension directly into this package.
- Adjusted package naming from `com.kaijusolutions.agents` to `ca.kaijusolutions.agents` in preparation for future releases using [Unity Package Manager (UPM) publishing on the Asset Store](https://assetstore.unity.com/publishing/upm-publishing "Unity Package Manager (UPM) Publishing on the Asset Store"). Due to this change, you must first remove and then add Kaiju Agents back into your project.

### 1.1.7

- Added support for [Unity 6.4](https://docs.unity3d.com/6000.4/Documentation/Manual/WhatsNewUnity64.html "Unity 6.4").

### 1.1.6

- Added built-in package dependencies.

### 1.1.5

- Fixed a bug where [flags](../manual/capture-the-flag.md#flag "Flag") in the ["Capture the Flag" exercise](../manual/capture-the-flag.md "Capture the Flag") could change their base position at runtime when a trooper carrying them was eliminated.

### 1.1.4

- Ensure [flags](../manual/capture-the-flag.md#flag "Flag") in the ["Capture the Flag" exercise](../manual/capture-the-flag.md "Capture the Flag") do not transfer between agents when already being carried.

### 1.1.3

- Fixed [sensors](../manual/sensors.md "Sensors") and [actuators](../manual/actuators.md "Actuators") not registering properly at startup of [controllers](../manual/controllers.md "Controllers").
- Creating a rigidbody [agent](../manual/agents.md "Agents") with [`KaijuAgents.Spawn(KaijuAgentType, Nullable<Vector3>, Nullable<Quaternion>, Boolean, KaijuAgent, String, Nullable<Color>, Nullable<Color>, ICollection<String>)`](../api/KaijuSolutions.Agents.KaijuAgents.md#KaijuSolutions_Agents_KaijuAgents_Spawn_KaijuSolutions_Agents_KaijuAgentType_System_Nullable_Vector3__System_Nullable_Quaternion__System_Boolean_KaijuSolutions_Agents_KaijuAgent_System_String_System_Nullable_Color__System_Nullable_Color__System_Collections_Generic_ICollection_System_String__ "KaijuAgents.Spawn(KaijuAgentType, Nullable<Vector3>, Nullable<Quaternion>, Boolean, KaijuAgent, String, Nullable<Color>, Nullable<Color>, ICollection<String>)") now matches the capsule collider with their visual shape.
- Extended the [trooper](../manual/capture-the-flag.md#trooper "Trooper") and [flag](../manual/capture-the-flag.md#flag "Flag") APIs of the ["Capture the Flag" exercise](../manual/capture-the-flag.md "Capture the Flag").

### 1.1.2

- Fixed the [line-of-sight option](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_lineOfSight "KaijuVisionSensor - lineOfSight") on the [`KaijuVisionSensor`](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor").

### 1.1.1

- Fixed the ["Capture the Flag" exercise](../manual/capture-the-flag.md "Capture the Flag")'s [`FlagVisionSensor`](../api/KaijuSolutions.Agents.Exercises.CTF.FlagVisionSensor.md "FlagVisionSensor") displaying as a [`HealthVisionSensor`](../api/KaijuSolutions.Agents.Exercises.CTF.HealthVisionSensor.md "HealthVisionSensor") in the inspector.

### 1.1.0

- Added extended functionality to the [`KaijuVisionSensor`](../manual/sensors.md#vision-sensor "KaijuVisionSensor") and [`KaijuCastSensor`](../manual/sensors.md#vision-sensor "KaijuCastSensor").

### 1.0.4

- Fixed area movements not considering [identifiers](../api/KaijuSolutions.Agents.Movement.KaijuAreaMovement.md#KaijuSolutions_Agents_Movement_KaijuAreaMovement_Identifiers "KaijuAreaMovement - Identifiers") properly.
- Added [identifiers to movement configurations](../api/KaijuSolutions.Agents.Movement.KaijuMovementConfiguration.md#KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_Identifiers "KaijuMovementConfiguration - Identifiers").

### 1.0.3

- Ensured always playing when out of focus to allow for testing agents in the background.

### 1.0.2

- Fixed potential infinite loop when listening for a movement to stop, and then starting a new movement during said listening callback.

### 1.0.1

- Fixed errors with exporting builds.
- Fixed scene reloading errors for the ["Microbes" exercise](../manual/microbes.md "Microbes").

### 1.0.0

- Initial release.
