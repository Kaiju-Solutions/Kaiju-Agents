# Developing Kaiju Agents

The embedded UPM package in `Packages/ca.kaijusolutions.agents` is the source of runtime, Editor, test and sample changes. Edit sample sources under `Samples~` and keep the corresponding imported sample under `Assets/Samples` usable. Preserve existing asset GUIDs and public MonoBehaviour entry points when migrating functionality.

The shared project targets Unity 6.7 beta. Test it and the Unity 7 alpha using the isolated projects created by `Test-UnityMatrix`. Run Editors sequentially. The package test assemblies exercise Editor commands and simulation in Play Mode and a built desktop player.

Keep Burst-compatible data and jobs in Runtime. Bridge UnityEngine physics, navigation and user callbacks on the main thread. Limit Editor APIs and Pipeline commands to the Editor assembly.

Edit this file for repository guidance and the package AGENTS.md for consumer guidance. Edit consumer skills under the package's Skills~/codex. Run Sync-AgentGuidance after edits. Tools/prepare.py --check verifies generated material. See DEVELOPER.md for commands.

Spell script, class, method, field, and property names exactly as declared, including capitalization and spacing, and link them to their exact API entry or source declaration. Quote Unity menu and Inspector labels separately when giving UI directions. Keep fenced examples valid and provide links to their APIs in the surrounding prose. Link named packages and integrations to their official documentation and link license names to the applicable terms. Use title case for documentation titles, headings, and navigation labels, leaving articles, conjunctions, and short prepositions lowercase unless they start or end the title. Follow Kaiju Multiplayer Engine's documentation tooling and package file layout where applicable, including the exact spelling of package-level legal filenames. Use the full page title in manual filenames, in lowercase with hyphens between words. Verify the packaged links after rebuilding.
