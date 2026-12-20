<a id="KaijuSolutions_Agents_Graphs"></a>

# Namespace KaijuSolutions.Agents.Graphs

Build and run state machines, behavior trees, utility selectors, GOAP plans, and hierarchical task networks. Graphs share typed data and can call other graphs, C# actions, and learned policies.

<a id="classes"></a>

### Classes

#### [GraphContext](KaijuSolutions.Agents.Graphs.GraphContext.md "GraphContext")

#### [GraphEntityServices](KaijuSolutions.Agents.Graphs.GraphEntityServices.md "GraphEntityServices")

Registers entity-only steering and sensing on the current world. The target is a world-space Vector.

#### [GraphExecution](KaijuSolutions.Agents.Graphs.GraphExecution.md "GraphExecution")

#### [GraphGuard](KaijuSolutions.Agents.Graphs.GraphGuard.md "GraphGuard")

#### [GraphMovementServices](KaijuSolutions.Agents.Graphs.GraphMovementServices.md "GraphMovementServices")

Built-in movement tasks read the target Vector and radius Number from the current graph.

#### [GraphScore](KaijuSolutions.Agents.Graphs.GraphScore.md "GraphScore")

#### [GraphServices](KaijuSolutions.Agents.Graphs.GraphServices.md "GraphServices")

#### [GraphStep](KaijuSolutions.Agents.Graphs.GraphStep.md "GraphStep")

#### [GraphValidation](KaijuSolutions.Agents.Graphs.GraphValidation.md "GraphValidation")

#### [KaijuGraph](KaijuSolutions.Agents.Graphs.KaijuGraph.md "KaijuGraph")

Shared player asset compiled by the Kaiju Graph Toolkit importers.

#### [KaijuGraphRunner](KaijuSolutions.Agents.Graphs.KaijuGraphRunner.md "KaijuGraphRunner")

#### [KaijuGraphSystem](KaijuSolutions.Agents.Graphs.KaijuGraphSystem.md "KaijuGraphSystem")

<a id="structs"></a>

### Structs

#### [GraphBinding](KaijuSolutions.Agents.Graphs.GraphBinding.md "GraphBinding")

#### [GraphConsideration](KaijuSolutions.Agents.Graphs.GraphConsideration.md "GraphConsideration")

#### [GraphFact](KaijuSolutions.Agents.Graphs.GraphFact.md "GraphFact")

#### [GraphLocation](KaijuSolutions.Agents.Graphs.GraphLocation.md "GraphLocation")

#### [GraphTransition](KaijuSolutions.Agents.Graphs.GraphTransition.md "GraphTransition")

#### [GraphValue](KaijuSolutions.Agents.Graphs.GraphValue.md "GraphValue")

#### [GraphVariable](KaijuSolutions.Agents.Graphs.GraphVariable.md "GraphVariable")

<a id="interfaces"></a>

### Interfaces

#### [IGraphAction](KaijuSolutions.Agents.Graphs.IGraphAction.md "IGraphAction")

One instance per active invocation. Implement Cancel to release owned resources.

#### [IGraphServiceProvider](KaijuSolutions.Agents.Graphs.IGraphServiceProvider.md "IGraphServiceProvider")

#### [IReadOnlyGraphContext](KaijuSolutions.Agents.Graphs.IReadOnlyGraphContext.md "IReadOnlyGraphContext")

<a id="enums"></a>

### Enums

#### [GraphAccess](KaijuSolutions.Agents.Graphs.GraphAccess.md "GraphAccess")

#### [GraphFamily](KaijuSolutions.Agents.Graphs.GraphFamily.md "GraphFamily")

#### [GraphGuard.Relation](KaijuSolutions.Agents.Graphs.GraphGuard.Relation.md "GraphGuard.Relation")

#### [GraphGuard.Test](KaijuSolutions.Agents.Graphs.GraphGuard.Test.md "GraphGuard.Test")

#### [GraphOp](KaijuSolutions.Agents.Graphs.GraphOp.md "GraphOp")

#### [GraphResult](KaijuSolutions.Agents.Graphs.GraphResult.md "GraphResult")

#### [GraphType](KaijuSolutions.Agents.Graphs.GraphType.md "GraphType")

#### [ScoreOperation](KaijuSolutions.Agents.Graphs.ScoreOperation.md "ScoreOperation")

#### [StateCompletion](KaijuSolutions.Agents.Graphs.StateCompletion.md "StateCompletion")