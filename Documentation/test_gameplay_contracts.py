#!/usr/bin/env python3
"""Source-level gameplay contracts. These checks do not replace Unity play-mode tests."""
import pathlib

ROOT = pathlib.Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

ragdoll = read("Assets/Scripts/Physics/RagdollController.cs")
runtime = read("Assets/Scripts/NooMiBetterRuntime.cs")
swing = read("Assets/Scripts/Gameplay/SwingMotor.cs")
scorer = read("Assets/Scripts/Gameplay/TrickScorer.cs")
landing = read("Assets/Scripts/Gameplay/LandingDetector.cs")
workshop = read("Assets/Scripts/Workshop/MapWorkshop.cs")
trampoline = read("Assets/Scripts/Gameplay/TrampolinePad.cs")
hold = read("Assets/Scripts/Gameplay/HoldActionButton.cs")
replay = read("Assets/Scripts/Systems/ReplayRecorder.cs")
build_script = read("Assets/Editor/NooMiBuild.cs")
setup_script = read("Assets/Editor/NooMiBetterProjectSetup.cs")

for method in ("SetHandAttached", "GrabLeft", "GrabRight", "ReleaseLeft", "ReleaseRight", "Pump(float direction)", "SetTucked", "ApplyTrick", "Bounce", "ResetBodyFree", "SetParallelBarsMode"):
    assert method in ragdoll, f"Missing ragdoll gameplay contract: {method}"

for key in ("KeyCode.Space", "KeyCode.LeftShift", "KeyCode.Q", "KeyCode.E", "KeyCode.A", "KeyCode.D"):
    assert key in swing, f"Missing keyboard binding: {key}"
assert "OnReleased" in swing and "wasAttached&&!attached" in swing
assert "BuildHelpPanel" in runtime and "ToggleHelp" in runtime
assert "BuildAchievementsPanel" in runtime and "RefreshAchievements" in runtime
assert "fifty_landings" in runtime and "five_perfects" in runtime
assert "own rail" in runtime and "five slots" in runtime
assert "keyboardTuck" in swing and "tuckPressed&&!keyboardTuck" in swing

for control in ('"PUMP"', '"TUCK"', '"RELEASE L"', '"RELEASE R"', '"WORKSHOP"', '"SAVE MAP"', '"LOAD MAP"', '"HIGH BAR"', '"TRAMPOLINE"', '"PARALLEL BARS"', '"ROTATE BLOCK"', '"DELETE BLOCK"'):
    assert control in runtime, f"Missing UI control: {control}"

for grade in ("Rough", "Clean", "Perfect"):
    assert grade in scorer, f"Missing landing grade: {grade}"
assert "CheckLanding" in landing and "HasLanded" in landing
assert "WorkshopSave.Save" in workshop and "WorkshopSave.Load" in workshop
assert "NextSlot" in workshop and "slot_" in workshop
assert "nmb_map_slot" in workshop
assert "items.Count >= 300" in workshop
assert "AddObstacleAt" in workshop and "MoveSelected" in workshop
assert "RotateSelected" in workshop and "DeleteSelected" in workshop
assert "ScaleSelected" in workshop
assert '"SIZE -"' in runtime and '"SIZE +"' in runtime
assert '"CLEAR MAP"' in runtime and "ClearWorkshopMap" in runtime
assert '"NEXT MAP SLOT"' in runtime and "NextMapSlot" in runtime
assert "Physics.Raycast" in workshop
assert "IsPointerOverGameObject(Input.GetTouch(i).fingerId)" in workshop
assert "Input.GetMouseButtonUp(0)) Select(-1)" not in workshop
assert "OnCollisionEnter" in trampoline and "gymnast.Bounce" in trampoline
assert "IPointerDownHandler" in hold and "IPointerUpHandler" in hold
assert "gymnast.Pump(direction)" in hold
assert "StopHold" in hold and "SetTucked(false)" in hold
assert "GetBodies()" in ragdoll
assert '"Left Foot"' in ragdoll and '"Right Foot"' in ragdoll
assert "new Vector3(-.5f,1.20f,0)" in ragdoll
assert "leftBarAnchor" in ragdoll and "rightBarAnchor" in ragdoll
assert "Left Bar Anchor" in ragdoll and "Right Bar Anchor" in ragdoll
assert "anchorBody = index == 0 ? leftBarAnchor : rightBarAnchor" in ragdoll
assert "BeginPlayback" in replay and "EndPlayback" in replay
assert "frame.positions" in replay and "frame.rotations" in replay
assert "maxDurationSeconds" in replay and "frames.Count>=" in replay
assert "replay.targets=gymnast.GetBodies()" in runtime
assert "Switch the active Build Target to Android" in build_script
assert "EnsureIcon()" in setup_script and "DrawLine" in setup_script
assert "swingMotor.OnReleased+=HandleSwingReleased" in runtime
assert "private void HandleSwingReleased()" in runtime
assert "nmb_best_score" in runtime and "Stats Label" in runtime
assert "fifty_landings" in read("Assets/Scripts/Systems/AchievementTracker.cs")
assert "five_perfects" in read("Assets/Scripts/Systems/AchievementTracker.cs")

print("PASS: ragdoll grips, swing input, touch controls, scoring, landing, workshop and trampoline contracts")
