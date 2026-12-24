# CS3 V3 Architecture Overview

## 1. Game Startup Flow
1. **Bootstrap Scene** (\Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity\)
   - Loads first via Build Settings
   - Initializes \GameBootstrap.cs\ (Singleton, DontDestroyOnLoad)
   - Sets target framerate to 144, disables VSync
   - Automatically loads \MainMenu\ scene

2. **Main Menu Scene** (\Assets/_CS3/Scenes/Menu/MainMenu.unity\)
   - Managed by \MainMenuUI.cs\
   - Contains Canvas with Screen Space Overlay, Scale With Screen Size (1920x1080)
   - Buttons trigger methods in \MainMenuUI.cs\ via UnityEvent (onClick)

## 2. Scene Loading
- Uses \SceneManager.LoadSceneAsync\ for non-blocking transitions
- Loading screen displayed during async operation
- CompetitiveMap scene path: \Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity\

## 3. Player Spawning & Input
- \PlayerMovement.cs\ handles WASD, Jump, Crouch, Counter-Strafing
- \MouseLook.cs\ handles camera rotation with sensitivity settings
- Input System: Legacy Input Manager (configured in ProjectSettings/InputManager.asset)
- Cursor locked and hidden during gameplay, unlocked in menus

## 4. Core Systems
- **GameManager.cs**: Round timer, team scores, win conditions
- **EconomyManager.cs**: Starting money, kill rewards, buy menu logic
- **BombSystem.cs**: Planting, defusing, explosion logic
- **BotAI.cs**: NavMesh-based navigation, target detection, difficulty scaling
- **WeaponSystem.cs**: Recoil, spread, ammo management, hit detection

## 5. Known Script Conflicts
- Multiple menu builder scripts exist: \MenuFixer.cs\, \MainMenuRebuilder.cs\, \CS3V3Automation.cs\
- **Resolution**: Only \CS3V3Automation.cs\ should be used for Editor-time scene building
- Runtime UI is managed solely by \MainMenuUI.cs\

## 6. File Dependencies
- \GameBootstrap.cs\ -> Depends on: None (Core)
- \MainMenuUI.cs\ -> Depends on: UnityEngine.UI, TMPro, SceneManager
- \PlayerMovement.cs\ -> Depends on: CharacterController, Input Manager
