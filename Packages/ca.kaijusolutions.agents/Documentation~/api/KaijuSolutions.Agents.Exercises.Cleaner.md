<a id="KaijuSolutions_Agents_Exercises_Cleaner"></a>

# Namespace KaijuSolutions.Agents.Exercises.Cleaner

<a id="classes"></a>

### Classes

#### [Floor](KaijuSolutions.Agents.Exercises.Cleaner.Floor.md "Floor")

Floor tile which will get dirty over time, given the chance every second of [Chance](KaijuSolutions.Agents.Exercises.Cleaner.Floor.md#KaijuSolutions_Agents_Exercises_Cleaner_Floor_Chance "Floor.Chance"). You should have a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") which detects these and can determine which are clean and which are dirty via the [Dirty](KaijuSolutions.Agents.Exercises.Cleaner.Floor.md#KaijuSolutions_Agents_Exercises_Cleaner_Floor_Dirty "Floor.Dirty") parameter. From there, you will want to move the agent towards a dirty tile if it sensed one. Once close enough to the dirty floor tile, you will need to create a [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") which can call the [Clean()](KaijuSolutions.Agents.Exercises.Cleaner.Floor.md#KaijuSolutions_Agents_Exercises_Cleaner_Floor_Clean "Floor.Clean();") method.