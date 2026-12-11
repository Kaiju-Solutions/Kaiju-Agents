<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliHelpers"></a>

# Class KaijuCliHelpers

Helper methods for Pipeline parsing.

##### Inheritance

System.Object

KaijuCliHelpers

###### **Namespace**: [KaijuSolutions.Agents.Pipeline.Editor](KaijuSolutions.Agents.Pipeline.Editor.md "KaijuSolutions.Agents.Pipeline.Editor")

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliHelpers_syntax"></a>

##### Syntax

```csharp
public static class KaijuCliHelpers
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliHelpers_GetArray_"></a>

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliHelpers_GetArray__1_JObject_System_String_"></a>

#### GetArray&lt;T&gt;(JObject, String)

Extract an array from the Pipeline client.

##### Declaration

```csharp
public static T[] GetArray<T>(JObject params, string name)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| JObject | params | The parameters returned by the Pipeline client. |
| System.String | name | The name of the parameter to get the array from. |

##### Returns

| Type | Description |
| --- | --- |
| T[] | The parsed array or NULL if there were no parameters or there was an error. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T | The type of parameters to extract. |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliHelpers_PlaceWall_"></a>

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliHelpers_PlaceWall_KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Parameters_"></a>

#### PlaceWall(KaijuCliPlaceWall.Parameters)

Helper method to place a wall.

##### Declaration

```csharp
public static GameObject PlaceWall(KaijuCliPlaceWall.Parameters parameters)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuCliPlaceWall.Parameters](KaijuSolutions.Agents.Pipeline.Editor.KaijuCliPlaceWall.Parameters.md "KaijuCliPlaceWall.Parameters") | parameters | The placing parameters. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The placed wall. |