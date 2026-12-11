<a id="KaijuSolutions_Agents_Pipeline_Editor"></a>

# Namespace KaijuSolutions.Agents.Pipeline.Editor

Pipeline functionality in the editor.

<a id="classes"></a>

### Classes

#### [KaijuCliBakeNavigation](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliBakeNavigation.md "KaijuCliBakeNavigation")

Pipeline tool to build all active NavMesh Surfaces in the active scenes.

#### [KaijuCliCreateAgentPrefab](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliCreateAgentPrefab.md "KaijuCliCreateAgentPrefab")

Pipeline tool to create an agent prefab. Cannot be performed while in play mode.

#### [KaijuCliCreateAgentPrefab.Parameters](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliCreateAgentPrefab.Parameters.md "KaijuCliCreateAgentPrefab.Parameters")

Creating agent prefab parameters for Pipeline interactions.

#### [KaijuCliHelpers](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliHelpers.md "KaijuCliHelpers")

Helper methods for Pipeline parsing.

#### [KaijuCliPlaceAgent](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceAgent.md "KaijuCliPlaceAgent")

Pipeline tool to places an agent into the level.

#### [KaijuCliPlaceAgent.Parameters](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceAgent.Parameters.md "KaijuCliPlaceAgent.Parameters")

Spawning agent parameters for Pipeline interactions.

#### [KaijuCliPlaceFloor](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceFloor.md "KaijuCliPlaceFloor")

Pipeline tool to place a basic floor in the scene. This is based on the default "Quad" collider, rotated properly to be a floor, and has no renderer attached to it. Floors are set to be static by default.

#### [KaijuCliPlaceFloor.Parameters](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceFloor.Parameters.md "KaijuCliPlaceFloor.Parameters")

Placing floor parameters for Pipeline interactions.

#### [KaijuCliPlaceNavMesh](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceNavMesh.md "KaijuCliPlaceNavMesh")

Pipeline tool to place a NavMesh Surface into the scene. This is set to collect all GameObjects in the scene across all layers and uses physics colliders.

#### [KaijuCliPlaceNavMesh.Parameters](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceNavMesh.Parameters.md "KaijuCliPlaceNavMesh.Parameters")

Placing navigation mesh parameters for Pipeline interactions.

#### [KaijuCliPlaceWall](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceWall.md "KaijuCliPlaceWall")

Pipeline tool to place a wall in the scene. This is based on a box collider. Walls are set to be static by default will have a NavMeshObstacle component attached to them. The NavMeshObstacle will be set to carve.

#### [KaijuCliPlaceWall.Parameters](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceWall.Parameters.md "KaijuCliPlaceWall.Parameters")

Placing wall parameters for Pipeline interactions.

#### [KaijuSkillInstaller](KaijuSolutions.Agents.Pipeline.Editor.KaijuSkillInstaller.md "KaijuSkillInstaller")