<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliCreateAgentPrefab_Parameters"></a>

# Class KaijuCliCreateAgentPrefab.Parameters

Creating agent prefab parameters for Pipeline interactions.

##### Inheritance

System.Object

KaijuCliCreateAgentPrefab.Parameters

###### **Namespace**: [KaijuSolutions.Agents.Pipeline.Editor](KaijuSolutions.Agents.Pipeline.Editor.md "KaijuSolutions.Agents.Pipeline.Editor")

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliCreateAgentPrefab_Parameters_syntax"></a>

##### Syntax

```csharp
public sealed class Parameters
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliCreateAgentPrefab_Parameters_body"></a>

#### body

What color to make the body of the agent.

##### Declaration

```csharp
public Color body
```

##### Field Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliCreateAgentPrefab_Parameters_components"></a>

#### components

The names of additional component types to add to the agent. You do not need to include the agent's component in this, as it is handled by the type parameter. Note that these will be assigned directly to the root GameObject of the agent. Invalid components will be skipped.

##### Declaration

```csharp
public string[] components
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String[] |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliCreateAgentPrefab_Parameters_eyes"></a>

#### eyes

What color to make the eyes of the agent.

##### Declaration

```csharp
public Color eyes
```

##### Field Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliCreateAgentPrefab_Parameters_path"></a>

#### path

The path to save the agent prefab to.

##### Declaration

```csharp
public string path
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliCreateAgentPrefab_Parameters_type"></a>

#### type

The type of agent to spawn.

##### Declaration

```csharp
public string type
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |