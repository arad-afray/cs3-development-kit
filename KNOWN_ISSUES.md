# CS3 V3 Known Issues

## CRITICAL: Menu Buttons Not Working (Confirmed by User)
**Status**: CONFIRMED
**Symptoms**: Clicking PLAY NOW, SETTINGS, or EXIT GAME does nothing. Cannot enter game.
**Potential Causes**:
1. **Missing onClick Listeners**: Buttons in MainMenu.unity may have lost their references to MainMenuUI methods
2. **Canvas Interactable Disabled**: CanvasGroup.interactable might be false
3. **Raycast Blocking**: Invisible UI elements (e.g., full-screen panels) blocking raycasts
4. **EventSystem Missing/Disabled**: No EventSystem in MainMenu scene, or Standalone Input Module disabled
5. **Script Execution Order**: MainMenuUI.Start() might be overriding Editor-built UI

**Files to Check**:
- \Assets/_CS3/UI/MainMenu/Scripts/MainMenuUI.cs\ (Lines: onClick assignments)
- \Assets/_CS3/Scenes/Menu/MainMenu.unity\ (Button components, EventSystem)
- \Assets/_CS3/Core/Bootstrap/GameBootstrap.cs\ (Scene loading logic)

## Secondary Issues
1. **TextMeshPro Font Assets**: May be missing or unassigned, causing invisible text
2. **Duplicate Canvases**: Multiple Canvas objects in scene causing rendering conflicts
3. **Scene Loading**: CompetitiveMap might not be in Build Settings, causing silent failure

## Action Required for Next AI
1. Open MainMenu.unity in Unity Editor
2. Select each Button (Play, Settings, Exit)
3. Verify \On Click ()\ has a reference to MainMenuUI GameObject and correct method selected
4. Verify EventSystem exists and is active
5. Check Console for NullReferenceException on Start
