# Kaiju Agents

**Framework to quickly prototype AI agents in Unity aimed at researchers and educators.**

[![Showcase](img/movement.png)](#showcase "Showcase")

Kaiju Agents provides an easy-to-learn yet powerful framework for developing and testing AI agents, aimed to speed up research and development and for education. Some of the key features of Kaiju Agents are:

- Visual FSMs, hierarchical state machines, behavior trees, Utility AI, GOAP and HTN with Unity Graph Toolkit, [Unity ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "Unity ML-Agents"), and the official Unity CLI (Pipeline).
- Modularized [sensor](manual/sensors.md "Sensors")-[agent](manual/agents.md "Agents")-[actuator](manual/actuators.md "Actuators") framework to allow for dynamic agent customization.
  - Have sensors run automatically or manually poll them.
  - Vision sensors based on line-of-sight and casting provided.
  - Casting-based actuator to destroy objects included.
- Full [movement and navigation](manual/movement.md "Movement") framework.
  - Includes seek, flee, pursue, evade, wander, separation, and obstacle avoidance steering behaviours.
  - Keep planar steering for ground agents, follow connected floors with a navigation agent, or add Free Flight to steer a Transform or Rigidbody agent in XYZ. Try the **Floors and Flight** package sample.
  - Full navigation and pathfinding built on top of [Unity's navigation meshes](https://docs.unity3d.com/Packages/com.unity.ai.navigation@latest "AI Navigation").
- [Multiple agent types](manual/agents.md "Agents").
  - Have your agents move via a rigidbody, character controller, navigation mesh agent, or directly with the transform.
    - Pathfinding and navigation work with all agents types, not just the navigation mesh agents!
- Extensive visualizations.
  - Highly configurable visualizations for agents and their movements in the editor.
  - Implement custom visualizations for your own sensors and actuators.
- Event-driven architecture.
  - A multitude of C# events allow you to listen for all agent-related actions allowing for rapid and decoupled development.
- [Powerful extension methods](manual/extensions.md "Extensions") to speed up your development.
  - Helpful methods to easy work with vectors, positions, rotations, distances, area-checks, line-of-sight, and more.
- Samples and exercises.
  - Sample scenes provided showcasing all agent movements and an example agent controller.
  - Several exercises tailored to help you learn Kaiju Agents or use in an education environment.

## Simulation and project tools

The Entities world registers agents automatically. Start with a [`KaijuTransformAgent`](api/KaijuSolutions.Agents.KaijuTransformAgent.md) for GameObject steering or with [`KaijuSteering`](api/KaijuSolutions.Agents.KaijuSteering.md) and [`LocalTransform`](https://docs.unity3d.com/Packages/com.unity.entities@6.7/api/Unity.Transforms.LocalTransform.html) for entity-only motion. The [simulation guide](manual/agent-simulation-and-the-kaijuagents-api.md) covers update order and pooling.

The package ships the [offline manual](index.md) in Markdown and HTML. Open it from **Tools > Kaiju Solutions > Agents > Offline Documentation**. Use **Tools > Kaiju Solutions > Agents > Install Agent Skills** to import guidance for Codex, Claude, Gemini or Qwen. See the [Unity CLI commands](manual/unity-cli-and-pipeline.md) for scene authoring and the [developer guide](https://github.com/Kaiju-Solutions/Kaiju-Agents/blob/main/DEVELOPER.md) for local tests and package preparation.

## Installation


1. Install [Git](https://git-scm.com/install "Git Download").
2. Install [Unity](https://unity.com/download "Unity Download") 6.7 beta or Unity 7 alpha
3. Create a new Unity project or open an existing one.
  - Alternatively, see the [template project](#template-project "Template Project").
4. In Unity, from the top menu, go to `Window > Package Management > Package Manager` and click the `+` icon in the top left followed by `Install package from git URL...`.
5. Paste in one of the below options:

#### Latest Release - Recommended

```text
https://github.com/Kaiju-Solutions/Kaiju-Agents.git#release
```

#### Specific Release

Replace the `#release` in the latest release installation with the version number of the given [release](https://github.com/Kaiju-Solutions/Kaiju-Agents/releases "Kaiju Agents Releases").

#### Development

This will pull directly from the main branch, and is not recommended unless there is a specific feature needed not yet in the latest release.

```text
https://github.com/Kaiju-Solutions/Kaiju-Agents.git?path=/Packages/ca.kaijusolutions.agents
```

## Template Project

The [Kaiju Agents template project](https://github.com/Kaiju-Solutions/Kaiju-Agents/tree/template "Kaiju Agents Template Branch") comes with the latest release of Kaiju Agents installed and minimal other dependencies in the project. Simply [download or clone the template project repository branch](https://github.com/Kaiju-Solutions/Kaiju-Agents/tree/template "Kaiju Agents Template Branch") to get started. Note that this still requires you install [Git](https://git-scm.com/install "Git Download") for the project to pull the latest release of Kaiju Agents into itself.

```text
https://github.com/Kaiju-Solutions/Kaiju-Agents.git#template
```

## Updating

- **Important:** Kaiju Agents and any other Git-installed packages in your Unity project will not appear as needing updates under the `Updates` tab, and hence why you need to manually choose to update.
- **Recommended:** Delete all existing [samples and exercises](manual/samples-and-exercises.md "Samples and Exercises") from your project's `Assets` folder.
- In Unity, from the top menu, go to `Window > Package Management > Package Manager` and select `In Project`.
- Select `Kaiju Agents` and click the `Manage` button followed by `Update`.

## Next Steps

See the [getting started documentation](manual/getting-started.md "Getting Started") to get up and running with Kaiju Agents.

# Showcase

The **Visual Decisions** sample links all five graph families, a timed ML policy, and a C# pickup action. [Visual decision graph guide](manual/visual-decision-graphs.md)

[![Vision Sensor](img/vision.png)](manual/sensors.md#vision-sensor "Vision Sensor")

The [vision sensor](manual/sensors.md#vision-sensor "Vision Sensor") provided with Kaiju Agents.

[![Cast Sensor](img/cast.png)](manual/sensors.md#cast-sensor "Cast Sensor")

The [cast sensor](manual/sensors.md#cast-sensor "Cast Sensor") provided with Kaiju Agents.

[![Box Destroyer](img/box-destroyer.png)](manual/samples-and-exercises.md#box-destroyer "Box Destroyer")

The ["Box Destroyer" sample](manual/samples-and-exercises.md#box-destroyer "Box Destroyer") provided with Kaiju Agents.

[![Cleaner](img/cleaner.png)](manual/cleaner.md "Cleaner")

The ["Cleaner" exercise](manual/cleaner.md "Cleaner") provided by Kaiju Agents.

[![Microbes](img/microbes.png)](manual/microbes.md "Microbes")

The ["Microbes" exercise](manual/microbes.md "Microbes") provided by Kaiju Agents.

[![Capture the Flag](img/capture-the-flag.png)](manual/capture-the-flag.md "Capture the Flag")

The ["Capture the Flag" exercise](manual/capture-the-flag.md "Capture the Flag") provided by Kaiju Agents.