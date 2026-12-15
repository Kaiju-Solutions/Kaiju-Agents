# Samples and Exercises

[Samples](#samples "Samples") provide quick learning resources for Kaiju Agents, and [exercises](#exercises "Exercises") provide an easy way to build your skills with Kaiju Agents. To access [samples](#samples "Samples") and [exercises](#exercises "Exercises"), from the top menu, go to `Window > Package Management > Package Manager`, go to the `In Project` tab, select `Kaiju Agents`, and click on `Samples`. From there, click the `Import` button next to the [sample](#samples "Samples") or [exercise](#exercises "Exercises") you want. **Note that for all [samples](#samples "Samples") and [exercises](#exercises "Exercises"), you must first import the [`Materials` sample](#materials "Materials Sample").**

## Samples

The sample and exercise scenes and materials use the [Universal Render Pipeline (URP)](https://docs.unity.com/en-us/engine/6000.7/manual/packages-list/packages-all/pack-core/com-unity-render-pipelines-universal). Install URP in the importing project and assign a URP asset in its Graphics settings. The Kaiju Agents development project already has URP configured.

### Materials

The `Materials` sample contains the shared URP Lit materials used across the samples and exercises.

### Movement

This sample provides multiple scenes to demonstrate [movements](https://agents.kaijusolutions.ca/manual/movement.html "Movement"). There are scenes for:

- Comparing [seek](https://agents.kaijusolutions.ca/manual/movement.html#seek "Seek") and [pursue](https://agents.kaijusolutions.ca/manual/movement.html#pursue "Pursue").
- Comparing [flee](https://agents.kaijusolutions.ca/manual/movement.html#flee "Flee") and [evade](https://agents.kaijusolutions.ca/manual/movement.html#evade "Evade").
- Demonstrating [wandering](https://agents.kaijusolutions.ca/manual/movement.html#wander "Wander").
- Demonstrating [sepration](https://agents.kaijusolutions.ca/manual/movement.html#separation "Separation").
- Demonstrating [obstacle avoidance](https://agents.kaijusolutions.ca/manual/movement.html#obstacle-avoidance "Obstacle Avoidance").
- Demonstrating [path following](https://agents.kaijusolutions.ca/manual/movement.html#path-following "Path Following").

### Keyboard

This sample provides a scene with an agent that can be controlled with a keyboard. To control the agent, use WASD or the arrow keys to move, and Q and E to turn. Hold space to make the agent move relative to its current heading.

### Box Destroyer

This provides a sample scene of an agent which is tasked with destroying "boxes". The agent demonstrates the use of an [everything vision sensor](https://agents.kaijusolutions.ca/manual/sensors.html#everything-vision-sensor "Everything Vision Sensor") and an [everything attack actuator](https://agents.kaijusolutions.ca/manual/actuators.html#everything-attack-actuator "Everything Attack Actuator") being controlled by a [controller](https://agents.kaijusolutions.ca/manual/controllers.html "Controllers").

![Box Destroyer](https://agents.kaijusolutions.ca/img/box-destroyer.png)

## Exercises

Several exercises tailored to help you learn Kaiju Agents or use in an education environment are provided. Each exercise is more complicated than the last, providing an efficient learning experience for Kaiju Agents.

1. [Cleaner](https://agents.kaijusolutions.ca/manual/cleaner.html "Cleaner")
2. [Microbes](https://agents.kaijusolutions.ca/manual/microbes.html "Microbes")
3. [Capture the Flag](https://agents.kaijusolutions.ca/manual/capture-the-flag.html "Capture the Flag")
## Visual Decisions

Open Rescue Decisions and inspect the agent as its state machine calls planners, a Utility selector and a behavior tree. With ML-Agents installed the sample executes its identity policy and then a C# pickup action. Without the optional package a C# provider demonstrates the same handoff. [Visual Decision Graphs](visual-decision-graphs.md)
