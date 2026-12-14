# Unity CLI and Pipeline

Open the project in Unity 6.7 or Unity 7 with com.unity.pipeline installed. Run these commands from the project root.

~~~sh
unity status
unity command --query kaiju-agents
unity command kaiju-agents place-floor --options '{"name":"Training Floor","scale":20,"outerWalls":false}'
unity command kaiju-agents create-agent-prefab --options '{"path":"Assets/Scout.prefab","type":"TRANSFORM"}'
unity command kaiju-agents place-agent --options '{"path":"Assets/Scout.prefab","position":{"x":2,"y":3}}'
unity command kaiju-agents place-navmesh --options '{"build":true}'
~~~

The [`position`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceAgent.Parameters.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceAgent_Parameters_position) field uses X and Z on the ground plane. The second JSON coordinate is named y. Agent types include TRANSFORM, CHARACTER, RIGIDBODY and NAVIGATION. Use [`place-wall`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceWall.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Run_System_String_) to add a carving obstacle, and [`bake-navigation`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuCliBakeNavigation.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuCliBakeNavigation_Run) to rebuild active NavMesh surfaces. Save your scene after placement. Use the CLI's --project-path option to target a specific open project.

For project-local AI guidance run [`unity command kaiju-agents install-skills --provider codex`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuSkillInstaller.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuSkillInstaller_InstallSkills_System_String_System_Boolean_System_Boolean_) or choose a provider under Tools > Kaiju Solutions > Agents > Install Agent Skills. Claude, Gemini, and Qwen have corresponding provider names in lowercase. Re-run after upgrading to refresh the package-owned skill. Your project's other skills and root instructions are preserved.

Use `unity command --query test` and `unity command --query console` to discover the test and diagnostics commands available from the installed Pipeline.

Use [`worldPosition`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceFloor.Parameters.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Parameters_worldPosition) for an explicit XYZ position with [`place-agent`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceAgent.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceAgent_Run_System_String_), [`place-floor`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceFloor.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Run_System_String_), or [`place-wall`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceWall.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Run_System_String_). For walls, Y is the base elevation. Outer walls inherit their floor's elevation. Supply only one position convention per command.

```sh
unity command kaiju-agents place-floor --options '{"name":"Upper floor","worldPosition":{"x":0,"y":4,"z":0},"scale":8}'
unity command kaiju-agents check-route --options '{"start":{"x":0,"y":0,"z":0},"goal":{"x":0,"y":4,"z":0},"snapDistance":0.5}'
unity command kaiju-agents install-skills --provider codex --check true
```

Bake the surfaces and link the floors before checking connectivity. The read-only [`check-route`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Pipeline.Editor.KaijuCliBakeNavigation.html#KaijuSolutions_Agents_Pipeline_Editor_KaijuCliBakeNavigation_CheckRoute_System_String_) command reports `status`, `mappedEndpoint`, and `cornerCount`. A skill preview reports each file as missing, current, update, or modified. Installation preserves locally modified files by default. Use `--force true` to explicitly replace them.


## Decision Graphs

Create an HTN template from either shell with the JSON options for [`create-graph`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Editor.Graphs.GraphCommands.html#KaijuSolutions_Agents_Editor_Graphs_GraphCommands_Create_System_String_). Validate it with [`unity command kaiju-agents validate-graph --path Assets/Rescue.kaijugraph`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Editor.Graphs.GraphCommands.html#KaijuSolutions_Agents_Editor_Graphs_GraphCommands_Validate_System_String_). To reimport and validate, use [`compile-graph`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Editor.Graphs.GraphCommands.html#KaijuSolutions_Agents_Editor_Graphs_GraphCommands_Compile_System_String_) with the same path. A state machine uses the .kaijufsm extension.

For a headless scenario, [`run-graph`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Editor.Graphs.GraphCommands.html#KaijuSolutions_Agents_Editor_Graphs_GraphCommands_Run_System_String_) accepts path, ticks, delta, typed inputs, and signals keyed by tick. Use [`trace-agent`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Editor.Graphs.GraphTraceCommand.html#KaijuSolutions_Agents_Editor_Graphs_GraphTraceCommand_Trace_System_String_) to capture decisions on a live agent with its own C# and ML providers in Play Mode. The [visual graph guide](visual-decision-graphs.md) describes port bindings and status values.

~~~sh
unity command kaiju-agents create-graph --options '{"path":"Assets/Tasks.kaijugraph","family":"Htn"}'
unity command kaiju-agents create-graph --options '{"path":"Assets/Mission.kaijufsm","family":"StateMachine","child":"Assets/Tasks.kaijugraph"}'
unity command kaiju-agents compile-graph --path Assets/Mission.kaijufsm
unity command kaiju-agents run-graph --options '{"path":"Assets/Mission.kaijufsm","ticks":16}' --format json
~~~

During Play Mode, select an agent by its GameObject hierarchy path. Save its trace as JSON in the working directory.

~~~sh
unity command kaiju-agents trace-agent --options '{"operation":"start","path":"/Scout","ticks":120}'
unity command kaiju-agents trace-agent --options '{"operation":"read"}' --format json > scout-trace.json
~~~
